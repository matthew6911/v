using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Models;

namespace MagazStore.Services
{
public sealed class DataStore
{
    private static readonly Lazy<DataStore> Lazy = new(() => new DataStore());
    public static DataStore Instance => Lazy.Value;

    private int _nextCategoryId = 1;
    private int _nextProductId = 1;
    private int _nextCustomerId = 1;
    private int _nextOrderId = 1;
    private int _nextPaymentId = 1;

    public List<Category> Categories { get; } = new();
    public List<Product> Products { get; } = new();
    public List<Customer> Customers { get; } = new();
    public List<Order> Orders { get; } = new();
    public List<Payment> Payments { get; } = new();

    private DataStore() => SeedDemoData();

    public string GetCategoryName(int categoryId) =>
        Categories.FirstOrDefault(c => c.Id == categoryId)?.Name ?? "—";

    public string GetCustomerName(int customerId) =>
        Customers.FirstOrDefault(c => c.Id == customerId)?.FullName ?? "—";

    public int AddCategory(Category category)
    {
        category.Id = _nextCategoryId++;
        Categories.Add(category);
        return category.Id;
    }

    public void UpdateCategory(Category category)
    {
        var idx = Categories.FindIndex(c => c.Id == category.Id);
        if (idx >= 0) Categories[idx] = category;
    }

    public void DeleteCategory(int id)
    {
        if (Products.Any(p => p.CategoryId == id))
            throw new InvalidOperationException("Нельзя удалить категорию: есть связанные товары.");
        Categories.RemoveAll(c => c.Id == id);
    }

    public int AddProduct(Product product)
    {
        product.Id = _nextProductId++;
        Products.Add(product);
        return product.Id;
    }

    public void UpdateProduct(Product product)
    {
        var idx = Products.FindIndex(p => p.Id == product.Id);
        if (idx >= 0) Products[idx] = product;
    }

    public void DeleteProduct(int id) => Products.RemoveAll(p => p.Id == id);

    public int AddCustomer(Customer customer)
    {
        customer.Id = _nextCustomerId++;
        Customers.Add(customer);
        return customer.Id;
    }

    public void UpdateCustomer(Customer customer)
    {
        var idx = Customers.FindIndex(c => c.Id == customer.Id);
        if (idx >= 0) Customers[idx] = customer;
    }

    public void DeleteCustomer(int id)
    {
        if (Orders.Any(o => o.CustomerId == id))
            throw new InvalidOperationException("Нельзя удалить покупателя: есть заказы.");
        Customers.RemoveAll(c => c.Id == id);
    }

    public int AddOrder(Order order)
    {
        order.Id = _nextOrderId++;
        Orders.Add(order);
        return order.Id;
    }

    public void UpdateOrder(Order order)
    {
        var idx = Orders.FindIndex(o => o.Id == order.Id);
        if (idx >= 0) Orders[idx] = order;
    }

    public Order? GetOrder(int id) => Orders.FirstOrDefault(o => o.Id == id);

    public int AddPayment(Payment payment)
    {
        payment.Id = _nextPaymentId++;
        Payments.Add(payment);
        return payment.Id;
    }

    public void ReserveStock(IEnumerable<OrderItem> items)
    {
        foreach (var item in items)
        {
            var product = Products.First(p => p.Id == item.ProductId);
            if (product.StockQuantity < item.Quantity)
                throw new InvalidOperationException($"Недостаточно товара «{product.Name}» на складе.");
            product.StockQuantity -= item.Quantity;
        }
    }

    private void SeedDemoData()
    {
        var electronics = new Category { Name = "Электроника", Description = "Гаджеты и техника" };
        var clothing = new Category { Name = "Одежда", Description = "Одежда и аксессуары" };
        AddCategory(electronics);
        AddCategory(clothing);

        AddProduct(new Product
        {
            Name = "Наушники Bluetooth",
            Description = "Беспроводные наушники",
            CategoryId = electronics.Id,
            Price = 3490,
            StockQuantity = 25,
            Sku = "EL-001"
        });
        AddProduct(new Product
        {
            Name = "USB-накопитель 64 ГБ",
            CategoryId = electronics.Id,
            Price = 890,
            StockQuantity = 40,
            Sku = "EL-002"
        });
        AddProduct(new Product
        {
            Name = "Футболка хлопок",
            CategoryId = clothing.Id,
            Price = 1290,
            StockQuantity = 50,
            Sku = "CL-001"
        });

        AddCustomer(new Customer
        {
            FullName = "Иванов Иван Иванович",
            Email = "ivanov@mail.ru",
            Phone = "+7 (900) 123-45-67",
            Address = "г. Москва, ул. Примерная, д. 1"
        });
    }
}

}