using PurchaseBill.Application.DTOs;

namespace PurchaseBill.Application.Interfaces;

public interface IPurchaseService
{
    Task<bool> AddPurchaseAsync(PurchaseRequestDto request);
}