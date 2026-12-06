using C64Trainers.Wpf;
using MasterOfMagicTrainer.Game;

namespace MasterOfMagicTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(MasterOfMagicGame.Definition));
}
