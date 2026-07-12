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
    private readonly IPurchaseRepository _purchaseService;

    public PurchaseController(IPurchaseRepository purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost]
    public async Task<IActionResult> AddPurchase(PurchaseRequest request)
    {
        var result = await _purchaseService.AddPurchaseAsync(request);

        return Ok(result);
    }
    [HttpGet("summary")]

    [Authorize]

    public async Task<IActionResult> Summary()
    {


        var result =
        await _purchaseService.GetSummary();



        return Ok(new
        {

            success = true,

            data = result

        });


    }
}