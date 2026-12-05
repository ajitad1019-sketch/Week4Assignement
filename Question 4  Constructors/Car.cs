namespace AssignmentWeek4;

public class Car
{
    public string brand;
    public string color;
    public int speed;

    // 1. Default constructor
    public Car()
    {
        brand = "Unknown";
        color = "White";
        speed = 0;
    }

    // 2. Parameterized constructor setting all three fields
    public Car(string brand, string color, int speed)
    {
        this.brand = brand;
        this.color = color;
        this.speed = speed;
    }

    // 3. Constructor taking only brand, setting color = "White" and speed = 0
    public Car(string brand)
    {
        this.brand = brand;
        color = "White";
        speed = 0;
    }

    // Increases speed by the given amount
    public void SpeedUp(int amount)
    {
        if (amount > 0)
        {
            speed += amount;
        }
    }

    // Prints all fields of the car
    public void DisplayCar()
    {
        Console.WriteLine($"  Brand: {brand,-12} | Color: {color,-10} | Speed: {speed} km/h");
    }
}