namespace sem_1_lab_12_game_world;
using GameReplay;
internal static class Program
{
    private static void Main()
    {
        IReplaySession session = new GameSession("world.txt", "interactions.txt");
        ReplayScreen.Run(session);
    }
}
