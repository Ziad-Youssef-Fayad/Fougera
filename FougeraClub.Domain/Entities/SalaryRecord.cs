namespace FougeraClub.Domain.Entities;

public sealed class SalaryRecord
{
    public SalaryRecord(
        Guid id,
        Guid employeeId,
        int year,
        int month,
        decimal allowances,
        int absentDays,
        int sickLeaveDays,
        int annualLeaveDays,
        decimal manualDeductions,
        decimal bonuses)
    {
        Id = id;
        EmployeeId = employeeId;
        Update(year, month, allowances, absentDays, sickLeaveDays, annualLeaveDays, manualDeductions, bonuses);
    }

    public Guid Id { get; }
    public Guid EmployeeId { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public decimal Allowances { get; private set; }
    public int AbsentDays { get; private set; }
    public int SickLeaveDays { get; private set; }
    public int AnnualLeaveDays { get; private set; }
    public decimal ManualDeductions { get; private set; }
    public decimal Bonuses { get; private set; }

    public void ChangeEmployee(Guid employeeId)
    {
        EmployeeId = employeeId;
    }

    public void Update(
        int year,
        int month,
        decimal allowances,
        int absentDays,
        int sickLeaveDays,
        int annualLeaveDays,
        decimal manualDeductions,
        decimal bonuses)
    {
        if (month < 1 || month > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), "«·‘Â— ÌÃ» √‰ ÌﬂÊ‰ »Ì‰ 1 Ê 12.");
        }

        Year = year;
        Month = month;
        Allowances = Math.Max(allowances, 0);
        AbsentDays = Math.Max(absentDays, 0);
        SickLeaveDays = Math.Max(sickLeaveDays, 0);
        AnnualLeaveDays = Math.Max(annualLeaveDays, 0);
        ManualDeductions = Math.Max(manualDeductions, 0);
        Bonuses = Math.Max(bonuses, 0);
    }
}
