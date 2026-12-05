namespace AssignmentWeek4;

public class Mobile
{
    // Instance fields (unique to each Mobile object)
    public string brand;
    public string model;
    public double price;

    // Static field (shared across the entire Mobile class)
    public static int totalMobiles = 0;

    public void DisplayMobile()
    {
        Console.WriteLine($"  Brand: {brand,-12} | Model: {model,-16} | Price: ${price:N2}");
    }
}