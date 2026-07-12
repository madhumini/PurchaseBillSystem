using Microsoft.AspNetCore.Mvc;
using PurchaseBill.Application.Interfaces;
using PurchaseBill.Domain;

namespace PurchaseBill.API.Controllers
{
[ApiController]

[Route("api/auth")]

public class AuthController : ControllerBase
    {


        private readonly IAuthRepository service;


        public AuthController(
        IAuthRepository service)
        {
            this.service = service;
        }



        [HttpPost("login")]

        public async Task<IActionResult> Login(
        LoginRequest request)
        {


            var result =
            await service.Login(request);


            return Ok(result);


        }

    }
}
