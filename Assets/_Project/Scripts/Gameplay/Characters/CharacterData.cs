using UnityEngine;
namespace Gameplay.Characters
{
    [CreateAssetMenu(fileName = "CharacterData", menuName = "Characters/CharacterData")]
    public class CharacterData : ScriptableObject
    {
        public string name;
        public Sprite face;
    }
}
