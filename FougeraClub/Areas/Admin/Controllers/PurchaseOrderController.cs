using FougeraClub.Models.PurchaseOrders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FougeraClub.Areas.Admin.Controllers;

[Area("Admin")]
[Route("Admin/[controller]/[action]")]
public class PurchaseOrderController : Controller
{
    private static readonly List<PurchaseOrderListItemViewModel> SeedData =
    [
        new PurchaseOrderListItemViewModel { Id = 1001, SupplierName = "„Ê—œ 1", Date = new DateTime(2026, 5, 1), Notes = "√„— ‘—«¡ „” ·“„«  „ﬂ »Ì…" },
        new PurchaseOrderListItemViewModel { Id = 1002, SupplierName = "„Ê—œ 2", Date = new DateTime(2026, 7, 1), Notes = "√„— ‘—«¡ „Ê«œ ‰Ÿ«›…" },
        new PurchaseOrderListItemViewModel { Id = 1003, SupplierName = "„Ê—œ 3", Date = new DateTime(2026, 8, 12), Notes = "√„— ‘—«¡ √ÃÂ“…" }
    ];

    [HttpGet]
    public IActionResult Index(DateTime? fromDate, DateTime? toDate, string? supplier)
    {
        var query = SeedData.AsEnumerable();

        if (fromDate.HasValue)
        {
            query = query.Where(x => x.Date.Date >= fromDate.Value.Date);
        }

        if (toDate.HasValue)
        {
            query = query.Where(x => x.Date.Date <= toDate.Value.Date);
        }

        if (!string.IsNullOrWhiteSpace(supplier))
        {
            query = query.Where(x => x.SupplierName == supplier);
        }

        var items = query
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.Id)
            .ToList();

        var suppliers = SeedData
            .Select(x => x.SupplierName)
            .Distinct()
            .OrderBy(x => x)
            .Select(x => new SelectListItem(x, x, x == supplier))
            .ToList();

        var model = new PurchaseOrderIndexViewModel
        {
            FromDate = fromDate,
            ToDate = toDate,
            SelectedSupplier = supplier,
            Items = items,
            Suppliers = [new SelectListItem("ﬂ· «·„Ê—œÌ‰", string.Empty, string.IsNullOrWhiteSpace(supplier)), .. suppliers]
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult AddEdit()
    {
        TempData["SuccessMessage"] = "’›Õ… ≈÷«›… √„— ‘—«¡ Ã«Â“… ··—»ÿ ·«Õﬁ«.";
        return RedirectToAction(nameof(Index));
    }
}
