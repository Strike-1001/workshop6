namespace Workshop06.Task2
{
    public delegate double DiscountStrategy(double price);

    public class DiscountDelegates
    {
        public double FestivalDiscount(double price) => price * 0.80;
        public double SeasonalDiscount(double price) => price * 0.90;
        public double NoDiscount(double price) => price;
    }
}
