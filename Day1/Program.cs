using Core;

int SolvePuzzle(string[] input, int initPosition = 50)
{
    // Number of times the puzzle stops at number 0
    int position = initPosition;
    int outputCount = 0;

    Console.WriteLine($"The dial starts by pointing at {position}");

    foreach (var rotation in input)
    {
        if (rotation.StartsWith('L'))
        {
            int steps = int.Parse(rotation[1..]);
            position = (position - steps + 100) % 100;
        }
        else if (rotation.StartsWith('R'))
        {
            int steps = int.Parse(rotation[1..]);
            position = (position + steps) % 100;
        }

        
        if (position == 0)
        {
            outputCount++;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"The dial stopped at 0! Total count: {outputCount}");
        }
        else
        {
            Console.ResetColor();
            Console.WriteLine($"The dial is rotated {rotation} to point at {position}");
        }        
    }    
    return outputCount;
}

int SolvePuzzlePartB(string[] lines, int initPosition = 50)
{
    // Number of times the puzzle stops at number 0
    int startingPoint = initPosition;
    int numberOfClicks = 0;

    Helper.WriteLine($"The dial starts by pointing at {startingPoint}");
        
    foreach (var line in lines)
    {
        int rotation = int.Parse(line[1..]) * (line[0] == 'L' ? -1 : 1);
        numberOfClicks += Math.Abs(rotation) / 100;
        var remainder = rotation % 100;
        var newPoint = startingPoint + remainder;

        if (newPoint >= 100)
        {
            numberOfClicks += 1;
            newPoint -= 100;
        }
        else if (newPoint <= 0)
        {
            if (startingPoint != 0)
                numberOfClicks += 1;
            if (newPoint < 0)
                newPoint += 100;
        }

        Helper.Write($"{rotation} ## From {startingPoint} {rotation} = {newPoint} ## ");
        Helper.WriteLine($"{numberOfClicks}", ConsoleColor.DarkYellow);      

        startingPoint = newPoint;
    }

    return numberOfClicks;
}

// Example
 string[] exampleInput = ["L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82", "R652", "L700", "L84"];
// int result = SolvePuzzle(exampleInput);
// int result = SolvePuzzlePartB(exampleInput);

string[] input = FileHelper.ReadAllLines("Input/Input.txt");
// int result = SolvePuzzle(input);
int result = SolvePuzzlePartB(input);

Console.WriteLine($"Example Input Result: {result}");
Console.ReadKey();

