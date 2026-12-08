using C64Trainers.Wpf;
using KaneTrainer.Game;

namespace KaneTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(KaneGame.Definition));
}
