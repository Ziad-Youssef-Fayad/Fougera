namespace FougeraClub.Application.DTOs;

public sealed class SalaryListResultDto
{
    public required IReadOnlyList<SalaryRecordDto> Records { get; init; }
    public required IReadOnlyList<EmployeeDto> Employees { get; init; }
    public required IReadOnlyList<int> AvailableYears { get; init; }
    public required SalaryFilterDto ActiveFilter { get; init; }
    public int RecordsCount => Records.Count;
}
