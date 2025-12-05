using System;
using System.Linq;
using System.Collections.Generic;

namespace Workshop06.Task4
{
    public class LinqBasics
    {
        public void Run()
        {
            // 1️⃣ Square numbers
            var numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squared = numbers.Select(n => n * n);

            Console.WriteLine("Squared:");
            foreach (var s in squared) Console.WriteLine(s);

            // 2️⃣ Filter books > 1000
            var books = new List<Book>
            {
                new Book {Title="C# Pro", Price=1500},
                new Book {Title="Novel", Price=500},
                new Book {Title="AI Guide", Price=1200}
            };

            var premium = books.Where(b => b.Price > 1000);
            Console.WriteLine("\nPremium Books:");
            foreach (var b in premium) Console.WriteLine($"{b.Title} - Rs.{b.Price}");

            // 3️⃣ Sort students alphabetically
            var students = new List<Student>
            {
                new Student{Name="Sita"},
                new Student{Name="Ram"},
                new Student{Name="Aarav"}
            };

            var sorted = students.OrderBy(s => s.Name);
            Console.WriteLine("\nSorted Students:");
            foreach (var s in sorted) Console.WriteLine(s.Name);
        }
    }
}
