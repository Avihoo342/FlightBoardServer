namespace FlightBoard.Helpers
{
    public static class FlightStatusHelper
    {
        public static string GetStatus(DateTime departure)
        {
            var now = DateTime.UtcNow;
            var diff = departure - now;

            if (diff.TotalMinutes > 30)
                return "Scheduled";
            if (diff.TotalMinutes > 0)
                return "Boarding";
            if (diff.TotalMinutes > -60)
                return "Departed";
            return "Landed";
        }
    }
}
