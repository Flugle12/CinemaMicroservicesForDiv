using System;
using Booking.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly BookingDbContext _context;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(BookingDbContext context, ILogger<TicketsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("booking/{bookingId}")]
    public async Task<IActionResult> GetTicketsByBooking(int bookingId)
    {
        _logger.LogInformation($"GET: Tickets for booking {bookingId} requested");
        var tickets = await _context.Tickets
            .Where(t => t.BookingId == bookingId)
            .ToListAsync();

        return Ok(tickets);
    }

    [HttpGet("{ticketCode}")]
    public async Task<IActionResult> GetTicketByCode(string ticketCode)
    {
        _logger.LogInformation($"GET: Ticket {ticketCode} requested");
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.TicketCode == ticketCode);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found" });

        return Ok(ticket);
    }
}