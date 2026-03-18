namespace FougeraClub.Application.DTOs;

public sealed record SalaryRecordDto(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    string JobTitle,
    int Year,
    int Month,
    decimal BasicSalary,
    decimal Allowances,
    decimal TotalSalary,
    int WorkDays,
    int AbsentDays,
    int SickLeaveDays,
    int AnnualLeaveDays,
    decimal TotalDeductions,
    decimal Bonuses,
    decimal NetSalary);
