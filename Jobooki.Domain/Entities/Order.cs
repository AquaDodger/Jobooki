using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }

    public Guid JobId { get; set; }
    public Job Job { get; set; }

    public decimal Amount { get; set; }

    public OrderStatus Status { get; set; }

    public Payment? Payment { get; set; }
    
    public override void Validate()
    {
        
    }
}