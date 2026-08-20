using Jobooki.Domain.Enums;

namespace Jobooki.Presentation.Helpers;

public static class DisplayHelper
{
    public static string EmploymentType(EmploymentType type) => type switch
    {
        Domain.Enums.EmploymentType.FullTime => "تمام‌وقت",
        Domain.Enums.EmploymentType.PartTime => "پاره‌وقت",
        Domain.Enums.EmploymentType.Remote => "دورکاری",
        Domain.Enums.EmploymentType.Internship => "کارآموزی",
        _ => type.ToString()
    };

    public static string EmploymentTypeClass(EmploymentType type) => type switch
    {
        Domain.Enums.EmploymentType.FullTime => "badge-fulltime",
        Domain.Enums.EmploymentType.PartTime => "badge-parttime",
        Domain.Enums.EmploymentType.Remote => "badge-remote",
        Domain.Enums.EmploymentType.Internship => "badge-internship",
        _ => ""
    };

    public static string JobStatus(Domain.Enums.JobStatus status) => status switch
    {
        Domain.Enums.JobStatus.Active => "فعال",
        Domain.Enums.JobStatus.Closed => "بسته",
        Domain.Enums.JobStatus.Expired => "منقضی",
        _ => status.ToString()
    };

    public static string ApplicationStatus(Domain.Enums.ApplicationStatus status) => status switch
    {
        Domain.Enums.ApplicationStatus.Pending => "در انتظار",
        Domain.Enums.ApplicationStatus.Reviewing => "در حال بررسی",
        Domain.Enums.ApplicationStatus.Accepted => "پذیرفته‌شده",
        Domain.Enums.ApplicationStatus.Rejected => "رد شده",
        Domain.Enums.ApplicationStatus.Cancelled => "لغو شده",
        _ => status.ToString()
    };

    public static string StatusBadgeClass(Domain.Enums.ApplicationStatus status) => status switch
    {
        Domain.Enums.ApplicationStatus.Pending => "badge-pending",
        Domain.Enums.ApplicationStatus.Reviewing => "badge-reviewing",
        Domain.Enums.ApplicationStatus.Accepted => "badge-accepted",
        Domain.Enums.ApplicationStatus.Rejected => "badge-rejected",
        Domain.Enums.ApplicationStatus.Cancelled => "badge-cancelled",
        _ => "badge-pending"
    };

    public static string JobStatusBadgeClass(Domain.Enums.JobStatus status) => status switch
    {
        Domain.Enums.JobStatus.Active => "badge-accepted",
        Domain.Enums.JobStatus.Closed => "badge-rejected",
        Domain.Enums.JobStatus.Expired => "badge-cancelled",
        _ => "badge-pending"
    };

    public static string FormatSalary(decimal salary) =>
        salary.ToString("N0") + " تومان";

    public static string FormatDate(DateTime date) =>
        date.ToString("yyyy/MM/dd");

    public static string CompanyInitial(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "؟";

        return name.Trim().Substring(0, 1);
    }

    public static string CompanyAvatarClass(string name)
    {
        string[] palette = ["", "teal", "amber", "rose", "violet", "cyan"];
        var index = Math.Abs((name ?? "").GetHashCode()) % palette.Length;
        return "company-avatar " + palette[index];
    }
}
