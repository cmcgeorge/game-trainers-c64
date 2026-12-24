using C64Trainers.Wpf;
using SpyHunterTrainer.Game;

namespace SpyHunterTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(SpyHunterGame.Definition));
}
