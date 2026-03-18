using Microsoft.AspNetCore.Mvc.Rendering;

namespace FougeraClub.Models.SalaryManagement;

public sealed class SalaryIndexViewModel
{
    public int? SelectedYear { get; set; }
    public int? SelectedMonth { get; set; }
    public Guid? SelectedEmployeeId { get; set; }

    public int RecordsCount => Records.Count;

    public List<SelectListItem> Years { get; set; } = [];
    public List<SelectListItem> Months { get; set; } = [];
    public List<SelectListItem> Employees { get; set; } = [];
    public List<SalaryRecordViewModel> Records { get; set; } = [];
}
