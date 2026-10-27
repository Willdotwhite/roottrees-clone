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

        // FIXME: I do not like this pattern
        [SerializeField] private FacePickerView facePickerView;
        [SerializeField] private NamePickerView namePickerView;

        public void InstallBindings(ContainerBuilder builder)
        {
            /* Data Registries - far left of the architecture */
            builder.RegisterValue(new CharacterDataRegistry(personFacesLabelRef));

            /* Views - far right of the architecture */
            builder.RegisterValue(facePickerView);
            builder.RegisterValue(namePickerView);

            /* States */
            builder.RegisterType(typeof(CharacterState), new[] { typeof(CharacterState) }, Lifetime.Scoped, Resolution.Lazy);

            /* Services - make sure every service has IService included! */
            builder.RegisterType(typeof(FacePickerService), new[] { typeof(FacePickerService), typeof(IService) }, Lifetime.Scoped, Resolution.Lazy);
            builder.RegisterType(typeof(NamePickerService), new[] { typeof(NamePickerService), typeof(IService) }, Lifetime.Scoped, Resolution.Lazy);
        }
    }
}
