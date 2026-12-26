using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace movie_booking.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MovieController : ControllerBase
    {

        [HttpGet]
        public string test()
        {
            return "test";
        }
    }
}
