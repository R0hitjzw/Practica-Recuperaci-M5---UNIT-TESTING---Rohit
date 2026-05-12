namespace GameScore.Tests;

using GameScore.Domain;

public class RankingTests
{
    [Fact]
    public void Ranking_CanRegisterPlayerScore()
    {
        var ranking = new Ranking();
        var entry = new PlayerScore("Rohit", 500);
        ranking.Register(entry);
        Assert.Single(ranking.GetSortedByScore());
        // comprovar que el registre s'ha afegit al ranking
        // GetSortedByScore, hauria de retornar una llista amb un sol jugador
    }

    [Fact]
    public void Ranking_ReturnsHighestScoreCorrectly()
    {
        var ranking = new Ranking();
        ranking.Register(new PlayerScore("Rohit", 500));
        ranking.Register(new PlayerScore("Ana", 800)); // puntuació més alta
        ranking.Register(new PlayerScore("Luis", 300));
        Assert.Equal(800, ranking.GetHighestScore());
        // comprovar que GetHighestScore retorna la puntuació més alta
        // 800 es la puntuació més alta entre les registrades
    }

    [Fact]
    public void Ranking_ReturnsSortedByScoreDescending()
    {
        var ranking = new Ranking();
        ranking.Register(new PlayerScore("Rohit", 500));
        ranking.Register(new PlayerScore("Ana", 800));
        ranking.Register(new PlayerScore("Luis", 300));
        var sorted = ranking.GetSortedByScore();
        Assert.Equal(800, sorted[0].Score);
        Assert.Equal(500, sorted[1].Score);
        Assert.Equal(300, sorted[2].Score);
        // GetSortedByScore, hauria de retornar els jugadors 
        // ordenats de major a menor puntuació
    }

    [Fact]
    public void PlayerScore_WithNegativeScore_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => new PlayerScore("Rohit", -1));
        // no poden haver jugadors amb puntuació negativa, llança ArgumentException
    }
}