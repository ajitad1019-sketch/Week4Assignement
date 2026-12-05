namespace AssignmentWeek4;

public class UtilityHelper
{
    // 1. Optional parameter 'greeting' defaults to "Hello"
    public void GreetUser(string name, string greeting = "Hello")
    {
        Console.WriteLine($"{greeting}, {name}!");
    }

    // 2. Converts Celsius to Fahrenheit: (C * 9 / 5) + 32
    public double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9.0 / 5.0) + 32.0;
    }

    // 3. Returns true if leap year, false otherwise
    public bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }

    // 4. Recursive method returning the sum of integers from 1 to n
    public int SumTo(int n)
    {
        if (n <= 0)
            return 0;

        if (n == 1)
            return 1; // Base case stops recursion

        return n + SumTo(n - 1); // Recursive call
    }
}