using UnityEngine;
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

        // TODO(YAGNI?): Pass in a more generic type (eg MonoBehaviour)
        public void TrySetActiveAt(MonoBehaviour target)
        {
            // Should render?

            // Set active (stub)

            // Set location
            _view.MoveTo(target);
        }
    }
}
