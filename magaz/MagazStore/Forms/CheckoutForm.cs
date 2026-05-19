using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Models;
using MagazStore.Services;

namespace MagazStore.Forms
{
public class CheckoutForm : Form
{
    private readonly ComboBox _customer = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
    private readonly ListBox _items = new() { Width = 400, Height = 180 };
    private readonly Label _total = new() { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
    private readonly CheckBox _payNow = new() { Text = "Перейти к онлайн-оплате после оформления", Checked = true, AutoSize = true };

    public CheckoutForm()
    {
        Text = "Оформление заказа";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(460, 380);
        StartPosition = FormStartPosition.CenterParent;

        var cart = CartService.Instance;
        foreach (var c in DataStore.Instance.Customers)
            _customer.Items.Add(c);
        _customer.DisplayMember = "FullName";
        if (_customer.Items.Count > 0) _customer.SelectedIndex = 0;

        foreach (var i in cart.Items)
            _items.Items.Add($"{i.ProductName} × {i.Quantity} = {i.LineTotal:N2} ₽");
        _total.Text = $"Сумма заказа: {cart.Total:N2} ₽";

        var y = 16;
        Controls.Add(new Label { Text = "Покупатель:", Left = 16, Top = y, AutoSize = true });
        _customer.Left = 16;
        _customer.Top = y + 22;
        Controls.Add(_customer);
        y += 58;
        Controls.Add(new Label { Text = "Состав заказа:", Left = 16, Top = y, AutoSize = true });
        _items.Left = 16;
        _items.Top = y + 22;
        Controls.Add(_items);
        y += 210;
        _total.Left = 16;
        _total.Top = y;
        Controls.Add(_total);
        _payNow.Left = 16;
        _payNow.Top = y + 28;
        Controls.Add(_payNow);

        var ok = new Button { Text = "Оформить", Left = 16, Top = 310, Width = 120 };
        var invoice = new Button { Text = "Счёт на оплату", Left = 144, Top = 310, Width = 130 };
        var cancel = new Button { Text = "Отмена", Left = 282, Top = 310, Width = 100, DialogResult = DialogResult.Cancel };

        ok.Click += (_, _) => PlaceOrder(invoiceOnly: false);
        invoice.Click += (_, _) => PlaceOrder(invoiceOnly: true);

        Controls.AddRange(new Control[] { ok, invoice, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    private void PlaceOrder(bool invoiceOnly)
    {
        if (_customer.SelectedItem is not Customer customer)
        {
            MessageBox.Show(this, "Выберите покупателя.", "Оформление");
            return;
        }

        var cart = CartService.Instance;
        if (cart.Items.Count == 0)
        {
            MessageBox.Show(this, "Корзина пуста.", "Оформление");
            return;
        }

        try
        {
            var order = new Order
            {
                CustomerId = customer.Id,
                Status = invoiceOnly ? OrderStatus.ОжидаетОплаты : OrderStatus.Новый,
                Items = cart.ToOrderItems()
            };
            DataStore.Instance.ReserveStock(order.Items);
            DataStore.Instance.AddOrder(order);
            cart.Clear();

            if (invoiceOnly)
            {
                DocumentService.ShowDocument("Счёт на оплату", DocumentService.BuildInvoice(order), this);
                MessageBox.Show(this, $"Заказ №{order.Id} создан. Оплата по счёту.", "Заказ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DocumentService.ShowDocument("Товарный чек (предварительный)", DocumentService.BuildReceipt(order), this);
                if (_payNow.Checked)
                {
                    using var pay = new OnlinePaymentForm(order);
                    pay.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show(this, $"Заказ №{order.Id} оформлен.", "Заказ",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

}