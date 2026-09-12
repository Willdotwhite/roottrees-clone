using Reflex.Attributes;
using Reflex.Core;
using UnityEngine;

namespace Gameplay
{
    public class GameplayOrchestrator : MonoBehaviour
    {
        [SerializeField] private FacePickerView pickerView;

        private Container _rootContainer;

        [Inject]
        private void Construct(Container rootContainer)
        {
            _rootContainer = rootContainer;
        }

        private void Start()
        {
            // TODO: Better way to manage this
            FacePickerService service = _rootContainer.Resolve<FacePickerService>();
            service.Start();
        }
    }
}
