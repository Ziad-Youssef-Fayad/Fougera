namespace FougeraClub.Domain.Entities;

public sealed class Employee
{
    public Employee(Guid id, string fullName, string jobTitle, decimal basicSalary, int defaultWorkDays)
    {
        Id = id;
        FullName = fullName;
        JobTitle = jobTitle;
        BasicSalary = basicSalary;
        DefaultWorkDays = defaultWorkDays;
    }

    public Guid Id { get; }
    public string FullName { get; }
    public string JobTitle { get; }
    public decimal BasicSalary { get; }
    public int DefaultWorkDays { get; }
}
