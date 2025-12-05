using System;
using Workshop06.Task1;
using Workshop06.Task2;
using Workshop06.Task3;
using Workshop06.Task4;
using Workshop06.Task5;
using Workshop06.Task6;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== TASK 1 ===");
        var rect = new Rectangle(5, 3);
        Console.WriteLine($"Area: {rect.Area}, Perimeter: {rect.Perimeter}");

        Console.WriteLine("\n=== TASK 2 ===");
        var math = new MathDelegates();
        Calculate calc = math.Add;
        Console.WriteLine("Add: " + calc(10, 5));
        calc = math.Subtract;
        Console.WriteLine("Subtract: " + calc(10, 5));

        var disc = new DiscountDelegates();
        var priceCalc = new PriceCalculator();
        Console.WriteLine("Festival Discount: " +
            priceCalc.CalculateFinalPrice(1000, disc.FestivalDiscount));
        Console.WriteLine("Seasonal Discount: " +
            priceCalc.CalculateFinalPrice(1000, disc.SeasonalDiscount));
        Console.WriteLine("30% Lambda Discount: " +
            priceCalc.CalculateFinalPrice(1000, p => p * 0.70)); // 30% discount

        Console.WriteLine("\n=== TASK 3 ===");
        var np = new NumberProcessor();
        Console.WriteLine("Even numbers from [2, 11, 4, 15]:");
        np.ProcessNumbers(new[] { 2, 11, 4, 15 }, n => n % 2 == 0);

        Console.WriteLine("\n=== TASK 4 ===");
        new LinqBasics().Run();

        Console.WriteLine("\n=== TASK 5 ===");
        new LinqAdvanced().Run();

        Console.WriteLine("\n=== TASK 6 ===");
        new TourAnalysis().Run();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
