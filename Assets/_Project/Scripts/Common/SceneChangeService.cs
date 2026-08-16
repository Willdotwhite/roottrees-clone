using Eflatun.SceneReference;
using R3;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common
{
    public class SceneChangeService
    {
        public readonly ReactiveProperty<SceneReference> SceneToLoad = new ReactiveProperty<SceneReference>(null);

        public void Setup()
        {
            GameObject canvasGO = Resources.Load<GameObject>("Common/Scene Transition Canvas");
            Object.Instantiate(canvasGO);
        }

        public void TransitionToScene(SceneReference targetScene)
        {
            SceneToLoad.Value = targetScene;
        }
    }
}
