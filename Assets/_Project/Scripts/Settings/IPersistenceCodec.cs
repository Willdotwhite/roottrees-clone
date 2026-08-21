namespace Settings
{
    public interface IPersistenceCodec
    {
        SettingsState Read(string storeId);
        void Write(SettingsState state, string id);
    }
}
