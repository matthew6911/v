using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazStore.Models
{
public enum PaymentMethod
{
    БанковскаяКарта,
    ЭлектронныйКошелёк,
    БанковскийПеревод
}

public enum PaymentStatus
{
    Ожидание,
    Успешно,
    Отклонено
}

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Ожидание;
    public DateTime PaidAt { get; set; } = DateTime.Now;
    public string? TransactionId { get; set; }
}

}