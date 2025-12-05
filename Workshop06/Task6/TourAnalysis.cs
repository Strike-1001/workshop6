using System;
using System.Linq;
using System.Collections.Generic;

namespace Workshop06.Task6
{
    public class TourAnalysis
    {
        public void Run()
        {
            var tours = new List<TourBooking>
            {
                new TourBooking{CustomerName="Ram", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false},
                new TourBooking{CustomerName="Sita", Destination="Bangkok", Price=20000, DurationInDay=5, IsInternational=true},
                new TourBooking{CustomerName="Arjun", Destination="Dubai", Price=35000, DurationInDay=6, IsInternational=true}
            };

            // 1️⃣ Filter
            var filtered = tours.Where(t => t.Price > 10000 && t.DurationInDay > 4);

            // 2️⃣ Project
            var projected = filtered.Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            });

            // 3️⃣ Sort: Domestic → International, then by price
            var sorted = projected
                .OrderBy(t => t.Category)
                .ThenBy(t => t.Price);

            // 4️⃣ Display
            Console.WriteLine("\nTour Summary:");
            foreach (var t in sorted)
            {
                Console.WriteLine($"{t.CustomerName} → {t.Destination} | {t.Category} | Rs.{t.Price}");
            }
        }
    }
}
