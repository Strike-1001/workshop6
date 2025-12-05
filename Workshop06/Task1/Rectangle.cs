namespace Workshop06.Task1
{
    public class Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        // Expression-bodied constructor
        public Rectangle(double length, double width)
            => (Length, Width) = (length, width);

        // Expression-bodied properties
        public double Area => Length * Width;
        public double Perimeter => 2 * (Length + Width);

        // Expression-bodied method
        public double Diagonal() => Math.Sqrt(Length * Length + Width * Width);
    }
}
