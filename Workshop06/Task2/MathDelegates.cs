namespace Workshop06.Task2
{
    public delegate int Calculate(int a, int b);

    public class MathDelegates
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
    }
}
