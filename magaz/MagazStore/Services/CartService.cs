using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using MagazStore.Models;

namespace MagazStore.Services
{
public sealed class CartService
{
    private static readonly Lazy<CartService> Lazy = new(() => new CartService());
    public static CartService Instance => Lazy.Value;

    public List<CartItem> Items { get; } = new();

    public event EventHandler? CartChanged;

    public decimal Total => Items.Sum(i => i.LineTotal);

    public int ItemCount => Items.Sum(i => i.Quantity);

    public void AddProduct(Product product, int quantity = 1)
    {
        if (quantity <= 0) return;
        var existing = Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing != null)
        {
            var newQty = existing.Quantity + quantity;
            if (newQty > product.StockQuantity)
                throw new InvalidOperationException($"На складе только {product.StockQuantity} шт.");
            existing.Quantity = newQty;
        }
        else
        {
            if (quantity > product.StockQuantity)
                throw new InvalidOperationException($"На складе только {product.StockQuantity} шт.");
            Items.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity
            });
        }
        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null) return;
        var product = DataStore.Instance.Products.First(p => p.Id == productId);
        if (quantity <= 0)
            Items.Remove(item);
        else
        {
            if (quantity > product.StockQuantity)
                throw new InvalidOperationException($"На складе только {product.StockQuantity} шт.");
            item.Quantity = quantity;
        }
        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Remove(int productId)
    {
        Items.RemoveAll(i => i.ProductId == productId);
        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Clear()
    {
        Items.Clear();
        CartChanged?.Invoke(this, EventArgs.Empty);
    }

    public List<OrderItem> ToOrderItems() =>
        Items.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList();
}

}