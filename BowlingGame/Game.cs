using System;
using System.Collections.Generic;
Console.WriteLine("**********************************\n");
Console.WriteLine("*******BOWLING GAME SCORER********\n");

Game game = new();
int rollCount = 0;
int frameCount = 1;

while (frameCount <= 10)
{

    Console.WriteLine($"Frame {frameCount}");
    

    // First roll of the frame
    int roll1 = GetPinsInput("Roll 1: ");
    game.Roll(roll1);
    rollCount++;
    


    if (roll1 == 10)
    {
        Console.WriteLine("Strike!");
        frameCount++;

        continue;
    }
    
    // Second roll
    int roll2 = GetPinsInput("Roll 2: ");
    
    if (roll1 + roll2 > 10)
    {

        Console.WriteLine("Error: Total pins can't exceed 10! ");

        continue;
    }
    
    game.Roll(roll2);
    rollCount++;
    
    //Spare count
    if (roll1 + roll2 == 10)
    {
        Console.WriteLine("Spare!");
    }
    
    // 10th frame rule - bonus roll for strike or spare
    if (frameCount == 10 && roll1 + roll2 == 10)
    {
        int roll3 = GetPinsInput("Roll 3 (bonus): ");
        
        if (roll1 == 10 && roll2 == 10 && roll3 > 10)
        {
            Console.WriteLine("Error: Third roll can't exceed 10!");
            continue;
        }
        
        if (roll1 < 10 && roll2 + roll3 > 10)
        {
            Console.WriteLine("Error: Spare bonus can't exceed 10 pins!");
            continue;
        }
        
        game.Roll(roll3);
    }
    
    Console.WriteLine();
    frameCount++;
}

Console.WriteLine("********GAME OVER*******");
int totalScore = game.Score();

Console.WriteLine($"Final Score: {totalScore}");

//condition perfect game, score 300
if (totalScore == 300)
{
    Console.WriteLine("Perfect Game!");
}
//gutter game condition, score 0
else if (totalScore == 0)
{
    Console.WriteLine("Gutter Game...");
}

static int GetPinsInput(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        string? input = Console.ReadLine();
        
        if (string.IsNullOrEmpty(input) || !int.TryParse(input, out int pins))
        {
            Console.WriteLine("ONly enter a number.");
            continue;
        }
        
        if (pins < 0 || pins > 10)
        {
            Console.WriteLine("Only enter a number between 0 and 10.");
            continue;
        }
        
        return pins;
    }
}

// Class Game
public class Game
{
    // List pins
    private List<int> rolls = new();
    
    public void Roll(int pins)
    {
        rolls.Add(pins);
    }
    
    public int Score()
    {

        int score = 0;

        int rollIndex = 0;
        
        for (int frame = 0; frame < 10; frame++)
        {
            // Check strike
            if (rolls[rollIndex] == 10)
            {
                score += 10 + rolls[rollIndex + 1] + rolls[rollIndex + 2];
                rollIndex += 1;
            }
            // Check spare
            else if (rolls[rollIndex] + rolls[rollIndex + 1] == 10)
            {
                score += 10 + rolls[rollIndex + 2];
                rollIndex += 2;
            }
            // Check normal play
            else
            {
                score += rolls[rollIndex] + rolls[rollIndex + 1];
                rollIndex += 2;
            }
        }
        
        return score;
    }

    private bool IsStrike(int rollIndex)
    {
        return rolls[rollIndex] == 10;
    }

    private bool IsSpare(int rollIndex)
    {
        return rolls[rollIndex] + rolls[rollIndex + 1] == 10;
    }



    public int GetFrameScore(int frameNumber)
    {
        if (frameNumber < 1 || frameNumber > 10)
        {

            throw new ArgumentException("Needs to be between 1 and 10");

        }
        
        int score = 0;
        
        int rollIndex = 0;
        
        for (int frame = 0;  frame < frameNumber; frame++)
        {
            if (IsStrike(rollIndex))
            {
                score += 10 + rolls[rollIndex + 1] + rolls[rollIndex + 2];
                rollIndex += 1;
            }
            else if (IsSpare(rollIndex))
            {
                score += 10 + rolls[rollIndex + 2];
                rollIndex += 2;
            }
            else

            {
                score += rolls[rollIndex] + rolls[rollIndex + 1];

                rollIndex += 2;
            }
        }
        
        return score;
    }
}
