namespace GameScore.Tests;

using GameScore.Domain;

public class PlayerTests
{
    [Fact]
    public void NewPlayer_ScoreStartsAtZero()
    {
        var player = new Player("Rohit");
        Assert.Equal(0, player.Score); 
        // verifico que la puntuació del jugador realment es 0 al començar el joc
    }

    [Fact]
    public void EarnPoints_IncreasesScoreCorrectly()    
    {
        var player = new Player("Rohit");
        player.EarnPoints(100);
        Assert.Equal(100, player.Score);
        // EarnPoints, hauria de sumar 100 punts a la puntuació del jugador
        // es comporva que sigui aixi, 
        // donat que 0 + 100 = 100
    }

    [Fact]
    public void EarnPoints_WithZero_ThrowsException()
    {
        var player = new Player("Rohit");
        Assert.Throws<ArgumentException>(() => player.EarnPoints(0));
        // error si la punutació que es suma es 0, ja que el metode nomes accepat punts +
        // https://learn.microsoft.com/es-es/dotnet/api/system.argumentexception?view=netframework-4.8.1&viewFallbackFrom=net-10.0
    }

    [Fact]
    public void EarnPoints_WithNegative_ThrowsException()
    {
        var player = new Player("Rohit");
        Assert.Throws<ArgumentException>(() => player.EarnPoints(-50));
        // error si la punutació que es suma es -50, ja que el metode nomes accepat punts +
    }

    [Fact]
    public void TakeDamage_DecreasesLivesCorrectly()
    {
        var player = new Player("Rohit");
        player.TakeDamage();
        Assert.Equal(2, player.Lives);
        // comprovar que TakeDamage, diminueix la vida i com que comença amb 3,
        // al treure-li una li queden 2.
        // 3 - 1 = 2
    }

    [Fact]
    public void IsAlive_ReturnsTrueWhileHasLives()
    {
        var player = new Player("Rohit");
        Assert.True(player.IsAlive());
        // IsAlive returns True, si el jugador = VIU -> IsAlive returns True
    }

    [Fact]
    public void IsAlive_ReturnsFalseWhenNoLivesLeft()
    {
        var player = new Player("Rohit");
        player.TakeDamage();
        player.TakeDamage();
        player.TakeDamage();
        Assert.False(player.IsAlive());
        // TakeDamage, VIDES INCIALS = 3
        // 3 - 1 - 1 - 1 = 0
        // jugador = MORT -> IsAlive returns False
    }

    [Fact]
    public void TakeDamage_WhenAlreadyDead_ThrowsException()
    {
        var player = new Player("Rohit");
        player.TakeDamage();
        player.TakeDamage();
        player.TakeDamage();
        Assert.Throws<InvalidOperationException>(() => player.TakeDamage());
        // lo mateix que abans, pero si el jugador ja esta mort, no et deixe treure mes vides
        // llança InvalidOperationException
    }

    [Fact]
    public void NewPlayer_WithEmptyUsername_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new Player(""));
        // el nom NO pot estar buit.
    }
}