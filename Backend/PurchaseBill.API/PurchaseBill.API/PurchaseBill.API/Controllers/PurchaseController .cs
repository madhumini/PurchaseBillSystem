using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseBill.Application.DTOs;
using PurchaseBill.Application.Interfaces;

namespace PurchaseBill.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchaseController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost]
    public async Task<IActionResult> AddPurchase(PurchaseRequestDto request)
    {
        var result = await _purchaseService.AddPurchase(request);

        return Ok(result);
    }
}