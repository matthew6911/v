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
public class CategoriesForm : Form
{
    private readonly DataGridView _grid = new();

    public CategoriesForm()
    {
        Text = "Категории товаров";
        Size = new Size(640, 420);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid);
        _grid.Dock = DockStyle.Fill;

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnAdd = new Button { Text = "Добавить", Left = 8, Top = 10, Width = 100 };
        var btnEdit = new Button { Text = "Изменить", Left = 116, Top = 10, Width = 100 };
        var btnDelete = new Button { Text = "Удалить", Left = 224, Top = 10, Width = 100 };
        var btnClose = new Button { Text = "Закрыть", Left = 332, Top = 10, Width = 100, DialogResult = DialogResult.OK };

        btnAdd.Click += (_, _) => EditCategory(null);
        btnEdit.Click += (_, _) =>
        {
            if (GetSelected() is { } c) EditCategory(c);
        };
        btnDelete.Click += (_, _) => DeleteSelected();
        panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

        Controls.Add(_grid);
        Controls.Add(panel);
        AcceptButton = btnClose;
        Load += (_, _) => RefreshGrid();
    }

    private Category? GetSelected()
    {
        if (_grid.CurrentRow?.DataBoundItem is Category c) return c;
        return null;
    }

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = DataStore.Instance.Categories.ToList();
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["Id"]!.HeaderText = "Код";
            _grid.Columns["Name"]!.HeaderText = "Название";
            _grid.Columns["Description"]!.HeaderText = "Описание";
        }
    }

    private void EditCategory(Category? existing)
    {
        using var dlg = new CategoryEditDialog(existing);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            RefreshGrid();
    }

    private void DeleteSelected()
    {
        if (GetSelected() is not { } c) return;
        if (MessageBox.Show(this, $"Удалить категорию «{c.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            DataStore.Instance.DeleteCategory(c.Id);
            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

class CategoryEditDialog : Form
{
    private readonly TextBox _name = new() { Width = 280 };
    private readonly TextBox _desc = new() { Width = 280, Multiline = true, Height = 60 };
    private readonly Category? _existing;

    public CategoryEditDialog(Category? existing)
    {
        _existing = existing;
        Text = existing == null ? "Новая категория" : "Редактирование категории";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(380, 200);
        StartPosition = FormStartPosition.CenterParent;

        if (existing != null)
        {
            _name.Text = existing.Name;
            _desc.Text = existing.Description ?? "";
        }

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(12)
        };
        layout.Controls.Add(new Label { Text = "Название:", AutoSize = true }, 0, 0);
        layout.Controls.Add(_name, 1, 0);
        layout.Controls.Add(new Label { Text = "Описание:", AutoSize = true }, 0, 1);
        layout.Controls.Add(_desc, 1, 1);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 90 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(8) };
        flow.Controls.Add(cancel);
        flow.Controls.Add(ok);

        ok.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text))
            {
                MessageBox.Show("Укажите название.");
                DialogResult = DialogResult.None;
                return;
            }
            var cat = _existing ?? new Category();
            cat.Name = _name.Text.Trim();
            cat.Description = _desc.Text.Trim();
            if (_existing == null)
                DataStore.Instance.AddCategory(cat);
            else
                DataStore.Instance.UpdateCategory(cat);
        };

        Controls.Add(layout);
        Controls.Add(flow);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}

}