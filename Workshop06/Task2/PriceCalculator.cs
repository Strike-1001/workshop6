namespace Workshop06.Task2
{
    public class PriceCalculator
    {
        public double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
            => strategy(originalPrice);
    }
}
