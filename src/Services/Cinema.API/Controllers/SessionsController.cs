using Cinema.API.Models;
using Cinema.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ISessionService _sessionService;
        private readonly ILogger<SessionsController> _logger;

        public SessionsController(ISessionService sessionService, ILogger<SessionsController> logger)
        {
            _sessionService = sessionService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CinemaSession>>> GetAllSessions()
        {
            _logger.LogInformation("GET: All sessions requested");
            var sessions = await _sessionService.GetAllSessionsAsync();
            return Ok(sessions);
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<CinemaSession>>> GetUpcomingSessions()
        {
            _logger.LogInformation("GET: Upcoming sessions requested");
            var sessions = await _sessionService.GetUpcomingSessionsAsync();
            return Ok(sessions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CinemaSession>> GetSessionById(int id)
        {
            _logger.LogInformation($"GET: Session {id} requested");
            var session = await _sessionService.GetSessionByIdAsync(id);

            if (session == null)
                return NotFound(new { message = "Session not found" });

            return Ok(session);
        }

        [HttpGet("hall/{hallId}")]
        public async Task<ActionResult<IEnumerable<CinemaSession>>> GetSessionsByHall(int hallId)
        {
            _logger.LogInformation($"GET: Sessions for hall {hallId} requested");
            var sessions = await _sessionService.GetSessionsByHallAsync(hallId);
            return Ok(sessions);
        }

        [HttpPost]
        public async Task<ActionResult<CinemaSession>> CreateSession([FromBody] CinemaSession session)
        {
            _logger.LogInformation($"POST: Creating session {session.MovieTitle}");

            try
            {
                var createdSession = await _sessionService.CreateSessionAsync(session);
                return CreatedAtAction(nameof(GetSessionById), new { id = createdSession.Id }, createdSession);
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSession(int id, [FromBody] CinemaSession session)
        {
            _logger.LogInformation($"PUT: Updating session {id}");

            try
            {
                var updatedSession = await _sessionService.UpdateSessionAsync(id, session);
                return Ok(updatedSession);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            _logger.LogInformation($"DELETE: Session {id} requested");

            var result = await _sessionService.DeleteSessionAsync(id);

            if (!result)
                return NotFound(new { message = "Session not found" });

            return NoContent();
        }
    }
}
