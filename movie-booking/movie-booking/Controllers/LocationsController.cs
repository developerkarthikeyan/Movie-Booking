using Microsoft.AspNetCore.Mvc;
using movie_booking.Services.Interfaces;

namespace movie_booking.Controllers
{
    [Route("api/locations")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        
        
        private readonly ILocationService locationService;
        
        public LocationsController(ILocationService locationService)
        {
            this.locationService = locationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await locationService.GetAllLocations());
        }
    }
}
