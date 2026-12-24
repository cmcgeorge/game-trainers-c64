using C64Trainers.Wpf;
using PitfallIITrainer.Game;

namespace PitfallIITrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(PitfallIIGame.Definition));
}
