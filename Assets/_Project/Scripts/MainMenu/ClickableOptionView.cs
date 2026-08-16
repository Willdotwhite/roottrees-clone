using Common;
using DG.Tweening;
using Eflatun.SceneReference;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MainMenu
{
    /// Clickable menu option
    public class ClickableOptionView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
    {
        #region Members

        [SerializeField] private SceneReference targetScene;

        [Inject] private SceneChangeService _sceneChangeService;

        private const float HoverScale = 1.2f;

        #endregion Members

        #region Methods

        public void OnPointerEnter(PointerEventData eventData)
        {
            transform.DOScale(HoverScale, 0.25f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOScale(1f, 0.25f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _sceneChangeService.TransitionToScene(targetScene);
        }

        #endregion Methods
    }
}
