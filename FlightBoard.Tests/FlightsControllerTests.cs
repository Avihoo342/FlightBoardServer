using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBoard.Controllers;
using FlightBoard.Models;
using FlightBoard.Hubs;
using Microsoft.AspNetCore.SignalR;
using Moq;
using FlightBoard.Data;

namespace FlightBoard.FlightBoard.Tests
{
    public class FlightsControllerTests
    {
        private FlightDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<FlightDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new FlightDbContext(options);
        }

        private IHubContext<FlightHub> GetMockedHub()
        {
            var mockClients = new Mock<IHubClients>();
            var mockClientProxy = new Mock<IClientProxy>();
            mockClients.Setup(clients => clients.All).Returns(mockClientProxy.Object);

            var mockHub = new Mock<IHubContext<FlightHub>>();
            mockHub.Setup(hub => hub.Clients).Returns(mockClients.Object);
            return mockHub.Object;
        }

        [Fact]
        public async Task GetAll_ReturnsAllFlightsWithStatuses()
        {
            var context = GetDbContext();
            context.Flights.Add(new Flight
            {
                Id = Guid.NewGuid(),
                FlightNumber = "AA100",
                Destination = "NYC",
                DepartureTime = DateTime.UtcNow.AddHours(2),
                Gate = "A1"
            });
            await context.SaveChangesAsync();

            var controller = new FlightsController(context, GetMockedHub());

            var result = await controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            var flights = result.Value as IEnumerable<object>;
            Assert.Single(flights);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_IfDepartureTimeInPast()
        {
            var controller = new FlightsController(GetDbContext(), GetMockedHub());

            var flight = new Flight
            {
                FlightNumber = "BB100",
                Destination = "LAX",
                DepartureTime = DateTime.UtcNow.AddMinutes(-5),
                Gate = "B2"
            };

            var result = await controller.Create(flight);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task Create_ShouldAddFlight_AndReturnCreated()
        {
            var context = GetDbContext();
            var controller = new FlightsController(context, GetMockedHub());

            var flight = new Flight
            {
                Id = Guid.NewGuid(),
                FlightNumber = "CC100",
                Destination = "SFO",
                DepartureTime = DateTime.UtcNow.AddHours(1),
                Gate = "C3"
            };

            var result = await controller.Create(flight);
            Assert.IsType<CreatedAtActionResult>(result);

            var saved = await context.Flights.FirstOrDefaultAsync(f => f.FlightNumber == "CC100");
            Assert.NotNull(saved);
        }

        [Fact]
        public async Task Delete_ShouldRemoveFlight_IfExists()
        {
            var context = GetDbContext();
            var flight = new Flight
            {
                Id = Guid.NewGuid(),
                FlightNumber = "DD100",
                Destination = "ORD",
                DepartureTime = DateTime.UtcNow.AddHours(3),
                Gate = "D4"
            };
            context.Flights.Add(flight);
            await context.SaveChangesAsync();

            var controller = new FlightsController(context, GetMockedHub());
            var result = await controller.Delete(flight.Id);

            Assert.IsType<NoContentResult>(result);
            Assert.False(context.Flights.Any(f => f.Id == flight.Id));
        }

        [Fact]
        public async Task Search_ShouldReturnFilteredResults_ByDestination()
        {
            var context = GetDbContext();
            context.Flights.AddRange(
                new Flight
                {
                    Id = Guid.NewGuid(),
                    FlightNumber = "AA101",
                    Destination = "NYC",
                    DepartureTime = DateTime.UtcNow.AddHours(1),
                    Gate = "A1"
                },
                new Flight
                {
                    Id = Guid.NewGuid(),
                    FlightNumber = "BB202",
                    Destination = "LON",
                    DepartureTime = DateTime.UtcNow.AddHours(1),
                    Gate = "B2"
                });
            await context.SaveChangesAsync();

            var controller = new FlightsController(context, GetMockedHub());

            var result = await controller.Search(null, "NYC") as OkObjectResult;

            Assert.NotNull(result);
            var flights = result.Value as IEnumerable<object>;
            Assert.Single(flights);
        }
    }
}
