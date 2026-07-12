using PurchaseBill.Application.DTOs;
using PurchaseBill.Application.Interfaces;

namespace PurchaseBill.Application.Services;

public class PurchaseService : IPurchaseRepository
{
    private readonly IPurchaseRepository _purchaseRepository;

    public PurchaseService(IPurchaseRepository purchaseRepository)
    {
        _purchaseRepository = purchaseRepository;
    }

    public async Task<bool> AddPurchaseAsync(PurchaseRequest request)
    {
        // Business Validation

        if (request == null)
            throw new Exception("Purchase request cannot be null.");

        if (request.Items == null || !request.Items.Any())
            throw new Exception("Please add at least one item.");

        // Calculate totals (don't trust values sent by the frontend)
        foreach (var item in request.Items)
        {
            item.TotalCost =
                (item.StandardCost * item.Quantity) -
                ((item.StandardCost * item.Quantity) * item.Discount / 100);

            item.TotalSelling =
                item.StandardPrice * item.Quantity;
        }

        return await _purchaseRepository.AddPurchaseAsync(request);
    }


    public Task<object> GetSummary()
    {
        throw new NotImplementedException();
    }
}