namespace FougeraClub.Application.DTOs;

public sealed record EmployeeDto(Guid Id, string FullName, string JobTitle, decimal BasicSalary, int DefaultWorkDays);
