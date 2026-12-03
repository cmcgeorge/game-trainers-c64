using C64Trainers.Wpf;
using GhostbustersTrainer.Game;

namespace GhostbustersTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(GhostbustersGame.Definition));
}
