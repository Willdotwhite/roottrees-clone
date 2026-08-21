using System;

namespace Settings
{
    public interface ISettingsQuery
    {
        SettingsState Current { get; }

        // TODO: ReactiveProperty?
        event Action<SettingsState> OnSettingsChanged;
    }
}
