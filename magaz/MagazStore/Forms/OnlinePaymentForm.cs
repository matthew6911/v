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
public class OnlinePaymentForm : Form
{
    private readonly Order _order;
    private readonly ComboBox _method = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _cardNumber = new() { Width = 260, MaxLength = 19 };
    private readonly TextBox _cardHolder = new() { Width = 260 };
    private readonly MaskedTextBox _expiry = new() { Width = 80, Mask = "00/00" };
    private readonly TextBox _cvv = new() { Width = 60, MaxLength = 4, PasswordChar = '●' };
    private readonly Label _amountLabel = new() { AutoSize = true };

    public OnlinePaymentForm(Order order)
    {
        _order = order;
        Text = $"Онлайн-оплата — заказ №{order.Id}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        ClientSize = new Size(420, 320);
        StartPosition = FormStartPosition.CenterParent;

        _amountLabel.Text = $"К оплате: {order.TotalAmount:N2} ₽";
        _amountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _amountLabel.Left = 16;
        _amountLabel.Top = 12;

        _method.Items.AddRange(
            Enum.GetValues(typeof(PaymentMethod)).Cast<object>().ToArray());
        _method.SelectedIndex = 0;
        _method.Left = 16;
        _method.Top = 48;
        _method.Width = 260;
        _method.SelectedIndexChanged += (_, _) => UpdateCardFieldsVisibility();

        var y = 88;
        Controls.Add(new Label { Text = "Номер карты:", Left = 16, Top = y, AutoSize = true });
        _cardNumber.Left = 16;
        _cardNumber.Top = y + 20;
        Controls.Add(_cardNumber);
        y += 52;
        Controls.Add(new Label { Text = "Владелец карты:", Left = 16, Top = y, AutoSize = true });
        _cardHolder.Left = 16;
        _cardHolder.Top = y + 20;
        Controls.Add(_cardHolder);
        y += 52;
        Controls.Add(new Label { Text = "Срок:", Left = 16, Top = y, AutoSize = true });
        _expiry.Left = 16;
        _expiry.Top = y + 20;
        Controls.Add(_expiry);
        Controls.Add(new Label { Text = "CVV:", Left = 110, Top = y, AutoSize = true });
        _cvv.Left = 110;
        _cvv.Top = y + 20;
        Controls.Add(_cvv);

        var pay = new Button { Text = "Оплатить", Left = 16, Top = 250, Width = 120 };
        var cancel = new Button { Text = "Отмена", Left = 144, Top = 250, Width = 100, DialogResult = DialogResult.Cancel };
        pay.Click += (_, _) => ProcessPayment();

        Controls.AddRange(new Control[]
        {
            _amountLabel,
            new Label { Text = "Способ оплаты:", Left = 16, Top = 28, AutoSize = true },
            _method, pay, cancel
        });
        AcceptButton = pay;
        CancelButton = cancel;
        UpdateCardFieldsVisibility();
    }

    private void UpdateCardFieldsVisibility()
    {
        var card = _method.SelectedItem is PaymentMethod.БанковскаяКарта;
        _cardNumber.Enabled = card;
        _cardHolder.Enabled = card;
        _expiry.Enabled = card;
        _cvv.Enabled = card;
    }

    private void ProcessPayment()
    {
        if (_method.SelectedItem is not PaymentMethod method)
            return;

        if (method == PaymentMethod.БанковскаяКарта)
        {
            var digits = new string(_cardNumber.Text.Where(char.IsDigit).ToArray());
            if (digits.Length < 16 || string.IsNullOrWhiteSpace(_cardHolder.Text) || _cvv.Text.Length < 3)
            {
                MessageBox.Show(this, "Проверьте данные карты.", "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        var success = SimulatePayment();
        var payment = new Payment
        {
            OrderId = _order.Id,
            Amount = _order.TotalAmount,
            Method = method,
            Status = success ? PaymentStatus.Успешно : PaymentStatus.Отклонено,
            PaidAt = DateTime.Now,
            TransactionId = success
                ? ("TXN-" + Guid.NewGuid().ToString("N")).Substring(0, 20).ToUpperInvariant()
                : null
        };
        DataStore.Instance.AddPayment(payment);

        if (success)
        {
            _order.Status = OrderStatus.Оплачен;
            DataStore.Instance.UpdateOrder(_order);
            DocumentService.ShowDocument("Товарный чек", DocumentService.BuildReceipt(_order), this);
            MessageBox.Show(this,
                $"Оплата прошла успешно.\nТранзакция: {payment.TransactionId}",
                "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            MessageBox.Show(this, "Платёж отклонён банком. Попробуйте снова или выберите другой способ.",
                "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static readonly Random PaymentRandom = new Random();

    private static bool SimulatePayment() => PaymentRandom.NextDouble() > 0.05;
}

}