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
public class OrdersForm : Form
{
    private readonly DataGridView _gridOrders = new();
    private readonly DataGridView _gridItems = new();

    public OrdersForm()
    {
        Text = "Заказы";
        Size = new Size(900, 500);
        StartPosition = FormStartPosition.CenterParent;
        GridHelper.Configure(_gridOrders);
        GridHelper.Configure(_gridItems);
        _gridOrders.Dock = DockStyle.Fill;
        _gridItems.Dock = DockStyle.Fill;

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 220
        };
        split.Panel1.Controls.Add(_gridOrders);
        split.Panel2.Controls.Add(_gridItems);

        var panel = new Panel { Dock = DockStyle.Bottom, Height = 48 };
        var btnReceipt = new Button { Text = "Товарный чек", Left = 8, Top = 10, Width = 120 };
        var btnInvoice = new Button { Text = "Счёт на оплату", Left = 136, Top = 10, Width = 130 };
        var btnPay = new Button { Text = "Оплатить онлайн", Left = 274, Top = 10, Width = 130 };
        var btnClose = new Button { Text = "Закрыть", Left = 412, Top = 10, Width = 100, DialogResult = DialogResult.OK };

        btnReceipt.Click += (_, _) => ShowReceipt();
        btnInvoice.Click += (_, _) => ShowInvoice();
        btnPay.Click += (_, _) => PaySelected();
        panel.Controls.AddRange(new Control[] { btnReceipt, btnInvoice, btnPay, btnClose });

        _gridOrders.SelectionChanged += (_, _) => ShowOrderItems();

        Controls.Add(split);
        Controls.Add(panel);
        Load += (_, _) => RefreshOrders();
    }

    private Order? GetSelectedOrder()
    {
        var id = (int?)_gridOrders.CurrentRow?.Cells["Id"]?.Value;
        return id == null ? null : DataStore.Instance.GetOrder(id.Value);
    }

    private void RefreshOrders()
    {
        var store = DataStore.Instance;
        var view = store.Orders.OrderByDescending(o => o.CreatedAt).Select(o => new
        {
            o.Id,
            Покупатель = store.GetCustomerName(o.CustomerId),
            o.CreatedAt,
            o.Status,
            Сумма = o.TotalAmount
        }).ToList();
        _gridOrders.DataSource = null;
        _gridOrders.DataSource = view;
        if (_gridOrders.Columns.Count > 0)
        {
            _gridOrders.Columns["Id"]!.HeaderText = "№";
            _gridOrders.Columns["CreatedAt"]!.HeaderText = "Дата";
            _gridOrders.Columns["Status"]!.HeaderText = "Статус";
            _gridOrders.Columns["Сумма"]!.HeaderText = "Сумма, ₽";
        }
        ShowOrderItems();
    }

    private void ShowOrderItems()
    {
        var order = GetSelectedOrder();
        _gridItems.DataSource = null;
        if (order == null) return;
        _gridItems.DataSource = order.Items.Select(i => new
        {
            i.ProductName,
            i.Quantity,
            i.UnitPrice,
            Сумма = i.LineTotal
        }).ToList();
        if (_gridItems.Columns.Count > 0)
        {
            _gridItems.Columns["ProductName"]!.HeaderText = "Товар";
            _gridItems.Columns["Quantity"]!.HeaderText = "Кол-во";
            _gridItems.Columns["UnitPrice"]!.HeaderText = "Цена";
        }
    }

    private void ShowReceipt()
    {
        if (GetSelectedOrder() is not { } order) return;
        DocumentService.ShowDocument("Товарный чек", DocumentService.BuildReceipt(order), this);
    }

    private void ShowInvoice()
    {
        if (GetSelectedOrder() is not { } order) return;
        DocumentService.ShowDocument("Счёт на оплату", DocumentService.BuildInvoice(order), this);
    }

    private void PaySelected()
    {
        if (GetSelectedOrder() is not { } order)
            return;
        if (order.Status == OrderStatus.Оплачен)
        {
            MessageBox.Show(this, "Заказ уже оплачен.", "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new OnlinePaymentForm(order);
        if (form.ShowDialog(this) == DialogResult.OK)
            RefreshOrders();
    }
}

}