using Microsoft.AspNetCore.Mvc.Rendering;

namespace FougeraClub.Models.PurchaseOrders;

public sealed class PurchaseOrderIndexViewModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SelectedSupplier { get; set; }

    public List<SelectListItem> Suppliers { get; set; } = [];
    public List<PurchaseOrderListItemViewModel> Items { get; set; } = [];

    public int TotalCount => Items.Count;
}
