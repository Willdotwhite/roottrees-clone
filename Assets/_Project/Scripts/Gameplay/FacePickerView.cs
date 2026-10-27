using System;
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
        [SerializeField] private RectTransform rt;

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

            RectTransform imageRt = go.AddComponent<RectTransform>();
            imageRt.sizeDelta = new Vector2(80f, 80f);

            MPImageBasic img = go.AddComponent<MPImageBasic>();
            img.sprite = character.face;
        }

        public void MoveTo(MonoBehaviour target)
        {
            // TODO: Tween!
            rt.position = target.transform.position + new Vector3(250f, 0f, 0f);
        }
    }
}
