using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Models;
using MagazStore.Services;
using MagazStore.Ui;

namespace MagazStore.Forms
{
public class ProductsForm : Form
{
    private readonly DataGridView _grid = new();

    public ProductsForm()
    {
        Text = "Товары";
        Size = new Size(820, 450);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid);
        _grid.Dock = DockStyle.Fill;

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnAdd = new Button { Text = "Добавить", Left = 8, Top = 10, Width = 100 };
        var btnEdit = new Button { Text = "Изменить", Left = 116, Top = 10, Width = 100 };
        var btnDelete = new Button { Text = "Удалить", Left = 224, Top = 10, Width = 100 };
        var btnClose = new Button { Text = "Закрыть", Left = 332, Top = 10, Width = 100, DialogResult = DialogResult.OK };

        btnAdd.Click += (_, _) => EditProduct(null);
        btnEdit.Click += (_, _) => { if (GetSelected() is { } p) EditProduct(p); };
        btnDelete.Click += (_, _) => DeleteSelected();
        panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

        Controls.Add(_grid);
        Controls.Add(panel);
        Load += (_, _) => RefreshGrid();
    }

    private Product? GetSelected() =>
        _grid.CurrentRow?.DataBoundItem as Product;

    private void RefreshGrid()
    {
        var store = DataStore.Instance;
        var view = store.Products.Select(p => new
        {
            p.Id,
            p.Name,
            Категория = store.GetCategoryName(p.CategoryId),
            p.Price,
            p.StockQuantity,
            p.Sku,
            p.Description
        }).ToList();
        _grid.DataSource = null;
        _grid.DataSource = view;
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["Id"]!.HeaderText = "Код";
            _grid.Columns["Name"]!.HeaderText = "Название";
            _grid.Columns["Price"]!.HeaderText = "Цена, ₽";
            _grid.Columns["StockQuantity"]!.HeaderText = "Остаток";
            _grid.Columns["Sku"]!.HeaderText = "Артикул";
            _grid.Columns["Description"]!.HeaderText = "Описание";
        }
    }

    private void EditProduct(Product? existing)
    {
        using var dlg = new ProductEditDialog(existing);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            RefreshGrid();
    }

    private void DeleteSelected()
    {
        var id = (int?)_grid.CurrentRow?.Cells["Id"]?.Value;
        if (id == null) return;
        if (MessageBox.Show(this, "Удалить выбранный товар?", "Подтверждение",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        DataStore.Instance.DeleteProduct(id.Value);
        RefreshGrid();
    }
}

class ProductEditDialog : Form
{
    private readonly Product? _existing;
    private readonly TextBox _name = new() { Width = 260 };
    private readonly TextBox _desc = new() { Width = 260, Multiline = true, Height = 50 };
    private readonly ComboBox _category = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _price = new() { Width = 120, DecimalPlaces = 2, Maximum = 9999999, Minimum = 0 };
    private readonly NumericUpDown _stock = new() { Width = 120, Maximum = 999999, Minimum = 0 };
    private readonly TextBox _sku = new() { Width = 260 };

    public ProductEditDialog(Product? existing)
    {
        _existing = existing;
        Text = existing == null ? "Новый товар" : "Редактирование товара";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(400, 320);
        StartPosition = FormStartPosition.CenterParent;

        foreach (var c in DataStore.Instance.Categories)
            _category.Items.Add(c);
        _category.DisplayMember = "Name";

        if (existing != null)
        {
            _name.Text = existing.Name;
            _desc.Text = existing.Description ?? "";
            _price.Value = existing.Price;
            _stock.Value = existing.StockQuantity;
            _sku.Text = existing.Sku ?? "";
            _category.SelectedItem = DataStore.Instance.Categories.FirstOrDefault(c => c.Id == existing.CategoryId);
        }
        else if (_category.Items.Count > 0)
            _category.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
        void Row(string label, Control ctrl)
        {
            layout.RowCount++;
            layout.Controls.Add(new Label { Text = label, AutoSize = true });
            layout.Controls.Add(ctrl);
        }
        Row("Название:", _name);
        Row("Категория:", _category);
        Row("Цена:", _price);
        Row("Остаток:", _stock);
        Row("Артикул:", _sku);
        Row("Описание:", _desc);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 90 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(8) };
        flow.Controls.AddRange(new Control[] { cancel, ok });

        ok.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || _category.SelectedItem is not Category cat)
            {
                MessageBox.Show("Заполните название и категорию.");
                DialogResult = DialogResult.None;
                return;
            }
            var p = _existing ?? new Product();
            p.Name = _name.Text.Trim();
            p.Description = _desc.Text.Trim();
            p.CategoryId = cat.Id;
            p.Price = _price.Value;
            p.StockQuantity = (int)_stock.Value;
            p.Sku = _sku.Text.Trim();
            if (_existing == null) DataStore.Instance.AddProduct(p);
            else DataStore.Instance.UpdateProduct(p);
        };

        Controls.Add(layout);
        Controls.Add(flow);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}

}