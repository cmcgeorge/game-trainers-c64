using C64Trainers.Wpf;
using PhantomsOfTheAsteroidTrainer.Game;

namespace PhantomsOfTheAsteroidTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(PhantomsGame.Definition, ("Map", trainer => new MapView(trainer))));
}
