using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Models;

namespace MagazStore.Services
{
public static class DocumentService
{
    public static string BuildReceipt(Order order)
    {
        var store = DataStore.Instance;
        var customer = store.Customers.FirstOrDefault(c => c.Id == order.CustomerId);
        var sb = new StringBuilder();
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine("           ТОВАРНЫЙ ЧЕК");
        sb.AppendLine("         Интернет-магазин «Магаз»");
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine($"Чек №: {order.Id:D6}");
        sb.AppendLine($"Дата:  {order.CreatedAt:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Покупатель: {customer?.FullName ?? "—"}");
        sb.AppendLine($"Телефон:    {customer?.Phone ?? "—"}");
        sb.AppendLine("───────────────────────────────────────");
        sb.AppendLine("Наименование              Кол.    Сумма");
        sb.AppendLine("───────────────────────────────────────");
        foreach (var item in order.Items)
        {
            var name = item.ProductName.Length > 22
                ? item.ProductName.Substring(0, 22)
                : item.ProductName.PadRight(22);
            sb.AppendLine($"{name}  {item.Quantity,4}  {item.LineTotal,10:N2} ₽");
        }
        sb.AppendLine("───────────────────────────────────────");
        sb.AppendLine($"ИТОГО:                        {order.TotalAmount,10:N2} ₽");
        sb.AppendLine($"Статус заказа: {order.Status}");
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine("       Спасибо за покупку!");
        return sb.ToString();
    }

    public static string BuildInvoice(Order order)
    {
        var store = DataStore.Instance;
        var customer = store.Customers.FirstOrDefault(c => c.Id == order.CustomerId);
        var sb = new StringBuilder();
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine("           СЧЁТ НА ОПЛАТУ");
        sb.AppendLine("         ООО «Магаз»");
        sb.AppendLine("   ИНН 7700000000  КПП 770001001");
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine($"Счёт №: {order.Id:D6} от {order.CreatedAt:dd.MM.yyyy}");
        sb.AppendLine($"Срок оплаты: {order.CreatedAt.AddDays(5):dd.MM.yyyy}");
        sb.AppendLine();
        sb.AppendLine("Плательщик:");
        sb.AppendLine($"  {customer?.FullName ?? "—"}");
        sb.AppendLine($"  {customer?.Address ?? "—"}");
        sb.AppendLine($"  E-mail: {customer?.Email ?? "—"}");
        sb.AppendLine();
        sb.AppendLine("┌────┬──────────────────────────┬─────┬──────────┬──────────┐");
        sb.AppendLine("│ №  │ Наименование             │ Ед. │   Цена   │   Сумма  │");
        sb.AppendLine("├────┼──────────────────────────┼─────┼──────────┼──────────┤");
        var n = 1;
        foreach (var item in order.Items)
        {
            var name = item.ProductName.Length > 24
                ? item.ProductName.Substring(0, 24)
                : item.ProductName.PadRight(24);
            sb.AppendLine($"│{n,3} │ {name} │ шт. │ {item.UnitPrice,8:N2} │ {item.LineTotal,8:N2} │");
            n++;
        }
        sb.AppendLine("└────┴──────────────────────────┴─────┴──────────┴──────────┘");
        sb.AppendLine();
        sb.AppendLine($"К оплате: {order.TotalAmount:N2} руб. ({RublesInWords(order.TotalAmount)})");
        sb.AppendLine();
        sb.AppendLine("Банковские реквизиты:");
        sb.AppendLine("  Р/с 40702810000000001234 в ПАО «Пример Банк»");
        sb.AppendLine("  БИК 044525000  К/с 30101810000000000000");
        sb.AppendLine("═══════════════════════════════════════");
        sb.AppendLine("           Руководитель ___________");
        return sb.ToString();
    }

    private static string RublesInWords(decimal amount)
    {
        var rub = (int)Math.Floor(amount);
        var kop = (int)Math.Round((amount - rub) * 100);
        return $"{rub} руб. {kop:00} коп.";
    }

    public static void ShowDocument(string title, string content, IWin32Window? owner = null)
    {
        using var form = new Form
        {
            Text = title,
            Size = new Size(620, 520),
            StartPosition = FormStartPosition.CenterParent,
            Font = new Font("Consolas", 10F)
        };
        var textBox = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Both,
            Dock = DockStyle.Fill,
            Text = content,
            Font = new Font("Consolas", 10F),
            WordWrap = false
        };
        var panel = new Panel { Dock = DockStyle.Bottom, Height = 45 };
        var btnPrint = new Button { Text = "Печать", Width = 100, Left = 12, Top = 8 };
        var btnSave = new Button { Text = "Сохранить...", Width = 120, Left = 120, Top = 8 };
        var btnClose = new Button { Text = "Закрыть", Width = 100, Left = 250, Top = 8, DialogResult = DialogResult.OK };
        btnPrint.Click += (_, _) =>
        {
            var doc = new System.Drawing.Printing.PrintDocument();
            var lines = content.Split('\n');
            var lineIndex = 0;
            doc.PrintPage += (_, e) =>
            {
                if (e.Graphics == null) return;
                float y = 40;
                using var font = new Font("Consolas", 9F);
                while (lineIndex < lines.Length && y < e.MarginBounds.Bottom)
                {
                    e.Graphics.DrawString(lines[lineIndex].TrimEnd('\r'), font, Brushes.Black, 40, y);
                    y += font.GetHeight(e.Graphics) + 2;
                    lineIndex++;
                }
                e.HasMorePages = lineIndex < lines.Length;
            };
            using var preview = new PrintPreviewDialog { Document = doc };
            preview.ShowDialog(form);
        };
        btnSave.Click += (_, _) =>
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt",
                FileName = $"{title.Replace(" ", "_")}.txt"
            };
            if (sfd.ShowDialog(form) == DialogResult.OK)
                File.WriteAllText(sfd.FileName, content, Encoding.UTF8);
        };
        panel.Controls.AddRange(new Control[] { btnPrint, btnSave, btnClose });
        form.Controls.Add(textBox);
        form.Controls.Add(panel);
        form.AcceptButton = btnClose;
        form.ShowDialog(owner);
    }
}

}