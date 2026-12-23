using C64Trainers.Wpf;
using KarateChampTrainer.Game;

namespace KarateChampTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(KarateChampGame.Definition));
}
