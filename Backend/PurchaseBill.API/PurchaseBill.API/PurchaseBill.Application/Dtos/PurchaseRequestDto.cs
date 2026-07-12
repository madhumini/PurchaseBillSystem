namespace PurchaseBill.Application.DTOs;

public class PurchaseRequestDto
{
    public string Batch { get; set; } = string.Empty;

    public List<PurchaseItemDto> Items { get; set; } = new();
}