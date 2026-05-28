using Xunit;

namespace BowlingGame.Tests;

public class GameTests
{
    [Fact]
    //Test Gutter Game, all 0
    public void GutterGame_Returns_Zero()
    {
        Game game = new();
        RollMultiple(game, 20, 0);

        int score = game.Score();

        Assert.Equal(0, score);
    }
    
    
    [Fact]
    //Test Perfect Game, 300
    public void PerfectGame_Returns_300()
    {
        Game game = new();
        RollMultiple(game, 12, 10);
        
        int score = game.Score();
        
        Assert.Equal(300, score);
    }
    
    //helper method
    private void RollMultiple(Game game, int times, int pins)
    {
        for (int i = 0; i < times; i++)

        {

            game.Roll(pins);
            
        }
    }
}
