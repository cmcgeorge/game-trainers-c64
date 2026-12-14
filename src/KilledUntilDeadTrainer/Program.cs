using C64Trainers.Wpf;
using KilledUntilDeadTrainer.Game;

namespace KilledUntilDeadTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(KilledUntilDeadGame.Definition));
}
