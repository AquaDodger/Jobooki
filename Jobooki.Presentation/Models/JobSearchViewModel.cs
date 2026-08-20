using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Job;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Jobooki.Presentation.Models;

public class JobSearchViewModel
{
    public string? Title { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? CityId { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }

    public List<JobListDto> Jobs { get; set; } = [];
    public List<SelectListItem> Categories { get; set; } = [];
    public List<SelectListItem> Cities { get; set; } = [];
}
