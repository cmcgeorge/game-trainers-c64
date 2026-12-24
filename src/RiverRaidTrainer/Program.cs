using C64Trainers.Wpf;
using RiverRaidTrainer.Game;

namespace RiverRaidTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(RiverRaidGame.Definition));
}
