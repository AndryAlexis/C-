
public class GameConfig {

    public const int MaxPlayers = 4;
    public const string GameTitle = "Arena";
    public static readonly Point DefaultSpawn = new Point(10, 20);
    public static readonly DateTime StartedAt = DateTime.Now;
    public static readonly int[] StartingScores = [0, 0, 0, 0];

    // public const Point InvalidSpawn = new Point(0, 0);
    // public const DateTime InvalidTime = DateTime.Now;

    // error CS0283: The type 'Point' cannot be declared const
    // error CS0283: The type 'DateTime' cannot be declared const
    // error CS0133: The expression being assigned to 'GameConfig.InvalidSpawn' must be constant
    // error CS0133: The expression being assigned to 'GameConfig.InvalidTime' must be constant
}