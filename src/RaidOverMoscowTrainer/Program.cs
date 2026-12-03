using C64Trainers.Wpf;
using RaidOverMoscowTrainer.Game;

namespace RaidOverMoscowTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(RaidOverMoscowGame.Definition));
}
