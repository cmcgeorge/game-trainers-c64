using C64Trainers.Wpf;
using TransformersTrainer.Game;

namespace TransformersTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(TransformersGame.Definition));
}
