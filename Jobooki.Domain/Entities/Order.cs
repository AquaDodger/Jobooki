using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Order : BaseEntity
{
    public Order()
    {
        
    }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public Guid JobId { get; set; }
    public Job Job { get; set; }
    public decimal Amount { get; set; }
    public OrderStatus Status { get; set; }
    public Payment? Payment { get; set; }

    public Order(Guid companyId, Guid jobId, decimal amount)
    {
        CompanyId = companyId;
        JobId = jobId;
        Amount = amount;
    }
    
    public override void Validate()
    {
        if (CompanyId == Guid.Empty)
            throw new ArgumentException("CompanyId is required.");

        if (JobId == Guid.Empty)
            throw new ArgumentException("JobId is required.");

        if (Amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");
    }
}