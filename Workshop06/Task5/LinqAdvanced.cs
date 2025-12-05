using System;
using System.Linq;
using System.Collections.Generic;

namespace Workshop06.Task5
{
    public class LinqAdvanced
    {
        public void Run()
        {
            // 1️⃣ Aggregation
            var sales = new List<CashierSales>
            {
                new CashierSales{CashierName="A", Sales=5000},
                new CashierSales{CashierName="B", Sales=3000},
                new CashierSales{CashierName="C", Sales=8000}
            };

            Console.WriteLine("\nTotal Cashiers: " + sales.Count());
            Console.WriteLine("Total Sales: " + sales.Sum(s => s.Sales));
            Console.WriteLine("Highest: " + sales.Max(s => s.Sales));
            Console.WriteLine("Lowest: " + sales.Min(s => s.Sales));
            Console.WriteLine("Average: " + sales.Average(s => s.Sales));

            // 2️⃣ Quantifiers (Any/All)
            var applicants = new List<Applicant>
            {
                new Applicant{Name="Ram", Age=17},
                new Applicant{Name="Sita", Age=19}
            };

            Console.WriteLine("\nAny under 18: " + applicants.Any(a => a.Age < 18));
            Console.WriteLine("All above 16: " + applicants.All(a => a.Age > 16));

            // 3️⃣ Element operators
            var songs = new List<Music>
            {
                new Music{Title="Song A", DurationSeconds=240},
                new Music{Title="Song B", DurationSeconds=180},
                new Music{Title="Song C", DurationSeconds=500}
            };

            Console.WriteLine("\nFirst Song: " + songs.First().Title);
            Console.WriteLine("Last Song: " + songs.Last().Title);
            Console.WriteLine("First >4min: " + songs.First(s => s.DurationSeconds > 240).Title);

            var safe = songs.FirstOrDefault(s => s.DurationSeconds > 600);
            Console.WriteLine("Safe 10min+: " + (safe?.Title ?? "No Song"));
        }
    }
}
