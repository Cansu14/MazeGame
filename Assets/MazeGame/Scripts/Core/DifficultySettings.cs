
public static class DifficultySettings
{
    public const int PreviewMazeSize = 7;

    public static int GetMazeSize(GameManager.Difficulty difficulty)
    {
        switch (difficulty)
        {
            case GameManager.Difficulty.Easy:   return 15;
            case GameManager.Difficulty.Medium: return 20;
            case GameManager.Difficulty.Hard:   return 25;
            default:                            return 15;
        }
    }

    public static float GetTimeLimit(GameManager.Difficulty difficulty)
    {
        switch (difficulty)
        {
            case GameManager.Difficulty.Easy:   return 30f;
            case GameManager.Difficulty.Medium: return 60f;
            case GameManager.Difficulty.Hard:   return 90f;
            default:                            return 30f;
        }
    }
}
