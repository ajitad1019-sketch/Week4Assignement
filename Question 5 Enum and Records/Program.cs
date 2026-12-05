using Question_5_Enum_and_Records;

Console.Title = "Question 5 - Enum & Record";
Console.WriteLine("==========================================");
Console.WriteLine("        QUESTION 5: ENUM & RECORD         ");
Console.WriteLine("==========================================");

// --- Part 1: TrafficLight Enum ---
Console.WriteLine("\n--- Traffic Light Signal ---");
Console.Write("Enter a color (Red, Yellow, Green): ");
string? colorInput = Console.ReadLine();

if (Enum.TryParse<TrafficLight>(colorInput?.Trim(), ignoreCase: true, out TrafficLight light))
{
    switch (light)
    {
        case TrafficLight.Red:
            Console.WriteLine("Stop");
            break;
        case TrafficLight.Yellow:
            Console.WriteLine("Get Ready");
            break;
        case TrafficLight.Green:
            Console.WriteLine("Go");
            break;
        default:
            Console.WriteLine("Invalid color");
            break;
    }
}
else
{
    Console.WriteLine("Invalid color");
}

// --- Part 2: Song Record ---
Console.WriteLine("\n--- Song Record ---");
Song song1 = new Song("Shape of You", "Ed Sheeran", 233);
Song song2 = song1 with { title = "Bad Habits", duration = 231 };

Console.WriteLine($"Song 1: {song1}");
Console.WriteLine($"Song 2: {song2}");

// Deconstruct the first song into three variables and print them
var (title, singer, duration) = song1;
Console.WriteLine("\nDeconstructed Song 1:");
Console.WriteLine($"  Title   : {title}");
Console.WriteLine($"  Singer  : {singer}");
Console.WriteLine($"  Duration: {duration} seconds");
Console.WriteLine("==========================================");