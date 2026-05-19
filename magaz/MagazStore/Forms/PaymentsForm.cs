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
public class PaymentsForm : Form
{
    private readonly DataGridView _grid = new();

    public PaymentsForm()
    {
        Text = "Платежи";
        Size = new Size(780, 420);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_grid);
        _grid.Dock = DockStyle.Fill;

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnClose = new Button { Text = "Закрыть", Left = 8, Top = 10, Width = 100, DialogResult = DialogResult.OK };
        panel.Controls.Add(btnClose);

        Controls.Add(_grid);
        Controls.Add(panel);
        Load += (_, _) => RefreshGrid();
    }

    private void RefreshGrid()
    {
        var view = DataStore.Instance.Payments.OrderByDescending(p => p.PaidAt).Select(p => new
        {
            p.Id,
            p.OrderId,
            p.Amount,
            p.Method,
            p.Status,
            p.PaidAt,
            p.TransactionId
        }).ToList();
        _grid.DataSource = null;
        _grid.DataSource = view;
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns["Id"]!.HeaderText = "Код";
            _grid.Columns["OrderId"]!.HeaderText = "Заказ №";
            _grid.Columns["Amount"]!.HeaderText = "Сумма, ₽";
            _grid.Columns["Method"]!.HeaderText = "Способ";
            _grid.Columns["Status"]!.HeaderText = "Статус";
            _grid.Columns["PaidAt"]!.HeaderText = "Дата";
            _grid.Columns["TransactionId"]!.HeaderText = "Транзакция";
        }
    }
}

}