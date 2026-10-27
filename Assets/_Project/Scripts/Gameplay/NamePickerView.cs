using System.Collections.Generic;
using Extensions;
using Gameplay.Characters;
using TMPro;
using UnityEngine;

namespace Gameplay
{
    public class NamePickerView : MonoBehaviour
    {
        [SerializeField] private Transform nameHolder;

        public void Render(IEnumerable<CharacterData> characters)
        {
            nameHolder.DeleteAllChildren(immediateHierarchyClear: true);
            foreach (CharacterData character in characters)
            {
                BuildCharacterName(character);
            }
        }

        private void BuildCharacterName(CharacterData character)
        {
            GameObject go = new GameObject($"Btn_{character.name}");
            go.transform.SetParent(nameHolder, false);

            TextMeshProUGUI nameText = go.AddComponent<TextMeshProUGUI>();
            nameText.text = character.name;
            nameText.fontSize = 24;
            nameText.color = Color.black;
        }
    }
}
