using Cinema.API.Models;
using Cinema.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HallsController : ControllerBase
    {
        private readonly IHallService _hallService;
        private readonly ILogger<HallsController> _logger;

        public HallsController(IHallService hallService, ILogger<HallsController> logger)
        {
            _hallService = hallService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hall>>> GetAllHalls()
        {
            _logger.LogInformation("GET: All halls requested");
            var halls = await _hallService.GetAllHallsAsync();
            return Ok(halls);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hall>> GetHallById(int id)
        {
            _logger.LogInformation($"GET: Hall {id} requested");
            var hall = await _hallService.GetHallByIdAsync(id);

            if (hall == null)
                return NotFound(new { message = "Hall not found" });

            return Ok(hall);
        }

        [HttpGet("{id}/seats")]
        public async Task<ActionResult<IEnumerable<Seat>>> GetHallSeats(int id)
        {
            _logger.LogInformation($"GET: Seats for hall {id} requested");

            var hallExists = await _hallService.HallExistsAsync(id);
            if (!hallExists)
                return NotFound(new { message = "Hall not found" });

            var seats = await _hallService.GetHallSeatsAsync(id);
            return Ok(seats);
        }

        [HttpPost]
        public async Task<ActionResult<Hall>> CreateHall([FromBody] Hall hall)
        {
            _logger.LogInformation($"POST: Creating hall {hall.Name}");

            try
            {
                var createdHall = await _hallService.CreateHallAsync(hall);
                return CreatedAtAction(nameof(GetHallById), new { id = createdHall.Id }, createdHall);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHall(int id, [FromBody] Hall hall)
        {
            _logger.LogInformation($"PUT: Updating hall {id}");

            try
            {
                var updatedHall = await _hallService.UpdateHallAsync(id, hall);
                return Ok(updatedHall);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHall(int id)
        {
            _logger.LogInformation($"DELETE: Hall {id} requested");

            var result = await _hallService.DeleteHallAsync(id);

            if (!result)
                return NotFound(new { message = "Hall not found" });

            return NoContent();
        }
    }
}
