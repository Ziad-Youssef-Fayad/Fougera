using System.Globalization;
using FougeraClub.Application.Abstractions;
using FougeraClub.Application.DTOs;
using FougeraClub.Models.SalaryManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FougeraClub.Controllers;

public class HomeController : Controller
{
    private readonly ISalaryManagementService _salaryService;

    public HomeController(ISalaryManagementService salaryService)
    {
        _salaryService = salaryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? selectedYear, int? selectedMonth, Guid? selectedEmployee)
    {
        var result = await _salaryService.GetListAsync(new SalaryFilterDto(selectedYear, selectedMonth, selectedEmployee));
        var model = BuildIndexViewModel(result);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> AddEdit(Guid? id)
    {
        var data = await _salaryService.GetFormDataAsync(id);
        var model = BuildEditViewModel(data);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEdit(SalaryEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillEditLookupsAsync(model);
            return View(model);
        }

        try
        {
            await _salaryService.SaveAsync(new SaveSalaryRecordDto
            {
                Id = model.Id,
                EmployeeId = model.EmployeeId!.Value,
                Year = model.Year,
                Month = model.Month,
                Allowances = model.Allowances,
                AbsentDays = model.AbsentDays,
                SickLeaveDays = model.SickLeaveDays,
                AnnualLeaveDays = model.AnnualLeaveDays,
                Deductions = model.Deductions,
                Bonuses = model.Bonuses
            });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await FillEditLookupsAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = model.Id.HasValue ? " „  ÕœÌÀ «·”Ã· »‰Ã«Õ." : " „  ≈÷«›… «·”Ã· »‰Ã«Õ.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _salaryService.DeleteAsync(id);
        TempData["SuccessMessage"] = deleted ? " „ Õ–› «·”Ã· »‰Ã«Õ." : "«·”Ã· €Ì— „ÊÃÊœ.";
        return RedirectToAction(nameof(Index));
    }

    private static SalaryIndexViewModel BuildIndexViewModel(SalaryListResultDto result)
    {
        var monthCulture = new CultureInfo("ar");

        return new SalaryIndexViewModel
        {
            SelectedYear = result.ActiveFilter.Year,
            SelectedMonth = result.ActiveFilter.Month,
            SelectedEmployeeId = result.ActiveFilter.EmployeeId,
            Years =
            [
                new SelectListItem("ﬂ· «·”‰Ê« ", string.Empty),
                .. result.AvailableYears.Select(year => new SelectListItem(year.ToString(), year.ToString(), year == result.ActiveFilter.Year))
            ],
            Months =
            [
                new SelectListItem("ﬂ· «·‘ÂÊ—", string.Empty),
                .. Enumerable.Range(1, 12).Select(month => new SelectListItem(
                    monthCulture.DateTimeFormat.GetMonthName(month),
                    month.ToString(),
                    month == result.ActiveFilter.Month))
            ],
            Employees =
            [
                new SelectListItem("ﬂ· «·„ÊŸ›Ì‰", string.Empty),
                .. result.Employees.Select(employee => new SelectListItem(
                    employee.FullName,
                    employee.Id.ToString(),
                    employee.Id == result.ActiveFilter.EmployeeId))
            ],
            Records =
            [
                .. result.Records.Select(record => new SalaryRecordViewModel
                {
                    Id = record.Id,
                    EmployeeId = record.EmployeeId,
                    EmployeeName = record.EmployeeName,
                    JobTitle = record.JobTitle,
                    Year = record.Year,
                    Month = record.Month,
                    MonthName = monthCulture.DateTimeFormat.GetMonthName(record.Month),
                    BasicSalary = record.BasicSalary,
                    Allowances = record.Allowances,
                    TotalSalary = record.TotalSalary,
                    WorkDays = record.WorkDays,
                    AbsentDays = record.AbsentDays,
                    SickLeaveDays = record.SickLeaveDays,
                    AnnualLeaveDays = record.AnnualLeaveDays,
                    TotalDeductions = record.TotalDeductions,
                    Bonuses = record.Bonuses,
                    NetSalary = record.NetSalary
                })
            ]
        };
    }

    private static SalaryEditViewModel BuildEditViewModel(SalaryFormDataDto data)
    {
        var monthCulture = new CultureInfo("ar");

        return new SalaryEditViewModel
        {
            Id = data.Id,
            EmployeeId = data.SelectedEmployeeId,
            Year = data.Year,
            Month = data.Month,
            Allowances = data.Allowances,
            AbsentDays = data.AbsentDays,
            SickLeaveDays = data.SickLeaveDays,
            AnnualLeaveDays = data.AnnualLeaveDays,
            Deductions = data.Deductions,
            Bonuses = data.Bonuses,
            Employees =
            [
                new SelectListItem("-- «Œ — «·„ÊŸ› --", string.Empty),
                .. data.Employees.Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString(), employee.Id == data.SelectedEmployeeId))
            ],
            Months =
            [
                .. Enumerable.Range(1, 12).Select(month => new SelectListItem(
                    monthCulture.DateTimeFormat.GetMonthName(month),
                    month.ToString(),
                    month == data.Month))
            ]
        };
    }

    private async Task FillEditLookupsAsync(SalaryEditViewModel model)
    {
        var data = await _salaryService.GetFormDataAsync(model.Id);
        var rebuilt = BuildEditViewModel(data);
        model.Employees = rebuilt.Employees;
        model.Months = rebuilt.Months;
    }
}
