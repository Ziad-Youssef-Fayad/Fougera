namespace FougeraClub.Application.DTOs;

public sealed class SaveSalaryRecordDto
{
    public Guid? Id { get; init; }
    public Guid EmployeeId { get; init; }
    public int Year { get; init; }
    public int Month { get; init; }
    public decimal Allowances { get; init; }
    public int AbsentDays { get; init; }
    public int SickLeaveDays { get; init; }
    public int AnnualLeaveDays { get; init; }
    public decimal Deductions { get; init; }
    public decimal Bonuses { get; init; }
}
