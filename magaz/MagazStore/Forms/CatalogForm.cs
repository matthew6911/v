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
public class CatalogForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly ComboBox _filterCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly Label _cartLabel = new() { AutoSize = true, ForeColor = Color.DarkGreen };

    public CatalogForm()
    {
        Text = "Каталог товаров";
        Size = new Size(820, 480);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid);
        _grid.Dock = DockStyle.Fill;

        var top = new Panel { Dock = DockStyle.Top, Height = 44 };
        top.Controls.Add(new Label { Text = "Категория:", Left = 12, Top = 12, AutoSize = true });
        _filterCategory.Left = 90;
        _filterCategory.Top = 8;
        _filterCategory.SelectedIndexChanged += (_, _) => RefreshGrid();
        top.Controls.Add(_filterCategory);
        _cartLabel.Left = 320;
        _cartLabel.Top = 12;
        top.Controls.Add(_cartLabel);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnAdd = new Button { Text = "В корзину", Left = 8, Top = 10, Width = 120 };
        var btnCart = new Button { Text = "Открыть корзину", Left = 136, Top = 10, Width = 140 };
        var btnClose = new Button { Text = "Закрыть", Left = 284, Top = 10, Width = 100, DialogResult = DialogResult.OK };
        btnAdd.Click += (_, _) => AddToCart();
        btnCart.Click += (_, _) =>
        {
            using var cart = new CartForm();
            cart.ShowDialog(this);
            UpdateCartLabel();
        };
        bottom.Controls.AddRange(new Control[] { btnAdd, btnCart, btnClose });

        Controls.Add(_grid);
        Controls.Add(top);
        Controls.Add(bottom);

        CartService.Instance.CartChanged += (_, _) => UpdateCartLabel();
        Load += (_, _) =>
        {
            _filterCategory.Items.Add("Все категории");
            foreach (var c in DataStore.Instance.Categories)
                _filterCategory.Items.Add(c);
            _filterCategory.DisplayMember = "Name";
            _filterCategory.SelectedIndex = 0;
            RefreshGrid();
            UpdateCartLabel();
        };
    }

    private void UpdateCartLabel()
    {
        var cart = CartService.Instance;
        _cartLabel.Text = $"В корзине: {cart.ItemCount} шт. на сумму {cart.Total:N2} ₽";
    }

    private void RefreshGrid()
    {
        var store = DataStore.Instance;
        var products = store.Products.AsEnumerable();
        if (_filterCategory.SelectedIndex > 0 && _filterCategory.SelectedItem is Models.Category cat)
            products = products.Where(p => p.CategoryId == cat.Id);

        _grid.DataSource = null;
        _grid.DataSource = products.Select(p => new
        {
            p.Id,
            p.Name,
            Категория = store.GetCategoryName(p.CategoryId),
            p.Price,
            p.StockQuantity,
            p.Description
        }).ToList();
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["Id"]!.Visible = false;
            _grid.Columns["Name"]!.HeaderText = "Товар";
            _grid.Columns["Price"]!.HeaderText = "Цена, ₽";
            _grid.Columns["StockQuantity"]!.HeaderText = "В наличии";
        }
    }

    private void AddToCart()
    {
        var id = (int?)_grid.CurrentRow?.Cells["Id"]?.Value;
        if (id == null) return;
        var product = DataStore.Instance.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return;

        using var dlg = new QuantityDialog(product.Name, 1, product.StockQuantity);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            CartService.Instance.AddProduct(product, dlg.Quantity);
            MessageBox.Show(this, $"«{product.Name}» добавлен в корзину ({dlg.Quantity} шт.).",
                "Корзина", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

class QuantityDialog : Form
{
    private readonly NumericUpDown _qty = new() { Minimum = 1, Maximum = 9999, Width = 80 };
    public int Quantity => (int)_qty.Value;

    public QuantityDialog(string productName, int min, int max)
    {
        Text = "Количество";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(320, 120);
        StartPosition = FormStartPosition.CenterParent;
        _qty.Minimum = min;
        _qty.Maximum = max;
        _qty.Value = min;

        var lbl = new Label
        {
            Text = $"Укажите количество для «{productName}»\n(доступно: {max} шт.)",
            Left = 12,
            Top = 12,
            AutoSize = true
        };
        _qty.Left = 12;
        _qty.Top = 52;
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Left = 120, Top = 50, Width = 80 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 210, Top = 50, Width = 80 };
        Controls.AddRange(new Control[] { lbl, _qty, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }
}

}