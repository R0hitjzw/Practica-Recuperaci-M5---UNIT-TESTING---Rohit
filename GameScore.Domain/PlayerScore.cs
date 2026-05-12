namespace GameScore.Domain;

public class PlayerScore
{
    public string Username { get; }
    public int Score { get; }

    public PlayerScore(string username, int score)
    {
        if (score < 0)
            throw new ArgumentException("La puntuación no puede ser negativa.");
        Username = username;
        Score = score;
    }
}