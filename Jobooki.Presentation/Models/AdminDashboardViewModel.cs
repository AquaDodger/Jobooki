using Jobooki.Persistence.DTOs.Admin;
using Jobooki.Persistence.DTOs.Job;

namespace Jobooki.Presentation.Models;

public class AdminDashboardViewModel
{
    public DashboardDto Stats { get; set; } = new();
    public List<EmployerListDto> PendingEmployers { get; set; } = [];
}
