using DevToys.Api;

namespace CommitGenerator.Tests.Fakes;

/// <summary>
/// In-memory <see cref="ISettingsProvider"/> used to test code that persists DevToys settings.
/// </summary>
internal sealed class InMemorySettingsProvider : ISettingsProvider
{
    private readonly Dictionary<string, object?> _values = [];

    /// <inheritdoc/>
    public event EventHandler<SettingChangedEventArgs>? SettingChanged;

    /// <inheritdoc/>
    public T GetSetting<T>(SettingDefinition<T> settingDefinition)
        => _values.TryGetValue(settingDefinition.Name, out object? value) ? (T)value! : settingDefinition.DefaultValue;

    /// <inheritdoc/>
    public void SetSetting<T>(SettingDefinition<T> settingDefinition, T value)
    {
        _values[settingDefinition.Name] = value;
        SettingChanged?.Invoke(this, new SettingChangedEventArgs(settingDefinition.Name, value));
    }

    /// <inheritdoc/>
    public void ResetSetting<T>(SettingDefinition<T> settingDefinition)
        => SetSetting(settingDefinition, settingDefinition.DefaultValue);

    /// <summary>
    /// Writes a raw value, e.g. to simulate a corrupted setting.
    /// </summary>
    /// <param name="name">Setting key.</param>
    /// <param name="value">Raw value.</param>
    public void SetRaw(string name, object? value) => _values[name] = value;
}
