using Microsoft.EntityFrameworkCore;
using FlightBoard.Models;

namespace FlightBoard.Data;

public class FlightDbContext : DbContext
{
    public FlightDbContext(DbContextOptions<FlightDbContext> options) : base(options) { }

    public DbSet<Flight> Flights => Set<Flight>();
}