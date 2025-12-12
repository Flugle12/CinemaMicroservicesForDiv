using System;
using Booking.API.Models;
using Booking.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Booking>> GetBookingById(int id)
    {
        _logger.LogInformation($"GET: Booking {id} requested");
        var booking = await _bookingService.GetBookingWithTicketsAsync(id);

        if (booking == null)
            return NotFound(new { message = "Booking not found" });

        return Ok(booking);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<Models.Booking>>> GetCustomerBookings(int customerId)
    {
        _logger.LogInformation($"GET: Bookings for customer {customerId} requested");
        var bookings = await _bookingService.GetCustomerBookingsAsync(customerId);
        return Ok(bookings);
    }

    [HttpGet("session/{sessionId}")]
    public async Task<ActionResult<IEnumerable<Models.Booking>>> GetSessionBookings(int sessionId)
    {
        _logger.LogInformation($"GET: Bookings for session {sessionId} requested");
        var bookings = await _bookingService.GetSessionBookingsAsync(sessionId);
        return Ok(bookings);
    }

    [HttpPost]
    public async Task<ActionResult<Models.Booking>> CreateBooking([FromBody] BookingRequest request)
    {
        _logger.LogInformation($"POST: Creating booking for customer {request.CustomerId}");

        try
        {
            var booking = await _bookingService.CreateBookingAsync(request);
            return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating booking: {ex.Message}");
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpDelete("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        _logger.LogInformation($"DELETE: Cancelling booking {id}");

        var result = await _bookingService.CancelBookingAsync(id);

        if (!result)
            return NotFound(new { message = "Booking not found" });

        return Ok(new { message = "Booking cancelled successfully" });
    }
}