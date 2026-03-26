namespace Core
{
    public static class GameStateManager
    {
        public static GameState CurrentState { get; private set; } = GameState.Playing;

        public static void SetState(GameState newState)
        {
            if (CurrentState == newState)
                return;

            CurrentState = newState;
        }
    }

    public enum GameState
    {
        Playing,
        LevelCompleted,
    }
}