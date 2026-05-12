namespace GameScore.Domain;

public class Ranking
{
    private readonly List<PlayerScore> _entries = new();

    public void Register(PlayerScore playerScore)
    {
        _entries.Add(playerScore);
    }

    public int GetHighestScore()
    {
        return _entries.Max(e => e.Score);
    }

    public List<PlayerScore> GetSortedByScore()
    {
        return _entries.OrderByDescending(e => e.Score).ToList();
    }
}