using System;

public class FizzBuzzDetector
{
    public FizzBuzzResult GetOverlappings(string input)
    {
        if (input == null)
        {
            throw new ArgumentNullException();
        }

        if (input.Length < 7 || input.Length > 100)
        {
            throw new ArgumentException("Input length must be between 7 and 100");
        }

        string[] lines = input.Split('\n');
        int wordNumber = 0;
        int count = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string[] words = lines[i].Split(' ');

            for (int j = 0; j < words.Length; j++)
            {
                bool isWord = false;

                foreach (char c in words[j])
                {
                    if (char.IsLetterOrDigit(c))
                    {
                        isWord = true;
                    }
                }

                if (isWord)
                {
                    wordNumber++;

                    if (wordNumber % 15 == 0)
                    {
                        words[j] = "FizzBuzz";
                        count++;
                    }
                    else if (wordNumber % 3 == 0)
                    {
                        words[j] = "Fizz";
                        count++;
                    }
                    else if (wordNumber % 5 == 0)
                    {
                        words[j] = "Buzz";
                        count++;
                    }
                }
            }

            lines[i] = string.Join(" ", words);
        }

        FizzBuzzResult result = new FizzBuzzResult();
        result.outputString = string.Join("\n", lines);
        result.count = count;
        return result;
    }
}