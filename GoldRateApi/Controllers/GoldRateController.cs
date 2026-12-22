using GoldRateApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoldRateApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GoldRateController : ControllerBase
    {
        private readonly GoldRateService _goldRateService;

        public GoldRateController(GoldRateService goldRateService)
        {
            _goldRateService = goldRateService;
        }

        // URL: GET /api/goldrate?metal=XAU&currency=INR&date=2026-12-20
        [HttpGet]
        public async Task<IActionResult> GetRate([FromQuery] string metal = "XAU", [FromQuery] string currency = "INR", [FromQuery] string? date = null)
        {
            var data = await _goldRateService.GetRateAsync(metal, currency, date);
            if (data == null)
            {
                return BadRequest(new { message = "Error fetching data from GoldAPI. Please check your API key or usage limit." });
            }
            return Ok(data);
        }
    }
}
