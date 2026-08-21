using System;

namespace Settings
{
    public class SettingsService : ISettingsQuery, ISettingsCommand
    {
        #region Members

        private readonly ISettingsSchema _schema;
        private readonly IPersistenceCodec _codec; // TODO: Name?
        private readonly string _storeId;

        private SettingsState _stagedState;

        #endregion Members

        #region Properties

        public SettingsState Current { get; private set; }

        // TODO: ReactiveProperty!
        public event Action<SettingsState> OnSettingsChanged;

        #endregion Properties

        #region Methods

        public SettingsService(
            ISettingsSchema schema,
            IPersistenceCodec codec,
            string storeId
        )
        {
            _schema = schema;
            _codec = codec;
            _storeId = storeId;

            Init();
        }

        private void Init()
        {
            Current = _codec.Read(_storeId) ?? new SettingsState();
            if (_schema.TryMigrate(Current, out SettingsState migratedState))
            {
                Current = migratedState;
                _codec.Write(Current, _storeId);
            }

            _schema.Validate(Current);
            _stagedState = Current.Clone();
        }

        public void Stage(Action<SettingsState> mutator)
        {
            mutator.Invoke(_stagedState);

            // Immediate validation is what allowed Views to immediately block invalid options
            // (Hopefully)
            _schema.Validate(_stagedState);
        }

        public void Commit()
        {
            _schema.Validate(_stagedState);
            _codec.Write(_stagedState, _storeId);

            Current = _stagedState.Clone();
            OnSettingsChanged?.Invoke(Current);
        }

        public void Revert()
        {
            _stagedState = Current.Clone();
            // TODO: Notify?
        }

        #endregion Methods
    }
}
