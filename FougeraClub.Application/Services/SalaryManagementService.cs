using FougeraClub.Application.Abstractions;
using FougeraClub.Application.DTOs;
using FougeraClub.Domain.Entities;

namespace FougeraClub.Application.Services;

public sealed class SalaryManagementService : ISalaryManagementService
{
    private const int DefaultYear = 2026;
    private const int DefaultMonth = 1;

    private readonly ISalaryRepository _repository;

    public SalaryManagementService(ISalaryRepository repository)
    {
        _repository = repository;
    }

    public async Task<SalaryListResultDto> GetListAsync(SalaryFilterDto filter, CancellationToken cancellationToken = default)
    {
        var employees = await _repository.GetEmployeesAsync(cancellationToken);
        var records = await _repository.GetAllAsync(cancellationToken);

        var employeeLookup = employees.ToDictionary(x => x.Id);

        var projected = records
            .Where(record => filter.Year is null || record.Year == filter.Year)
            .Where(record => filter.Month is null || record.Month == filter.Month)
            .Where(record => filter.EmployeeId is null || record.EmployeeId == filter.EmployeeId)
            .Select(record => MapRecord(record, employeeLookup[record.EmployeeId]))
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ThenBy(x => x.EmployeeName)
            .ToList();

        var availableYears = records
            .Select(x => x.Year)
            .Distinct()
            .OrderByDescending(x => x)
            .ToList();

        return new SalaryListResultDto
        {
            Records = projected,
            Employees = employees.Select(MapEmployee).ToList(),
            AvailableYears = availableYears,
            ActiveFilter = filter
        };
    }

    public async Task<SalaryFormDataDto> GetFormDataAsync(Guid? id, CancellationToken cancellationToken = default)
    {
        var employees = await _repository.GetEmployeesAsync(cancellationToken);
        var employeeDtos = employees.Select(MapEmployee).ToList();

        if (!id.HasValue)
        {
            return new SalaryFormDataDto
            {
                Id = null,
                Employees = employeeDtos,
                SelectedEmployeeId = employeeDtos.FirstOrDefault()?.Id,
                Year = DefaultYear,
                Month = DefaultMonth,
                Allowances = 0,
                AbsentDays = 0,
                SickLeaveDays = 0,
                AnnualLeaveDays = 0,
                Deductions = 0,
                Bonuses = 0
            };
        }

        var record = await _repository.GetByIdAsync(id.Value, cancellationToken);
        if (record is null)
        {
            throw new InvalidOperationException("·„ Ì „ «·⁄ÀÊ— ⁄·Ï ”Ã· «·—« ».");
        }

        return new SalaryFormDataDto
        {
            Id = record.Id,
            Employees = employeeDtos,
            SelectedEmployeeId = record.EmployeeId,
            Year = record.Year,
            Month = record.Month,
            Allowances = record.Allowances,
            AbsentDays = record.AbsentDays,
            SickLeaveDays = record.SickLeaveDays,
            AnnualLeaveDays = record.AnnualLeaveDays,
            Deductions = record.ManualDeductions,
            Bonuses = record.Bonuses
        };
    }

    public async Task SaveAsync(SaveSalaryRecordDto input, CancellationToken cancellationToken = default)
    {
        var employees = await _repository.GetEmployeesAsync(cancellationToken);
        var employeeExists = employees.Any(x => x.Id == input.EmployeeId);

        if (!employeeExists)
        {
            throw new InvalidOperationException("«·„ÊŸ› €Ì— „ÊÃÊœ.");
        }

        if (input.Id.HasValue)
        {
            var existing = await _repository.GetByIdAsync(input.Id.Value, cancellationToken);
            if (existing is null)
            {
                throw new InvalidOperationException("«·”Ã· «·„ÿ·Ê»  ⁄œÌ·Â €Ì— „ÊÃÊœ.");
            }

            existing.ChangeEmployee(input.EmployeeId);
            existing.Update(
                input.Year,
                input.Month,
                input.Allowances,
                input.AbsentDays,
                input.SickLeaveDays,
                input.AnnualLeaveDays,
                input.Deductions,
                input.Bonuses);

            await _repository.UpdateAsync(existing, cancellationToken);
            return;
        }

        var created = new SalaryRecord(
            Guid.NewGuid(),
            input.EmployeeId,
            input.Year,
            input.Month,
            input.Allowances,
            input.AbsentDays,
            input.SickLeaveDays,
            input.AnnualLeaveDays,
            input.Deductions,
            input.Bonuses);

        await _repository.AddAsync(created, cancellationToken);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return DeleteInternalAsync(id, cancellationToken);
    }

    private async Task<bool> DeleteInternalAsync(Guid id, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        await _repository.DeleteAsync(id, cancellationToken);
        return true;
    }

    private static EmployeeDto MapEmployee(Employee employee)
    {
        return new EmployeeDto(employee.Id, employee.FullName, employee.JobTitle, employee.BasicSalary, employee.DefaultWorkDays);
    }

    private static SalaryRecordDto MapRecord(SalaryRecord record, Employee employee)
    {
        var totalSalary = employee.BasicSalary + record.Allowances;
        var daySalary = employee.DefaultWorkDays == 0 ? 0 : totalSalary / employee.DefaultWorkDays;
        var leaveDeduction = daySalary * record.AbsentDays;
        var totalDeductions = record.ManualDeductions + leaveDeduction;
        var netSalary = totalSalary - totalDeductions + record.Bonuses;

        return new SalaryRecordDto(
            record.Id,
            employee.Id,
            employee.FullName,
            employee.JobTitle,
            record.Year,
            record.Month,
            employee.BasicSalary,
            record.Allowances,
            decimal.Round(totalSalary, 2),
            employee.DefaultWorkDays,
            record.AbsentDays,
            record.SickLeaveDays,
            record.AnnualLeaveDays,
            decimal.Round(totalDeductions, 2),
            decimal.Round(record.Bonuses, 2),
            decimal.Round(netSalary, 2));
    }
}
