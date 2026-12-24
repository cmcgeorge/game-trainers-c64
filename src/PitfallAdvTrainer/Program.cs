using C64Trainers.Wpf;
using PitfallAdvTrainer.Game;

namespace PitfallAdvTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(PitfallAdvGame.Definition));
}
