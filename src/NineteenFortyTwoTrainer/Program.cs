using C64Trainers.Wpf;
using NineteenFortyTwoTrainer.Game;

namespace NineteenFortyTwoTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(NineteenFortyTwoGame.Definition));
}
