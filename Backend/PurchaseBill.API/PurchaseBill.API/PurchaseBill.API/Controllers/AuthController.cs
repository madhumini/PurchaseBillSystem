using Microsoft.AspNetCore.Mvc;

namespace PurchaseBill.API.Controllers
{
[ApiController]

[Route("api/auth")]

public class AuthController : ControllerBase
    {


        private readonly IAuthService service;


        public AuthController(
        IAuthService service)
        {
            this.service = service;
        }



        [HttpPost("login")]

        public async Task<IActionResult> Login(
        LoginRequestDto request)
        {


            var result =
            await service.Login(request);


            return Ok(result);


        }

    }
}
