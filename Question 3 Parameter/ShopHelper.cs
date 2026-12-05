namespace AssignmentWeek4;

public class ShopHelper
{
    // 1. Modifies the original price variable directly by adding 13% VAT
    public void AddVat(ref double price)
    {
        price += price * 0.13;
    }

    // 2. Outputs both the smaller (min) and larger (max) numbers
    public void GetMinMax(int a, int b, out int min, out int max)
    {
        if (a < b)
        {
            min = a;
            max = b;
        }
        else
        {
            min = b;
            max = a;
        }
    }

    // 3. Accepts any number of int arguments and returns the largest one
    public int FindMax(params int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            throw new ArgumentException("Please provide at least one number.");
        }

        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        return max;
    }
}