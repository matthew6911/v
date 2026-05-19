using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Services;
using MagazStore.Ui;

namespace MagazStore.Forms
{
public class CartForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly Label _totalLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };

    public CartForm()
    {
        Text = "Корзина покупок";
        Size = new Size(700, 420);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid, readOnly: false);
        _grid.Dock = DockStyle.Fill;

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 56 };
        _totalLabel.Left = 12;
        _totalLabel.Top = 16;
        bottom.Controls.Add(_totalLabel);

        var btnRemove = new Button { Text = "Удалить", Left = 280, Top = 12, Width = 100 };
        var btnClear = new Button { Text = "Очистить", Left = 388, Top = 12, Width = 100 };
        var btnCheckout = new Button { Text = "Оформить заказ", Left = 496, Top = 12, Width = 130 };
        var btnClose = new Button { Text = "Закрыть", Left = 634, Top = 12, Width = 90, DialogResult = DialogResult.OK };

        btnRemove.Click += (_, _) => RemoveSelected();
        btnClear.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Очистить корзину?", "Корзина", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CartService.Instance.Clear();
                RefreshGrid();
            }
        };
        btnCheckout.Click += (_, _) =>
        {
            if (CartService.Instance.Items.Count == 0)
            {
                MessageBox.Show(this, "Корзина пуста.", "Оформление");
                return;
            }
            using var checkout = new CheckoutForm();
            if (checkout.ShowDialog(this) == DialogResult.OK)
            {
                RefreshGrid();
                DialogResult = DialogResult.OK;
                Close();
            }
        };
        bottom.Controls.AddRange(new Control[] { btnRemove, btnClear, btnCheckout, btnClose });

        Controls.Add(_grid);
        Controls.Add(bottom);
        Load += (_, _) => RefreshGrid();
    }

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = CartService.Instance.Items.ToList();
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["ProductId"]!.Visible = false;
            _grid.Columns["ProductName"]!.HeaderText = "Товар";
            _grid.Columns["UnitPrice"]!.HeaderText = "Цена";
            _grid.Columns["Quantity"]!.HeaderText = "Кол-во";
            _grid.Columns["LineTotal"]!.HeaderText = "Сумма";
            _grid.ReadOnly = false;
            _grid.Columns["ProductName"]!.ReadOnly = true;
            _grid.Columns["UnitPrice"]!.ReadOnly = true;
            _grid.Columns["LineTotal"]!.ReadOnly = true;
        }
        _totalLabel.Text = $"Итого: {CartService.Instance.Total:N2} ₽";
    }

    private void RemoveSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is Models.CartItem item)
        {
            CartService.Instance.Remove(item.ProductId);
            RefreshGrid();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_grid.IsCurrentCellInEditMode)
            _grid.EndEdit();
        base.OnFormClosing(e);
    }

    protected override void OnValidated(EventArgs e)
    {
        base.OnValidated(e);
        ApplyQuantityChanges();
    }

    private void ApplyQuantityChanges()
    {
        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.DataBoundItem is Models.CartItem item)
            {
                try
                {
                    var qtyCell = row.Cells["Quantity"];
                    if (qtyCell?.Value != null && int.TryParse(qtyCell.Value.ToString(), out var qty) && qty != item.Quantity)
                        CartService.Instance.UpdateQuantity(item.ProductId, qty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Ошибка");
                    RefreshGrid();
                    return;
                }
            }
        }
        RefreshGrid();
    }
}

}