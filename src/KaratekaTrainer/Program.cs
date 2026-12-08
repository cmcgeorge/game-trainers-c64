using C64Trainers.Wpf;
using KaratekaTrainer.Game;

namespace KaratekaTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(KaratekaGame.Definition));
}
