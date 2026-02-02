using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Marking.Services
{
    public class TimeService
    {
        public static (DateTime Start, DateTime Expiry) GetMarkingDates(int shelfLifeHours)
        {
            DateTime now = DateTime.Now;
            DateTime start = now.Hour < 11
                ? now.Date.AddHours(11)
                : now.Date.AddDays(1).AddHours(11);

            DateTime expiry = start.AddHours(shelfLifeHours);

            expiry = new DateTime(expiry.Year, expiry.Month, expiry.Day, expiry.Hour, expiry.Minute, 0);

            return (start, expiry);
        }
    }
}
