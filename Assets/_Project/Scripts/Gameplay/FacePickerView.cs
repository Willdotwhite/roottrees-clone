using System.Collections.Generic;
using Extensions;
using Gameplay.Characters;
using MPUIKIT;
using UnityEngine;

namespace Gameplay
{
    public class FacePickerView : MonoBehaviour
    {
        [SerializeField] private Transform imageHolder;

        public void Render(IEnumerable<CharacterData> characters)
        {
            imageHolder.DeleteAllChildren(immediateHierarchyClear: true);
            foreach (CharacterData character in characters)
            {
                BuildCharacterImage(character);
            }
        }

        private void BuildCharacterImage(CharacterData character)
        {
            GameObject go = new GameObject($"Btn_{character.name}");
            go.transform.SetParent(imageHolder, false);

            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(80f, 80f);

            MPImageBasic img = go.AddComponent<MPImageBasic>();
            img.sprite = character.face;
        }
    }
}
