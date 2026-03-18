namespace FougeraClub.Models.PurchaseOrders;

public sealed class PurchaseOrderListItemViewModel
{
    public int Id { get; init; }
    public string SupplierName { get; init; } = string.Empty;
    public DateTime Date { get; init; }
    public string Notes { get; init; } = string.Empty;
}
