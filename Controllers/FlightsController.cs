using FlightBoard.Data;
using FlightBoard.Hubs;
using FlightBoard.Models;
using FlightBoard.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FlightBoard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly FlightDbContext _context;
    private readonly IHubContext<FlightHub> _hub;

    public FlightsController(FlightDbContext context, IHubContext<FlightHub> hub)
    {
        _context = context;
        _hub = hub;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var flights = await _context.Flights.ToListAsync();
        var enriched = flights.Select(f => new
        {
            f.Id,
            f.FlightNumber,
            f.Destination,
            f.DepartureTime,
            f.Gate,
            Status = FlightStatusHelper.GetStatus(f.DepartureTime)
        });

        return Ok(enriched);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? status, [FromQuery] string? destination)
    {
        var query = _context.Flights.AsQueryable();

        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(f => f.Destination.Contains(destination));

        var result = await query.ToListAsync();
        var now = DateTime.UtcNow;

        var enriched = result.Select(f => new
        {
            f.Id,
            f.FlightNumber,
            f.Destination,
            f.DepartureTime,
            f.Gate,
            Status = FlightStatusHelper.GetStatus(f.DepartureTime)
        });

        if (!string.IsNullOrWhiteSpace(status))
            enriched = enriched.Where(f => f.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        return Ok(enriched);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Flight flight)
    {
        if (flight.DepartureTime <= DateTime.UtcNow)
            return BadRequest("Departure time must be in the future.");

        if (await _context.Flights.AnyAsync(f => f.FlightNumber == flight.FlightNumber))
            return BadRequest("Flight number must be unique.");

        _context.Flights.Add(flight);
        await _context.SaveChangesAsync();

        var result = new
        {
            flight.Id,
            flight.FlightNumber,
            flight.Destination,
            flight.DepartureTime,
            flight.Gate,
            Status = FlightStatusHelper.GetStatus(flight.DepartureTime)
        };

        await _hub.Clients.All.SendAsync("FlightAdded", result);
        return CreatedAtAction(nameof(GetAll), result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Flight updated)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();

        flight.FlightNumber = updated.FlightNumber;
        flight.Destination = updated.Destination;
        flight.DepartureTime = updated.DepartureTime;
        flight.Gate = updated.Gate;

        await _context.SaveChangesAsync();

        var result = new
        {
            flight.Id,
            flight.FlightNumber,
            flight.Destination,
            flight.DepartureTime,
            flight.Gate,
            Status = FlightStatusHelper.GetStatus(flight.DepartureTime)
        };

        await _hub.Clients.All.SendAsync("FlightUpdated", result);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null) return NotFound();

        _context.Flights.Remove(flight);
        await _context.SaveChangesAsync();

        await _hub.Clients.All.SendAsync("FlightDeleted", id);
        return NoContent();
    }
}