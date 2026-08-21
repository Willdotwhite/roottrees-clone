namespace Settings
{
    public interface ISettingsSchema
    {
        int TargetVersion { get; }
        bool TryMigrate(SettingsState state, out SettingsState migrated);
        void Validate(SettingsState state);
    }
}
