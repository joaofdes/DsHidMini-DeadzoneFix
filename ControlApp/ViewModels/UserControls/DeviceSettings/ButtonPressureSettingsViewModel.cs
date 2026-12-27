using Nefarius.DsHidMini.ControlApp.Models.DshmConfigManager;
using Nefarius.DsHidMini.ControlApp.Models.DshmConfigManager.Enums;

namespace Nefarius.DsHidMini.ControlApp.ViewModels.UserControls.DeviceSettings;

public class ButtonPressureSettingsViewModel : DeviceSettingsViewModel
{
    private readonly ButtonPressureSettings _tempBackingData = new();

    public ButtonPressureSettingsViewModel()
    {
        // Shown in two columns, so each row pairs the left and right half of the controller
        Buttons =
        [
            new ButtonThresholdViewModel("L2", () => _tempBackingData.L2, value => _tempBackingData.L2 = value, isTrigger: true),
            new ButtonThresholdViewModel("R2", () => _tempBackingData.R2, value => _tempBackingData.R2 = value, isTrigger: true),
            new ButtonThresholdViewModel("L1", () => _tempBackingData.L1, value => _tempBackingData.L1 = value),
            new ButtonThresholdViewModel("R1", () => _tempBackingData.R1, value => _tempBackingData.R1 = value),
            new ButtonThresholdViewModel("D-pad up", () => _tempBackingData.Up, value => _tempBackingData.Up = value),
            new ButtonThresholdViewModel("Triangle", () => _tempBackingData.Triangle, value => _tempBackingData.Triangle = value),
            new ButtonThresholdViewModel("D-pad left", () => _tempBackingData.Left, value => _tempBackingData.Left = value),
            new ButtonThresholdViewModel("Square", () => _tempBackingData.Square, value => _tempBackingData.Square = value),
            new ButtonThresholdViewModel("D-pad right", () => _tempBackingData.Right, value => _tempBackingData.Right = value),
            new ButtonThresholdViewModel("Circle", () => _tempBackingData.Circle, value => _tempBackingData.Circle = value),
            new ButtonThresholdViewModel("D-pad down", () => _tempBackingData.Down, value => _tempBackingData.Down = value),
            new ButtonThresholdViewModel("Cross", () => _tempBackingData.Cross, value => _tempBackingData.Cross = value)
        ];
    }

    protected override DeviceSubSettings _mySubSetting => _tempBackingData;

    public override SettingsModeGroups Group { get; } = SettingsModeGroups.ButtonPressure;

    public IReadOnlyList<ButtonThresholdViewModel> Buttons { get; }

    public bool IsEnabled
    {
        get => _tempBackingData.IsEnabled;
        set
        {
            _tempBackingData.IsEnabled = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    ///     Moves every button except the triggers at once. Shows the highest value while they differ.
    /// </summary>
    public int AllButtonsThreshold
    {
        get => Buttons.Where(button => !button.IsTrigger).Max(button => button.Threshold);
        set
        {
            // The slider writes back what it just read; that must not level individual values
            if (value == AllButtonsThreshold)
            {
                return;
            }

            foreach (ButtonThresholdViewModel button in Buttons.Where(button => !button.IsTrigger))
            {
                button.Threshold = value;
            }

            OnPropertyChanged();
        }
    }

    public override void NotifyAllPropertiesHaveChanged()
    {
        base.NotifyAllPropertiesHaveChanged();
        foreach (ButtonThresholdViewModel button in Buttons)
        {
            button.NotifyThresholdChanged();
        }
    }
}

public class ButtonThresholdViewModel(string name, Func<int> getThreshold, Action<int> setThreshold, bool isTrigger = false)
    : ObservableObject
{
    public string Name { get; } = name;

    public bool IsTrigger { get; } = isTrigger;

    public int Threshold
    {
        get => getThreshold();
        set
        {
            setThreshold(value);
            OnPropertyChanged();
        }
    }

    public void NotifyThresholdChanged() => OnPropertyChanged(nameof(Threshold));
}
