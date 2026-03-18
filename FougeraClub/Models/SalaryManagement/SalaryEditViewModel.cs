using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FougeraClub.Models.SalaryManagement;

public sealed class SalaryEditViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "ÇáãæÙİ")]
    [Required(ErrorMessage = "ÇÎÊíÇÑ ÇáãæÙİ ãØáæÈ")]
    public Guid? EmployeeId { get; set; }

    [Display(Name = "ÇáÓäÉ")]
    [Range(2000, 2100, ErrorMessage = "ÇáÓäÉ ÛíÑ ÕÍíÍÉ")]
    public int Year { get; set; }

    [Display(Name = "ÇáÔåÑ")]
    [Range(1, 12, ErrorMessage = "ÇáÔåÑ ÛíÑ ÕÍíÍ")]
    public int Month { get; set; }

    [Display(Name = "ÇáÈÏáÇÊ")]
    [Range(0, 1000000, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public decimal Allowances { get; set; }

    [Display(Name = "ÃíÇã ÇáÛíÇÈ")]
    [Range(0, 31, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public int AbsentDays { get; set; }

    [Display(Name = "ÃíÇã ÇáÅÌÇÒÉ ÇáãÑÖíÉ")]
    [Range(0, 31, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public int SickLeaveDays { get; set; }

    [Display(Name = "ÃíÇã ÇáÅÌÇÒÉ ÇáÓäæíÉ")]
    [Range(0, 31, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public int AnnualLeaveDays { get; set; }

    [Display(Name = "ÇáÎÕæãÇÊ")]
    [Range(0, 1000000, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public decimal Deductions { get; set; }

    [Display(Name = "ÇáÍæÇİÒ æÇáãßÇİÂÊ")]
    [Range(0, 1000000, ErrorMessage = "ÇáŞíãÉ ÛíÑ ÕÍíÍÉ")]
    public decimal Bonuses { get; set; }

    public List<SelectListItem> Employees { get; set; } = [];
    public List<SelectListItem> Months { get; set; } = [];
}
