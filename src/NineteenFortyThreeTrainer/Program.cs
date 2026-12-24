using C64Trainers.Wpf;
using NineteenFortyThreeTrainer.Game;

namespace NineteenFortyThreeTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(NineteenFortyThreeGame.Definition));
}
