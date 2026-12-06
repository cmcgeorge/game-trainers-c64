using C64Trainers.Wpf;
using KungFuMasterTrainer.Game;

namespace KungFuMasterTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(KungFuMasterGame.Definition));
}
