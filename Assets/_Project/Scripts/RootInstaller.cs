using Common;
using Reflex.Core;
using UnityEngine;

public class RootInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        SceneChangeService sceneChangeService = new SceneChangeService();
        containerBuilder.RegisterValue(sceneChangeService, new[] { typeof(SceneChangeService) });

        sceneChangeService.Setup();
    }
}
