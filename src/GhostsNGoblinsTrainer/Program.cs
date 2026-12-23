using C64Trainers.Wpf;
using GhostsNGoblinsTrainer.Game;

namespace GhostsNGoblinsTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(GhostsNGoblinsGame.Definition));
}
