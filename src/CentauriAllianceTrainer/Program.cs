using C64Trainers.Wpf;
using CentauriAllianceTrainer.Game;

namespace CentauriAllianceTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(CentauriAllianceGame.Definition, ("Map", trainer => new AreaMapView(trainer))));
}
