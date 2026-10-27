namespace Gameplay
{
    public class FacePickerService : IService
    {
        private readonly CharacterState _state;
        private readonly FacePickerView _view;

        public FacePickerService(CharacterState state, FacePickerView view)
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
