using System.Collections.Generic;
using System.Linq;
using Gameplay.Characters;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Gameplay
{
    public class CharacterDataRegistry
    {
        public IReadOnlyList<CharacterData> Characters { get; private set; }

        public CharacterDataRegistry(AssetLabelReference labelReference)
        {
            AsyncOperationHandle<IList<CharacterData>> handle = Addressables.LoadAssetsAsync<CharacterData>(labelReference, null);
            Characters = handle.WaitForCompletion().ToList();
        }
    }
}
