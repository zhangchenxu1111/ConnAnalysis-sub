using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ConnAnalysis;

public sealed class AppSettings : INotifyPropertyChanged
{
    private string _defaultWireSpec = "1.0";

    public string DefaultWireSpec
    {
        get => _defaultWireSpec;
        set
        {
            if (_defaultWireSpec == value)
            {
                return;
            }

            _defaultWireSpec = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<MatchRule> MatchRules { get; init; } = [];

    public AppSettings Clone()
    {
        var clone = new AppSettings
        {
            DefaultWireSpec = DefaultWireSpec
        };

        foreach (var rule in MatchRules)
        {
            clone.MatchRules.Add(rule.Clone());
        }

        return clone;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public sealed class MatchRule
{
    public string Keyword { get; set; } = string.Empty;

    public string Note { get; set; } = string.Empty;

    public string WireSpec { get; set; } = string.Empty;

    public MatchRule Clone()
    {
        return new MatchRule
        {
            Keyword = Keyword,
            Note = Note,
            WireSpec = WireSpec
        };
    }
}
