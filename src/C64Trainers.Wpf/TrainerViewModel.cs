using System.Collections.ObjectModel;
using C64Trainers.Core.Games;
using C64Trainers.Core.Memory;

namespace C64Trainers.Wpf;

/// <summary>The whole trainer, independent of any window.</summary>
public sealed class TrainerViewModel : ObservableObject, IDisposable
{
    internal const string GameGone = "The game is no longer running.";

    private readonly CancellationTokenSource _closing = new();
    private ViceProcess? _vice;
    private string _status, _message = "";
    private bool _busy, _connecting, _attached;

    /// <summary>Creates the view model for a game.</summary>
    public TrainerViewModel(GameDefinition game)
    {
        Session = new TrainerSession(game);
        Fields = new(game.Fields.Select(f => new FieldViewModel(this, f)));
        Patches = new(game.Patches.Select(p => new PatchViewModel(this, p)));
        Actions = new(game.Actions.Select((a, i) => new ActionViewModel(this, a, i)));
        FlagGroup = game.Flags.FirstOrDefault();
        Flags = new(game.Flags.SelectMany(g => g.Items.Select(i => new FlagViewModel(this, g, i))));
        _status = WaitingForVice;
    }

    /// <summary>The engine.</summary>
    public TrainerSession Session { get; }

    /// <summary>The game.</summary>
    public GameDefinition Game => Session.Game;

    /// <summary>Rows of the Values tab.</summary>
    public ObservableCollection<FieldViewModel> Fields { get; }

    /// <summary>Check boxes of the Cheats tab.</summary>
    public ObservableCollection<PatchViewModel> Patches { get; }

    /// <summary>Buttons of the Cheats tab.</summary>
    public ObservableCollection<ActionViewModel> Actions { get; }

    /// <summary>Item check boxes, if the game has any.</summary>
    public ObservableCollection<FlagViewModel> Flags { get; }

    /// <summary>The group <see cref="Flags"/> belong to.</summary>
    public GameFlags? FlagGroup { get; }

    /// <summary>Whether there are any item check boxes.</summary>
    public bool HasFlags => FlagGroup is not null;

    /// <summary>Connection status.</summary>
    public string Status { get => _status; private set => SetField(ref _status, value); }

    /// <summary>Result of the last thing the player did.</summary>
    public string Message { get => _message; private set => SetField(ref _message, value); }

    /// <summary>Whether the game is connected.</summary>
    public bool IsAttached { get => _attached; private set => SetField(ref _attached, value); }

    /// <summary>Whether an action is running.</summary>
    public bool IsBusy
    {
        get => _busy;
        private set { if (SetField(ref _busy, value)) RefreshActions(); }
    }

    /// <summary>Raised after every poll, with the latest memory or null when there is no game.</summary>
    public event Action<byte[]?>? Polled;

    private string WaitingForVice => $"Start {Game.Name} in VICE and this will connect by itself.";

    /// <summary>Connects directly to a machine instead of looking for VICE. Used by the tests.</summary>
    public bool Attach(IC64Memory memory)
    {
        bool ok = Session.Attach(memory);
        AfterPoll(ok);
        return ok;
    }

    /// <summary>One timer step: polls the game, or looks for it.</summary>
    public async Task PollAsync()
    {
        if (Session.IsAttached)
        {
            bool alive = Session.Tick();
            AfterPoll(alive);
            if (alive) return;
            ReleaseVice();
            Status = $"{Game.Name} has stopped. Load it again and this will reconnect.";
            return;
        }
        if (_connecting || _closing.IsCancellationRequested) return;
        _connecting = true;
        try { await ConnectAsync(); }
        catch (OperationCanceledException) { /* the window is closing */ }
        catch (Exception ex) { Status = "Couldn't look for VICE: " + ex.Message; }
        finally { _connecting = false; }
    }

    /// <summary>Shows a message.</summary>
    public void Say(string message) => Message = message;

    /// <summary>
    /// Asks a running action to stop. It still needs a moment to put back any code it changed, so wait for
    /// <see cref="IsBusy"/> to clear before disposing of the trainer.
    /// </summary>
    public void Cancel() => _closing.Cancel();

    /// <summary>Runs something that takes a moment, with the buttons disabled.</summary>
    public async void Run(Func<TrainerSession, CancellationToken, Task<string>> action)
    {
        if (IsBusy || _closing.IsCancellationRequested) return;
        IsBusy = true;
        try { Say(await action(Session, _closing.Token)); }
        catch (OperationCanceledException) { /* the window is closing */ }
        catch (Exception ex) { Say("That didn't work: " + ex.Message); }
        finally { IsBusy = false; }
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _closing.Cancel();
        Session.Detach();
        ReleaseVice();
    }

    private async Task ConnectAsync()
    {
        var (vice, status) = await Task.Run(Search);
        if (vice is null)
        {
            Status = status;
            return;
        }
        if (_closing.IsCancellationRequested || !Session.Attach(vice))
        {
            vice.Dispose();
            return;
        }
        _vice = vice;
        Session.Tick();
        AfterPoll(Session.IsAttached);
        Status = $"Connected to {Game.Name} in {vice}.";
    }

    private (ViceProcess? Vice, string Status) Search()
    {
        var running = ViceProcess.OpenAll(out bool denied);
        string status = running.Count > 0 ? $"VICE is running. Waiting for {Game.Name} to finish loading."
            : denied ? "Windows won't let the trainer into VICE. If VICE is running as administrator, run the trainer that way too."
            : WaitingForVice;
        ViceProcess? found = null;
        try
        {
            foreach (var candidate in running)
            {
                try
                {
                    if (!candidate.Locate(Game.Signatures, _closing.Token)) continue;
                    found = candidate;
                    break;
                }
                catch (AmbiguousRamException ex) { status = ex.Message; }
            }
        }
        finally
        {
            foreach (var candidate in running)
                if (candidate != found) candidate.Dispose();
        }
        return (found, status);
    }

    private void ReleaseVice()
    {
        _vice?.Dispose();
        _vice = null;
    }

    private void AfterPoll(bool alive)
    {
        IsAttached = alive;
        var ram = alive ? Session.Snapshot() : null;
        foreach (var field in Fields) field.Update(ram);
        foreach (var patch in Patches) patch.Update(ram);
        foreach (var flag in Flags) flag.Update(ram);
        RefreshActions();
        Polled?.Invoke(ram);
    }

    private void RefreshActions()
    {
        foreach (var action in Actions) action.Command.Refresh();
    }
}
