using FougeraClub.Application.Abstractions;
using FougeraClub.Domain.Entities;

namespace FougeraClub.Infrastructure.Repositories;

public sealed class InMemorySalaryRepository : ISalaryRepository
{
    private static readonly object SyncLock = new();

    private readonly List<Employee> _employees;
    private readonly List<SalaryRecord> _records;

    public InMemorySalaryRepository()
    {
        _employees =
        [
            new Employee(Guid.Parse("11111111-1111-1111-1111-111111111111"), "√Õ„œ Œ«·œ", "„Â‰œ” »—„ÃÌ« ", 12000m, 22),
            new Employee(Guid.Parse("22222222-2222-2222-2222-222222222222"), "”«—… „Õ„œ", "„Õ«”»…", 9500m, 22),
            new Employee(Guid.Parse("33333333-3333-3333-3333-333333333333"), "„Õ„Êœ ⁄·Ì", "√Œ’«∆Ì „Ê«—œ »‘—Ì…", 9000m, 22)
        ];

        _records =
        [
            new SalaryRecord(Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), _employees[0].Id, 2026, 1, 1500m, 1, 0, 1, 200m, 300m),
            new SalaryRecord(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), _employees[1].Id, 2026, 1, 1000m, 0, 1, 0, 100m, 200m),
            new SalaryRecord(Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), _employees[2].Id, 2025, 12, 700m, 2, 0, 2, 150m, 0m)
        ];
    }

    public Task<IReadOnlyList<SalaryRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            return Task.FromResult<IReadOnlyList<SalaryRecord>>(_records.ToList());
        }
    }

    public Task<SalaryRecord?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            return Task.FromResult(_records.FirstOrDefault(x => x.Id == id));
        }
    }

    public Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            return Task.FromResult<IReadOnlyList<Employee>>(_employees.ToList());
        }
    }

    public Task AddAsync(SalaryRecord record, CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            _records.Add(record);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(SalaryRecord record, CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            var index = _records.FindIndex(x => x.Id == record.Id);
            if (index >= 0)
            {
                _records[index] = record;
            }
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (SyncLock)
        {
            _records.RemoveAll(x => x.Id == id);
        }

        return Task.CompletedTask;
    }
}
