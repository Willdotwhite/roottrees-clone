using DG.Tweening;
using Eflatun.SceneReference;
using R3;
using Reflex.Attributes;
using UnityEngine;

namespace Common
{
    /// View: read from Service
    public class SceneChangeAnimationView : MonoBehaviour
    {
        #region Members

        [Inject] private SceneChangeService _service;

        [SerializeField] private RectTransform rt;

        private const float OnScreenXPos = 0f, OffScreenXPos = -1920f, AnimDuration = 0.75f;

        #endregion Members

        #region Methods

        private void Awake()
        {
            rt.DOAnchorPos3DX(OffScreenXPos, 0f);
        }

        private void Start()
        {
            _service.SceneToLoad.Subscribe(OnSceneToLoadChange);
            AnimateOutOfView();
        }

        private void OnSceneToLoadChange(SceneReference scene)
        {
            if (scene != null)
                AnimateIntoView();
            else
                AnimateOutOfView();
        }

        private void AnimateIntoView()
        {
            rt
                .DOAnchorPos3DX(OnScreenXPos, AnimDuration)
                .OnComplete(() => _service.TransitionToScene(null)); // Clear ref
        }

        private void AnimateOutOfView()
        {
            rt.DOAnchorPos3DX(OffScreenXPos, AnimDuration);
        }

        #endregion Methods
    }
}
