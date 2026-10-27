using System;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UI;
namespace Gameplay
{
    [RequireComponent(typeof(Button))]
    public class FaceSelectionView : MonoBehaviour
    {
        [SerializeField] private Button button;

        [Inject]
        private FacePickerService _facePickerService;

        private void Awake()
        {
            button.onClick.AddListener(OnButtonClick);
        }

        private void OnButtonClick()
        {
            _facePickerService.TrySetActiveAt(this);
        }
    }
}
