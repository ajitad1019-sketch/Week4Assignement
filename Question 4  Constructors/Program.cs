using AssignmentWeek4;

Console.Title = "Question 4 - Constructors";
Console.WriteLine("==========================================");
Console.WriteLine("        QUESTION 4: CAR CONSTRUCTORS      ");
Console.WriteLine("==========================================");

// 1. Default constructor -> brand = "Unknown", color = "White", speed = 0
Car car1 = new Car();

// 2. Parameterized constructor -> all three fields set
Car car2 = new Car("Hyundai", "Red", 60);

// 3. Constructor with only brand -> color = "White", speed = 0
Car car3 = new Car("Toyota");

// Call SpeedUp(20) twice on car3 (0 -> 20 -> 40)
car3.SpeedUp(20);
car3.SpeedUp(20);

Console.WriteLine("\nCars in Garage:");
car1.DisplayCar();
car2.DisplayCar();
car3.DisplayCar();
Console.WriteLine("==========================================");