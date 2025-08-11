using Xunit;
using System;
using FlightBoard.Helpers;

namespace FlightBoard.Tests
{
    public class FlightStatusTests
    {
        [Fact]
        public void ScheduledFlight_Should_Have_Scheduled_Status()
        {
            var now = DateTime.UtcNow;
            var departure = now.AddHours(2);

            var status = FlightStatusHelper.GetStatus(departure);

            Assert.Equal("Scheduled", status);
        }

        [Fact]
        public void BoardingFlight_Should_Have_Boarding_Status()
        {
            var now = DateTime.UtcNow;
            var departure = now.AddMinutes(20);

            var status = FlightStatusHelper.GetStatus(departure);

            Assert.Equal("Boarding", status);
        }

        [Fact]
        public void DepartedFlight_Should_Have_Departed_Status()
        {
            var now = DateTime.UtcNow;
            var departure = now.AddMinutes(-30);

            var status = FlightStatusHelper.GetStatus(departure);

            Assert.Equal("Departed", status);
        }

        [Fact]
        public void LandedFlight_Should_Have_Landed_Status()
        {
            var now = DateTime.UtcNow;
            var departure = now.AddMinutes(-90);

            var status = FlightStatusHelper.GetStatus(departure);

            Assert.Equal("Landed", status);
        }

    }
}
