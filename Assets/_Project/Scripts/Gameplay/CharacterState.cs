using System.Collections.Generic;
using Gameplay.Characters;

namespace Gameplay
{
    public class CharacterState
    {
        // Immutable source data
        public IReadOnlyList<CharacterData> AvailableCharacters { get; }

        // Volatile runtime state
        public CharacterData SelectedCharacter { get; set; }

        public CharacterState(CharacterDataRegistry registry)
        {
            // Guaranteed to be fully populated here
            AvailableCharacters = registry.Characters;
        }
    }
}
