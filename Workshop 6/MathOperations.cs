// Delegate that accepts two integers and returns an integer
public delegate int Calculate(int a, int b);

public class MathOperations
{
    // Adds two numbers
    public static int Add(int a, int b) => a + b;

    // Subtracts second number from first
    public static int Subtract(int a, int b) => a - b;
}
