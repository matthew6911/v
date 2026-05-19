using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MagazStore.Forms
{
public class MainForm : Form
{
    public MainForm()
    {
        Text = "Интернет-магазин — система управления";
        Size = new Size(720, 520);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10F);

        var title = new Label
        {
            Text = "Интернет-магазин «Магаз»",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Left = 24,
            Top = 20
        };
        var subtitle = new Label
        {
            Text = "Управление товарами, заказами и оплатой",
            ForeColor = Color.Gray,
            AutoSize = true,
            Left = 24,
            Top = 52
        };

        var grpShop = CreateGroup("Покупки", 24, 90, 320, 200);
        AddButton(grpShop, "Каталог товаров", 16, 32, OpenCatalog);
        AddButton(grpShop, "Корзина", 16, 72, OpenCart);
        AddButton(grpShop, "Оформить заказ", 16, 112, OpenCheckout);

        var grpRefs = CreateGroup("Справочники", 360, 90, 320, 200);
        AddButton(grpRefs, "Категории", 16, 32, () => OpenChild<CategoriesForm>());
        AddButton(grpRefs, "Товары", 16, 72, () => OpenChild<ProductsForm>());
        AddButton(grpRefs, "Покупатели", 16, 112, () => OpenChild<CustomersForm>());

        var grpDocs = CreateGroup("Заказы и документы", 24, 310, 320, 150);
        AddButton(grpDocs, "Заказы", 16, 32, () => OpenChild<OrdersForm>());
        AddButton(grpDocs, "Платежи", 16, 72, () => OpenChild<PaymentsForm>());

        var grpInfo = CreateGroup("Справка", 360, 310, 320, 150);
        var lblInfo = new Label
        {
            Text = "Модули: товары, категории, покупатели,\nзаказы, платежи.\n\nДокументы: товарный чек,\nсчёт на оплату.",
            Left = 16,
            Top = 28,
            AutoSize = true
        };
        grpInfo.Controls.Add(lblInfo);

        Controls.AddRange(new Control[] { title, subtitle, grpShop, grpRefs, grpDocs, grpInfo });
    }

    private static GroupBox CreateGroup(string title, int x, int y, int w, int h) =>
        new()
        {
            Text = title,
            Left = x,
            Top = y,
            Width = w,
            Height = h
        };

    private static void AddButton(Control parent, string text, int x, int y, Action click)
    {
        var btn = new Button
        {
            Text = text,
            Left = x,
            Top = y,
            Width = parent is GroupBox g ? g.Width - 40 : 200,
            Height = 32
        };
        btn.Click += (_, _) => click();
        parent.Controls.Add(btn);
    }

    private void OpenChild<T>() where T : Form, new()
    {
        using var form = new T();
        form.ShowDialog(this);
    }

    private void OpenCatalog()
    {
        using var form = new CatalogForm();
        form.ShowDialog(this);
    }

    private void OpenCart()
    {
        using var form = new CartForm();
        form.ShowDialog(this);
    }

    private void OpenCheckout()
    {
        if (Services.CartService.Instance.Items.Count == 0)
        {
            MessageBox.Show(this, "Корзина пуста. Добавьте товары из каталога.", "Оформление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new CheckoutForm();
        form.ShowDialog(this);
    }
}

}