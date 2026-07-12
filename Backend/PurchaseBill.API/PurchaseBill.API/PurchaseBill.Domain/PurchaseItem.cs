namespace PurchaseBill.Domain.Entities;


public class PurchaseItem
{

    public string Item_Name { get; set; }

    public string Batch { get; set; }

    public decimal Standard_Cost { get; set; }

    public decimal Standard_Price { get; set; }

    public int Quantity { get; set; }

    public decimal Discount_Percentage { get; set; }

    public decimal Total_Cost { get; set; }

    public decimal Total_Selling { get; set; }

}