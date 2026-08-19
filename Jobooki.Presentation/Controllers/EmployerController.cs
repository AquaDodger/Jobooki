using Jobooki.Application.DTOs.Company;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Presentation.Helpers;
using Jobooki.Presentation.Models;
using Jobooki.Presentation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Presentation.Controllers;

[Authorize(Roles = AppRoles.Employer)]
public class EmployerController : Controller
{
    private readonly IJobService _jobService;
    private readonly IApplicationService _applicationService;
    private readonly ICompanyService _companyService;
    private readonly LookupService _lookupService;
    private readonly UserManager<User> _userManager;
    private readonly JobookiDbContext _context;

    public EmployerController(
        IJobService jobService,
        IApplicationService applicationService,
        ICompanyService companyService,
        LookupService lookupService,
        UserManager<User> userManager,
        JobookiDbContext context)
    {
        _jobService = jobService;
        _applicationService = applicationService;
        _companyService = companyService;
        _lookupService = lookupService;
        _userManager = userManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var user = await _userManager.FindByIdAsync(userId.ToString());
        var companyId = await _lookupService.GetUserCompanyIdAsync(userId);

        if (companyId is null)
            return RedirectToAction(nameof(Company));

        var jobs = await _jobService.GetEmployerJobs(companyId.Value);

        var applications = companyId.HasValue
            ? await _applicationService.GetEmployerApplicationsAsync(companyId.Value)
            : [];

        var model = new EmployerDashboardViewModel
        {
            TotalJobs = jobs.Count,
            ActiveJobs = jobs.Count(x => x.Status == JobStatus.Active),
            PendingApplications = applications.Count(x => x.Status == ApplicationStatus.Pending),
            RecentJobs = jobs.Take(5).ToList(),
            IsApproved = user?.IsApproved ?? false
        };

        return View(model);
    }

    public async Task<IActionResult> Jobs()
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
        {
            TempData["Error"] = "ابتدا پروفایل شرکت خود را تکمیل کنید.";
            return RedirectToAction(nameof(Company));
        }

        var jobs = await _jobService.GetEmployerJobs(companyId.Value);
        return View(jobs);
    }

    [Authorize(Policy = AppPolicies.ApprovedEmployer)]
    [HttpGet]
    public async Task<IActionResult> CreateJob()
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        var model = new CreateJobViewModel
        {
            Categories = await _lookupService.GetCategoriesAsync(),
            Branches = await _lookupService.GetCompanyBranchesAsync(companyId.Value)
        };

        return View(model);
    }

    [Authorize(Policy = AppPolicies.ApprovedEmployer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateJob(CreateJobViewModel model)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        model.Categories = await _lookupService.GetCategoriesAsync(model.CategoryId);
        model.Branches = await _lookupService.GetCompanyBranchesAsync(companyId.Value, model.CompanyBranchId);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _jobService.CreateAsync(companyId.Value, new CreateJobDto(
                model.Title,
                model.Description,
                model.Salary,
                model.Deadline,
                model.EmploymentType,
                model.CategoryId,
                model.CompanyBranchId));

            TempData["Success"] = "آگهی با موفقیت ثبت شد.";
            return RedirectToAction(nameof(Jobs));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [Authorize(Policy = AppPolicies.ApprovedEmployer)]
    [HttpGet]
    public async Task<IActionResult> EditJob(Guid id)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        var job = await _context.Jobs.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        if (job is null)
            return NotFound();

        var model = new EditJobViewModel
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            Salary = job.Salary,
            EmploymentType = job.EmploymentType,
            CategoryId = job.CategoryId,
            CompanyBranchId = job.CompanyBranchId,
            Status = job.Status,
            Deadline = job.Deadline,
            Categories = await _lookupService.GetCategoriesAsync(job.CategoryId),
            Branches = await _lookupService.GetCompanyBranchesAsync(companyId.Value, job.CompanyBranchId)
        };

        return View(model);
    }

    [Authorize(Policy = AppPolicies.ApprovedEmployer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditJob(EditJobViewModel model)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        model.Categories = await _lookupService.GetCategoriesAsync(model.CategoryId);
        model.Branches = await _lookupService.GetCompanyBranchesAsync(companyId.Value, model.CompanyBranchId);

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _jobService.UpdateAsync(companyId.Value, new UpdateJobDto(
                model.Id,
                model.Title,
                model.Description,
                model.Salary,
                model.Deadline,
                model.EmploymentType,
                model.CategoryId,
                model.CompanyBranchId));

            TempData["Success"] = "آگهی با موفقیت ویرایش شد.";
            return RedirectToAction(nameof(Jobs));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [Authorize(Policy = AppPolicies.ApprovedEmployer)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteJob(Guid id)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        try
        {
            await _jobService.DeleteAsync(companyId.Value, id);
            TempData["Success"] = "آگهی حذف شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Jobs));
    }

    public async Task<IActionResult> Applications()
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        var applications = await _applicationService.GetEmployerApplicationsAsync(companyId.Value);

        var model = new List<ApplicationItemViewModel>();
        foreach (var app in applications)
        {
            var job = await _context.Jobs
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == app.JobId);
            var applicant = await _userManager.FindByIdAsync(app.ApplicantId.ToString());
            var resume = await _context.Resumes
                .FirstOrDefaultAsync(x => x.Id == app.ResumeId);

            model.Add(new ApplicationItemViewModel
            {
                Id = app.Id,
                JobId = app.JobId,
                JobTitle = job?.Title ?? "-",
                CompanyName = job?.Company.Name ?? "-",
                ApplicantName = applicant?.FullName ?? "-",
                ApplicantPhone = applicant?.PhoneNumber ?? "-",
                ResumeTitle = resume?.Title ?? "-",
                ResumeSummary = resume?.Summary ?? "-",
                Status = app.Status,
                AppliedAt = app.AppliedAt
            });
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ViewCandidate(Guid id)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        // First get the application with its job and user info
        var application = await _context.Applications
            .Include(x => x.Job)
            .Include(x => x.Resume)
            .Include(x => x.User)
                .ThenInclude(x => x.Province)
            .Include(x => x.User)
                .ThenInclude(x => x.City)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (application is null)
        {
            TempData["Error"] = "خواستجوی یافت نشد.";
            return RedirectToAction(nameof(Applications));
        }

        // Verify the job belongs to the employer's company
        var job = await _context.Jobs.FirstOrDefaultAsync(x => x.Id == application.JobId && x.CompanyId == companyId);
        if (job is null)
        {
            TempData["Error"] = "این درخواست متعلق به شرکت شما نیست.";
            return RedirectToAction(nameof(Applications));
        }

        var viewModel = new ViewCandidateViewModel
        {
            ApplicationId = application.Id,
            JobTitle = job.Title,
            CompanyName = job.Company?.Name ?? "-",
            ApplicantName = application.User?.FullName ?? "-",
            ApplicantPhone = application.User?.PhoneNumber ?? "-",
            ApplicantProvince = application.User?.Province?.Name ?? "-",
            ApplicantCity = application.User?.City?.Name ?? "-",
            ResumeTitle = application.Resume?.Title ?? "-",
            ResumeSummary = application.Resume?.Summary ?? "-",
            ResumeFileName = application.Resume?.Attachment?.FileName ?? "-",
            AppliedAt = application.CreatedAt,
            Status = application.Status
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeApplicationStatus(Guid id, ApplicationStatus status)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        try
        {
            await _applicationService.ChangeStatusAsync(companyId.Value, id, status);
            TempData["Success"] = "وضعیت درخواست به‌روزرسانی شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Applications));
    }

    [HttpGet]
    public async Task<IActionResult> DownloadResume(Guid fileId)
    {
        var resume = await _context.Resumes.Include(x => x.Attachment).FirstOrDefaultAsync(x => x.Id == fileId);
        if (resume is null || resume.Attachment is null)
        {
            TempData["Error"] = "فایل رزومه یافت نشد.";
            return RedirectToAction("Applications");
        }

        // The FilePath is already relative to wwwroot/resumes/, e.g. "resumes/filename.pdf"
        // But we need to handle both cases: with or without the "resumes/" prefix
        var filePath = resume.Attachment.FilePath;
        if (!filePath.StartsWith("resumes/"))
        {
            filePath = Path.Combine("resumes", filePath);
        }
        
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath);
        if (!System.IO.File.Exists(fullPath))
        {
            TempData["Error"] = "فایل físico یافت نشد.";
            return RedirectToAction("Applications");
        }

        var memory = await System.IO.File.ReadAllBytesAsync(fullPath);
        var fileName = resume.Attachment.FileName;
        return File(memory, "application/octet-stream", fileName);
    }

    public async Task<IActionResult> Company()
    {
        var userId = User.GetUserId();
        var user = await _userManager.FindByIdAsync(userId.ToString());

        try
        {
            var company = await _companyService.GetCompanyProfileAsync(userId);
            var branches = await _context.CompanyBranches
                .Where(x => x.CompanyId == company.Id && !x.IsDeleted)
                .Include(x => x.City)
                .ToListAsync();

            var model = new CompanyViewModel
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description,
                Website = company.Website,
                Email = company.Email,
                PhoneNumber = company.PhoneNumber,
                IsApproved = user?.IsApproved ?? false,
                Branches = branches.Select(x => new BranchItemViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    City = x.City.Name,
                    Address = x.Address
                }).ToList(),
                NewBranch = { ProvinceId = user?.ProvinceId ?? Guid.Empty }
            };

            ViewBag.Provinces = await _lookupService.GetProvincesAsync(user?.ProvinceId);
            if (user?.ProvinceId is not null)
                ViewBag.Cities = await _lookupService.GetCitiesAsync(user.ProvinceId.Value, user.CityId);

            return View(model);
        }
        catch
        {
            TempData["Error"] = "اطلاعات شرکت یافت نشد.";
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCompany(CompanyViewModel model)
    {
        if (!ModelState.IsValid)
            return View("Company", model);

        try
        {
            await _companyService.UpdateCompanyAsync(User.GetUserId(), new UpdateCompanyDto(
                model.Name,
                model.Description,
                model.Website,
                model.Email,
                model.PhoneNumber,
                null));

            TempData["Success"] = "اطلاعات شرکت به‌روزرسانی شد.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Company));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBranch(CompanyViewModel model)
    {
        var companyId = await _lookupService.GetUserCompanyIdAsync(User.GetUserId());
        if (companyId is null)
            return RedirectToAction(nameof(Company));

        var branch = model.NewBranch;
        if (string.IsNullOrWhiteSpace(branch.Name))
        {
            TempData["Error"] = "نام شعبه الزامی است.";
            return RedirectToAction(nameof(Company));
        }

        var entity = new CompanyBranch(
            branch.Name,
            companyId.Value,
            branch.ProvinceId,
            branch.CityId,
            branch.Address,
            branch.PhoneNumber);

        await _context.CompanyBranches.AddAsync(entity);
        await _context.SaveChangesAsync();

        TempData["Success"] = "شعبه جدید اضافه شد.";
        return RedirectToAction(nameof(Company));
    }
}
