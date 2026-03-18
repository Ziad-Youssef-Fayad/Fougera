namespace FougeraClub.Application.DTOs;

public sealed record SalaryFilterDto(int? Year, int? Month, Guid? EmployeeId);
