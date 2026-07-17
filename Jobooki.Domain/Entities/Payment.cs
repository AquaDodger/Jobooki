using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    public PaymentMethod Method { get; set; }

    public string? TrackingCode { get; set; }

    public DateTime? PaidAt { get; set; }
    
    public override void Validate()
    {
        
    }
}