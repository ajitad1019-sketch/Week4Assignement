using AssignmentWeek4;

Console.Title = "Question 2 - Methods";
Console.WriteLine("==========================================");
Console.WriteLine("         QUESTION 2: UTILITY METHODS      ");
Console.WriteLine("==========================================");

UtilityHelper helper = new UtilityHelper();

// 1. Call GreetUser() twice: once with default greeting, once with named arguments
Console.WriteLine("\n--- Greetings ---");
helper.GreetUser("Rohan");
helper.GreetUser(name: "Sita", greeting: "Namaste");

// 2. Convert 37.5 Celsius and print the result
Console.WriteLine("\n--- Temperature Conversion ---");
double celsius = 37.5;
double fahrenheit = helper.CelsiusToFahrenheit(celsius);
Console.WriteLine($"{celsius} C = {fahrenheit:F1} F");

// 3. Ask user for a year (use int.TryParse) and print whether it is a leap year
Console.WriteLine("\n--- Leap Year Check ---");
Console.Write("Enter a year: ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int year))
{
    bool leap = helper.IsLeapYear(year);
    Console.WriteLine($"{year} is {(leap ? "a leap year" : "not a leap year")}.");
}
else
{
    Console.WriteLine("Invalid input! Please enter a valid integer year.");
}

// 4. Print SumTo(5)
Console.WriteLine("\n--- Recursive Sum ---");
int sumOfFive = helper.SumTo(5);
Console.WriteLine($"SumTo(5) = {sumOfFive}");
Console.WriteLine("==========================================");