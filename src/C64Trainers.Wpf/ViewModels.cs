using System.Collections.ObjectModel;
using System.Globalization;
using C64Trainers.Core.Games;

namespace C64Trainers.Wpf;

/// <summary>One row of the Values tab.</summary>
public sealed class FieldViewModel : ObservableObject
{
    private readonly TrainerViewModel _owner;
    private string _current = "–", _input = "";
    private bool _frozen;

    internal FieldViewModel(TrainerViewModel owner, GameField field)
    {
        _owner = owner;
        Field = field;
        SetCommand = new RelayCommand(Set, () => _owner.IsAttached && !field.ReadOnly);
        MaxCommand = new RelayCommand(() =>
        {
            Input = field.Maximum.ToString(CultureInfo.CurrentCulture);
            Set();
        }, () => _owner.IsAttached && !field.ReadOnly);
    }

    /// <summary>The field this row edits.</summary>
    public GameField Field { get; }

    /// <summary>Label.</summary>
    public string Name => Field.Name;

    /// <summary>Tool tip, with the allowed range.</summary>
    public string Help => Field.ReadOnly ? Field.Help : $"{Field.Help}\nAllowed: {Field.Show(Field.Minimum)} to {Field.Show(Field.Maximum)}.";

    /// <summary>False for a row that is only shown.</summary>
    public bool IsEditable => !Field.ReadOnly;

    /// <summary>UI automation id of the value; the other controls in the row add a suffix.</summary>
    public string Id => "field-" + Field.Key;

    /// <summary>UI automation id of the text box.</summary>
    public string InputId => Id + "-input";

    /// <summary>UI automation id of the Set button.</summary>
    public string SetId => Id + "-set";

    /// <summary>UI automation id of the Max button.</summary>
    public string MaxId => Id + "-max";

    /// <summary>UI automation id of the Freeze box.</summary>
    public string FreezeId => Id + "-freeze";

    /// <summary>The value now in the game.</summary>
    public string Current { get => _current; private set => SetField(ref _current, value); }

    /// <summary>What the player is typing. Polling never touches it.</summary>
    public string Input { get => _input; set => SetField(ref _input, value); }

    /// <summary>Whether the value is being held.</summary>
    public bool IsFrozen
    {
        get => _frozen;
        set
        {
            if (value == _frozen) return;
            if (!value)
            {
                _owner.Session.Unfreeze(Field);
                _owner.Say($"{Name} is no longer frozen.");
            }
            else
            {
                // Freeze at what was typed if it is a number, otherwise at whatever the game holds now.
                long? hold = Parse(Input) ?? _owner.Session.Read(Field);
                if (hold is null)
                {
                    OnChanged();
                    _owner.Say($"{Name} has no value to freeze yet.");
                    return;
                }
                _owner.Session.Freeze(Field, hold.Value);
                _owner.Say($"{Name} is frozen at {Field.Show(_owner.Session.FrozenValue(Field) ?? Field.Clamp(hold.Value))}.");
            }
            SetField(ref _frozen, value);
        }
    }

    /// <summary>Writes <see cref="Input"/> to the game.</summary>
    public RelayCommand SetCommand { get; }

    /// <summary>Writes the largest allowed value.</summary>
    public RelayCommand MaxCommand { get; }

    internal void Update(byte[]? ram)
    {
        Current = ram is not null && Field.Read(ram) is { } value ? Field.Show(value) : "–";
        SetCommand.Refresh();
        MaxCommand.Refresh();
    }

    private void Set()
    {
        if (Parse(Input) is not { } value)
        {
            _owner.Say($"Type a whole number for {Name}.");
            return;
        }
        long allowed = Field.Clamp(value);
        if (!_owner.Session.Set(Field, value))
        {
            _owner.Say(TrainerViewModel.GameGone);
            return;
        }
        Input = allowed.ToString(CultureInfo.CurrentCulture);
        _owner.Say(allowed == value ? $"{Name} set to {Field.Show(allowed)}." : $"{Name} set to {Field.Show(allowed)}, the nearest value the game allows.");
    }

    private static long? Parse(string text) =>
        long.TryParse(text.Trim(), NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign, CultureInfo.CurrentCulture, out long value) ? value : null;
}

/// <summary>One check box on the Cheats tab. It shows what is really in memory, so cheats a crack turned on show too.</summary>
public sealed class PatchViewModel : ObservableObject
{
    private readonly TrainerViewModel _owner;
    private bool _on;
    private string _note = "";

    internal PatchViewModel(TrainerViewModel owner, GamePatch patch)
    {
        _owner = owner;
        Patch = patch;
    }

    /// <summary>The patch this box controls.</summary>
    public GamePatch Patch { get; }

    /// <summary>Label.</summary>
    public string Name => Patch.Name;

    /// <summary>Explanation.</summary>
    public string Help => Patch.Help;

    /// <summary>UI automation id.</summary>
    public string Id => "patch-" + Patch.Key;

    /// <summary>A short remark when the memory isn't simply on or off.</summary>
    public string Note { get => _note; private set => SetField(ref _note, value); }

    /// <summary>Whether the patch is in place.</summary>
    public bool IsOn
    {
        get => _on;
        set
        {
            if (value == _on) return;
            _owner.Session.SetPatch(Patch, value);
            SetField(ref _on, value);
            _owner.Say(_owner.IsAttached ? $"{Name}: {(value ? "on" : "off")}." : $"{Name} will be turned {(value ? "on" : "off")} when the game is running.");
        }
    }

    internal void Update(byte[]? ram)
    {
        if (ram is null)
        {
            Note = "";
            return;
        }
        var state = Patch.GetState(ram);
        if (state is PatchState.On or PatchState.Off) SetField(ref _on, state == PatchState.On, nameof(IsOn));
        Note = state switch
        {
            PatchState.Partial => "partly on",
            PatchState.Unknown => "not available in this part of the game",
            _ => "",
        };
    }
}

/// <summary>One check box for an item held in a flag byte.</summary>
public sealed class FlagViewModel : ObservableObject
{
    private readonly TrainerViewModel _owner;
    private readonly GameFlags _flags;
    private bool _on;

    internal FlagViewModel(TrainerViewModel owner, GameFlags flags, GameFlag flag)
    {
        _owner = owner;
        _flags = flags;
        Flag = flag;
    }

    /// <summary>The bit this box controls.</summary>
    public GameFlag Flag { get; }

    /// <summary>Label.</summary>
    public string Name => Flag.Name;

    /// <summary>UI automation id.</summary>
    public string Id => $"flag-{Flag.Mask:x2}";

    /// <summary>Whether the bit is set.</summary>
    public bool IsOn
    {
        get => _on;
        set
        {
            if (value == _on) return;
            if (!_owner.Session.SetFlag(_flags, Flag, value))
            {
                OnChanged();
                _owner.Say(TrainerViewModel.GameGone);
                return;
            }
            SetField(ref _on, value);
            _owner.Say($"{Name} {(value ? "added" : "removed")}.");
        }
    }

    internal void Update(byte[]? ram) => SetField(ref _on, ram is not null && (ram[_flags.Address] & Flag.Mask) != 0, nameof(IsOn));
}

/// <summary>One button on the Cheats tab.</summary>
public sealed class ActionViewModel
{
    internal ActionViewModel(TrainerViewModel owner, GameAction action, int index)
    {
        Action = action;
        Id = "action-" + index;
        Command = new RelayCommand(() => owner.Run(action.Run), () => owner.IsAttached && !owner.IsBusy);
    }

    /// <summary>The action this button runs.</summary>
    public GameAction Action { get; }

    /// <summary>Label.</summary>
    public string Name => Action.Name;

    /// <summary>Tool tip.</summary>
    public string Help => Action.Help;

    /// <summary>UI automation id.</summary>
    public string Id { get; }

    /// <summary>Runs the action.</summary>
    public RelayCommand Command { get; }
}
