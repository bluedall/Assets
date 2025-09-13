
public enum DifficultyLevel
{
    Easy,
    Normal,
    Hard
}
public enum EnemyType
{
    Fast,
    Armor
}

[System.Serializable]
public class GameDifficultySettings
{
    public DifficultyLevel level;
    public float spawnTime = 2f; // فاصله زمانی بین اسپاون‌ها
    public int spawnCount = 1;   // چند دشمن در هر تیک اسپاون شوند (قابل تنظیم در Inspector)
}
