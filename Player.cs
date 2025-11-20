public class Player
{
    public string playerName;
    public int level;
    public int health;

    // Default constructor
    public Player()
    {
        playerName = "Unknown";
        level = 1;
        health = 100;

        Console.WriteLine("Default constructor has been called");
    }

    // Parameter constructor
    public Player(string playerName, int level, int health)
    {
        this.playerName = playerName;
        this.level = level;
        this.health = health;
    }
}
