using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Payment : BaseEntity
{
    public Payment()
    {
        
    }
    public Guid OrderId { get; set; }
    public Order Order { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public PaymentMethod Method { get; set; }
    public string? TrackingCode { get; set; }
    public DateTime? PaidAt { get; set; }

    public Payment(Guid orderId, decimal amount, string? trackingCode, DateTime? paidAt)
    {
        OrderId = orderId;
        Amount = amount;
        TrackingCode = trackingCode;
        PaidAt = paidAt;
    }
    public override void Validate()
    {
        if (OrderId == Guid.Empty)
            throw new ArgumentException("OrderId is required.");

        if (Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (Status == PaymentStatus.Success)
        {
            if (string.IsNullOrWhiteSpace(TrackingCode))
                throw new ArgumentException("TrackingCode is required.");

            if (PaidAt is null)
                throw new ArgumentException("PaidAt is required.");
        }
    }
}