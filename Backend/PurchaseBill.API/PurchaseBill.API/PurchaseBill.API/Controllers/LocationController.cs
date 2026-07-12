using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseBill.API;



namespace PurchaseBill.API.Controllers
{

    [Authorize]
    [ApiController]

    [Route("api/location")]

    public class LocationController : ControllerBase
    {


        private readonly ILocationRepository repository;



        public LocationController(
        ILocationRepository repository)
        {

            this.repository = repository;

        }




        [HttpGet]

        [Authorize]

        public async Task<IActionResult> Get()
        {


            var data =
            await repository.GetLocations();



            return Ok(new
            {

                success = true,

                data = data

            });


        }



    }


}