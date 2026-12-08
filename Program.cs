using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Type your text. Empty line to finish:");

        string text = "";
        string line = Console.ReadLine();

        while (line != null && line != "")
        {
            if (text != "")
            {
                text = text + "\n";
            }
            text = text + line;
            line = Console.ReadLine();
        }

        try
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();
            FizzBuzzResult result = detector.GetOverlappings(text);

            Console.WriteLine(result.outputString);
            Console.WriteLine("count: " + result.count);
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }
    }
}