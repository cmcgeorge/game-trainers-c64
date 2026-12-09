using C64Trainers.Wpf;
using JetSetWillyTrainer.Game;

namespace JetSetWillyTrainer;

internal static class Program
{
    [STAThread]
    private static void Main() => TrainerWindow.RunApplication(() => new TrainerWindow(JetSetWillyGame.Definition, ("Rooms", trainer => new RoomsView(trainer))));
}
