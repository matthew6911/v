using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazStore.Models
{
public enum OrderStatus
{
    Новый,
    ОжидаетОплаты,
    Оплачен,
    Отменён,
    Выполнен
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.Новый;
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(i => i.LineTotal);
}

}