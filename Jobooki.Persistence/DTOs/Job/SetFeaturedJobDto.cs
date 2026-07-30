namespace Jobooki.Persistence.DTOs.Job;

public class SetFeaturedJobDto
{
    public bool IsFeatured { get; set; }

    public DateTime? FeaturedUntil { get; set; }
}