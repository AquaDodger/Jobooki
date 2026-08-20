namespace Jobooki.Persistence.DTOs.Admin;

public class DashboardDto
{
    public int EmployersCount { get; set; }

    public int JobSeekersCount { get; set; }

    public int ActiveJobsCount { get; set; }

    public int InactiveJobsCount { get; set; }

    public int PendingEmployersCount { get; set; }

    public int ApplicationsCount { get; set; }
}