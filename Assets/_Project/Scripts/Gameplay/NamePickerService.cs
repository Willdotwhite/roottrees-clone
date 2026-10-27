namespace Gameplay
{
    public class NamePickerService : IService
    {
        private readonly CharacterState _state;
        private readonly NamePickerView _view;

        public NamePickerService(CharacterState state, NamePickerView view)
        {
            _state = state;
            _view = view;
        }

        public void Start()
        {
            _view.Render(_state.AvailableCharacters);
        }
    }
}
