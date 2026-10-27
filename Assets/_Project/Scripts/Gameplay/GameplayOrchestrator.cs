using Reflex.Attributes;
using Reflex.Core;
using UnityEngine;

namespace Gameplay
{
    public class GameplayOrchestrator : MonoBehaviour
    {
        private Container _rootContainer;

        [Inject]
        private void Construct(Container rootContainer)
        {
            _rootContainer = rootContainer;
        }

        private void Start()
        {
            // TODO: Better way to manage this
            foreach (IService service in _rootContainer.All<IService>())
            {
                service.Start();
            }
        }
    }
}
