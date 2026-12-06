using C64Trainers.Wpf;
using BardsTaleTrainer.Game;

namespace BardsTaleTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(BardsTaleGame.Definition));
}
