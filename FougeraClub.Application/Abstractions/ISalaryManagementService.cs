using FougeraClub.Application.DTOs;

namespace FougeraClub.Application.Abstractions;

public interface ISalaryManagementService
{
    Task<SalaryListResultDto> GetListAsync(SalaryFilterDto filter, CancellationToken cancellationToken = default);
    Task<SalaryFormDataDto> GetFormDataAsync(Guid? id, CancellationToken cancellationToken = default);
    Task SaveAsync(SaveSalaryRecordDto input, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
