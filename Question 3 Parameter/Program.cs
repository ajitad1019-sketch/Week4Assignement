using AssignmentWeek4;

Console.Title = "Question 3 - Parameters";
Console.WriteLine("==========================================");
Console.WriteLine("        QUESTION 3: PARAMETER TYPES       ");
Console.WriteLine("==========================================");

ShopHelper shop = new ShopHelper();

// 1. Print price before and after adding 13% VAT
Console.WriteLine("\n--- 13% VAT Calculation (ref) ---");
double price = 1500.00;
Console.WriteLine($"Price before VAT : Rs. {price:N2}");
shop.AddVat(ref price);
Console.WriteLine($"Price after VAT  : Rs. {price:N2}");

// 2. Call GetMinMax() with two numbers and print min and max
Console.WriteLine("\n--- Min & Max (out) ---");
int firstNum = 45;
int secondNum = 12;
shop.GetMinMax(firstNum, secondNum, out int minValue, out int maxValue);
Console.WriteLine($"Numbers: {firstNum} and {secondNum}");
Console.WriteLine($"Min: {minValue} | Max: {maxValue}");

// 3. Call FindMax() with 4 numbers, then with 6 numbers
Console.WriteLine("\n--- FindMax (params) ---");
int maxOf4 = shop.FindMax(18, 92, 34, 61);
Console.WriteLine($"Max of 4 numbers (18, 92, 34, 61)             : {maxOf4}");

int maxOf6 = shop.FindMax(25, 110, 7, 88, 145, 53);
Console.WriteLine($"Max of 6 numbers (25, 110, 7, 88, 145, 53)    : {maxOf6}");
Console.WriteLine("==========================================");