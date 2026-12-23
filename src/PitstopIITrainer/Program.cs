using C64Trainers.Wpf;
using PitstopIITrainer.Game;

namespace PitstopIITrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(PitstopIIGame.Definition));
}
