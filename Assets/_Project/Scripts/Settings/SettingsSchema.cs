using UnityEngine;

namespace Settings
{
    public class SettingsSchema : ISettingsSchema
    {
        public int TargetVersion => 1;

        public void Validate(SettingsState state)
        {
            // etc etc etc
            state.MasterVolume01 = Mathf.Clamp01(state.MasterVolume01);
            state.MusicVolume01 = Mathf.Clamp01(state.MusicVolume01);
            state.SFXVolume01 = Mathf.Clamp01(state.SFXVolume01);
            state.DialogueVolume01 = Mathf.Clamp01(state.DialogueVolume01);
        }

        public bool TryMigrate(SettingsState state, out SettingsState migrated)
        {
            // Start with current and make direct changes
            migrated = state;
            if (state.Version >= TargetVersion) return false;

            // Version [0 -> 1] (example)
            // ...

            // Final: Update version to latest
            migrated.Version = TargetVersion;
            return true;
        }
    }
}
