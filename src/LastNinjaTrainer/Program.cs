using C64Trainers.Wpf;
using LastNinjaTrainer.Game;

namespace LastNinjaTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(LastNinjaGame.Definition));
}
