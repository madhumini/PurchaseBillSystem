namespace PurchaseBill.Application.DTOs;

public class PurchaseRequest
{
    public int Location_Id { get; set; }

    public string Created_By { get; set; } = string.Empty;

    public List<PurchaseItem> Items { get; set; } = new();
}