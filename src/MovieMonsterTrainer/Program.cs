using C64Trainers.Wpf;
using MovieMonsterTrainer.Game;

namespace MovieMonsterTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(MovieMonsterGame.Definition));
}
