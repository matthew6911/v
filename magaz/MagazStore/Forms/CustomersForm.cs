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
public class CustomersForm : Form
{
    private readonly DataGridView _grid = new();

    public CustomersForm()
    {
        Text = "Покупатели";
        Size = new Size(780, 420);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid);
        _grid.Dock = DockStyle.Fill;

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnAdd = new Button { Text = "Добавить", Left = 8, Top = 10, Width = 100 };
        var btnEdit = new Button { Text = "Изменить", Left = 116, Top = 10, Width = 100 };
        var btnDelete = new Button { Text = "Удалить", Left = 224, Top = 10, Width = 100 };
        var btnClose = new Button { Text = "Закрыть", Left = 332, Top = 10, Width = 100, DialogResult = DialogResult.OK };

        btnAdd.Click += (_, _) => Edit(null);
        btnEdit.Click += (_, _) => { if (GetSelected() is { } c) Edit(c); };
        btnDelete.Click += (_, _) => DeleteSelected();
        panel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnClose });

        Controls.Add(_grid);
        Controls.Add(panel);
        Load += (_, _) => RefreshGrid();
    }

    private Customer? GetSelected() => _grid.CurrentRow?.DataBoundItem as Customer;

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = DataStore.Instance.Customers.ToList();
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["Id"]!.HeaderText = "Код";
            _grid.Columns["FullName"]!.HeaderText = "ФИО";
            _grid.Columns["Email"]!.HeaderText = "E-mail";
            _grid.Columns["Phone"]!.HeaderText = "Телефон";
            _grid.Columns["Address"]!.HeaderText = "Адрес";
        }
    }

    private void Edit(Customer? existing)
    {
        using var dlg = new CustomerEditDialog(existing);
        if (dlg.ShowDialog(this) == DialogResult.OK)
            RefreshGrid();
    }

    private void DeleteSelected()
    {
        if (GetSelected() is not { } c) return;
        if (MessageBox.Show(this, $"Удалить покупателя «{c.FullName}»?", "Подтверждение",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            DataStore.Instance.DeleteCustomer(c.Id);
            RefreshGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

class CustomerEditDialog : Form
{
    private readonly Customer? _existing;
    private readonly TextBox _name = new() { Width = 280 };
    private readonly TextBox _email = new() { Width = 280 };
    private readonly TextBox _phone = new() { Width = 280 };
    private readonly TextBox _address = new() { Width = 280 };

    public CustomerEditDialog(Customer? existing)
    {
        _existing = existing;
        Text = existing == null ? "Новый покупатель" : "Редактирование покупателя";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(400, 240);
        StartPosition = FormStartPosition.CenterParent;

        if (existing != null)
        {
            _name.Text = existing.FullName;
            _email.Text = existing.Email;
            _phone.Text = existing.Phone;
            _address.Text = existing.Address ?? "";
        }

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(12) };
        void Row(string label, Control c)
        {
            layout.Controls.Add(new Label { Text = label, AutoSize = true });
            layout.Controls.Add(c);
        }
        Row("ФИО:", _name);
        Row("E-mail:", _email);
        Row("Телефон:", _phone);
        Row("Адрес:", _address);

        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 90 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 90 };
        var flow = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(8) };
        flow.Controls.AddRange(new Control[] { cancel, ok });

        ok.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_name.Text) || string.IsNullOrWhiteSpace(_email.Text))
            {
                MessageBox.Show("Укажите ФИО и e-mail.");
                DialogResult = DialogResult.None;
                return;
            }
            var c = _existing ?? new Customer();
            c.FullName = _name.Text.Trim();
            c.Email = _email.Text.Trim();
            c.Phone = _phone.Text.Trim();
            c.Address = _address.Text.Trim();
            if (_existing == null) DataStore.Instance.AddCustomer(c);
            else DataStore.Instance.UpdateCustomer(c);
        };

        Controls.Add(layout);
        Controls.Add(flow);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}

}