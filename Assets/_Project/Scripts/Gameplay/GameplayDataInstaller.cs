using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Resolution = Reflex.Enums.Resolution;

namespace Gameplay
{
    public class GameplayRootInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private AssetLabelReference personFacesLabelRef;
        [SerializeField] private FacePickerView facePickerView;

        // State and Service instances are deliberately NOT bound here.
        // They are configured in the Orchestrator object(s)
        public void InstallBindings(ContainerBuilder builder)
        {
            /* Data Registries - far left of the architecture */
            builder.RegisterValue(new CharacterDataRegistry(personFacesLabelRef));

            /* Views - far right of the architecture */
            builder.RegisterValue(facePickerView);

            /* States and Services */
            builder.RegisterType(typeof(CharacterState), new[] { typeof(CharacterState) }, Lifetime.Scoped, Resolution.Lazy);
            builder.RegisterType(typeof(FacePickerService), new[] { typeof(FacePickerService) }, Lifetime.Scoped, Resolution.Lazy);
        }
    }
}
