using FougeraClub.Domain.Entities;

namespace FougeraClub.Application.Abstractions;

public interface ISalaryRepository
{
    Task<IReadOnlyList<SalaryRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<SalaryRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken = default);
    Task AddAsync(SalaryRecord record, CancellationToken cancellationToken = default);
    Task UpdateAsync(SalaryRecord record, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
