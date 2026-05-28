# Bowling Game Scorer

A bowling game scoring system written in C#.

## Features
- Score a complete 10-frame bowling game
- Handles strikes and spares
- Special 10th frame rules
- Console-based interactive interface
- Input validation

**Game.cs**
  - Console user interface and input handling
  - Game class with scoring logic  
  - Helper method `GetPinsInput()` for input validation
 
**GameTests.cs** - Unit tests using xUnit

## How It Works

### Game Class (inside Game.cs)

The `Game` class has the methods:

- **`Roll(pins)`** - to records a single roll
- **`Score()`** - to calculates the final score for all 10 frames
- **`GetFrameScore(frameNumber)`** - Gets cumulative score up to a specific frame

### Scoring Rules

- **Gutter Game**: All rolls = 0 → Score = 0
- **Normal Frame**: Score = sum of two rolls
- **Spare**: 10 pins in 2 rolls → Score = 10 + next roll bonus
- **Strike**: 10 pins in 1 roll → Score = 10 + next 2 rolls bonus  
- **10th Frame**: Special rule - if strike or spare, player gets a 3rd roll
- **Perfect Game**: All 12 strikes (10 frames + 2 bonuses) = 300 points

## Prerequisites

- .NET 6.0 SDK or later
- Terminal/Command prompt

## Building

```bash
dotnet build
```

## Running Tests

```bash
dotnet test
```

## Running the Application

```bash
cd BowlingGame
dotnet run
```