namespace GameScore.Domain;

public class Player
{
    public string Username { get; }
    public int Score { get; private set; }
    public int Lives { get; private set; }

    public Player(string username)
    {
        ValidateUsername(username);
        Username = username;
        Score = 0;
        Lives = 3;
    }

    public void EarnPoints(int points)
    {
        ValidatePoints(points);
        Score += points;
    }

    public void TakeDamage()
    {
        if (!IsAlive())
            throw new InvalidOperationException("No se puede quitar vida a un jugador eliminado.");
        Lives--;
    }

    public bool IsAlive() => Lives > 0;

    private static void ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("El nombre de usuario no puede estar vacío.");
    }

    private static void ValidatePoints(int points)
    {
        if (points <= 0)
            throw new ArgumentException("Los puntos deben ser mayores que cero.");
    }
}