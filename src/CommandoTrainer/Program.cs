using C64Trainers.Wpf;
using CommandoTrainer.Game;

namespace CommandoTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(CommandoGame.Definition));
}
