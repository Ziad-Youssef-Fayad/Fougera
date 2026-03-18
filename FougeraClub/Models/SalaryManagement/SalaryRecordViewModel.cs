namespace FougeraClub.Models.SalaryManagement;

public sealed class SalaryRecordViewModel
{
    public Guid Id { get; init; }
    public Guid EmployeeId { get; init; }
    public string EmployeeName { get; init; } = string.Empty;
    public string JobTitle { get; init; } = string.Empty;
    public int Year { get; init; }
    public int Month { get; init; }
    public string MonthName { get; init; } = string.Empty;
    public decimal BasicSalary { get; init; }
    public decimal Allowances { get; init; }
    public decimal TotalSalary { get; init; }
    public int WorkDays { get; init; }
    public int AbsentDays { get; init; }
    public int SickLeaveDays { get; init; }
    public int AnnualLeaveDays { get; init; }
    public decimal TotalDeductions { get; init; }
    public decimal Bonuses { get; init; }
    public decimal NetSalary { get; init; }
}
