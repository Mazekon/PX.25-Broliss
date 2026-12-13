namespace GameOfLife.Data
{
    public static class GameSettings
    {
        public const int DefaultMinSize = 2;
        public const int DefaultMaxSize = 10;
        public const int MaxGames = 1000;
        public const int MaxDisplayedGames = 8;
        public const int GenerationDelayMilliseconds = 500;
        public const int InputDelayMilliseconds = 50;
        public const double InitialAliveProbability = 0.25;
        public const string SaveFilePattern = "GameSave *.json";
    }
}