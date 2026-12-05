Console.Title = "Question 6 - Debugging";
Console.WriteLine("==========================================");
Console.WriteLine("          QUESTION 6: FACTORIAL DEBUG     ");
Console.WriteLine("==========================================");

// Fixed: initialize result to 1 instead of 0
int number = 6; // Changed from 5 to 6 to verify output is 720
long result = 1;

for (int i = 1; i <= number; i++)
{
    // Set breakpoint on this line (F9) and watch 'i' and 'result' with Step Over (F10)
    result *= i;
}

Console.WriteLine($"\nFactorial of {number}: {result}");
Console.WriteLine("==========================================");