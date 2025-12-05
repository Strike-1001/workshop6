using System;

namespace Workshop06.Task3
{
    public class NumberProcessor
    {
        public void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var n in numbers)
            {
                if (condition(n))
                    Console.WriteLine(n);
            }
        }
    }
}
