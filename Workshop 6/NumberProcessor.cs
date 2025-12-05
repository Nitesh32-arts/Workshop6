using System;

public class NumberProcessor
{
    // Method that processes numbers based on a passed condition
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int num in numbers)
        {
            if (condition(num))   // apply the delegate condition
                Console.WriteLine(num);
        }
    }
}
