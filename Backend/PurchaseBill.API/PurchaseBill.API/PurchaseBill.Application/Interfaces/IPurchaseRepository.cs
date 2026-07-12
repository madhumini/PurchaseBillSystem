using PurchaseBill.Application.DTOs;

namespace PurchaseBill.Application.Interfaces;

public interface IPurchaseRepository
{
    Task<bool> AddPurchaseAsync(
        PurchaseRequest request
    );
    Task<object> GetSummary();
}