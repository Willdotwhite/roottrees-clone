using Common;
using Reflex.Core;
using Settings;
using UnityEngine;

public class RootInstaller : MonoBehaviour, IInstaller
{
    public void InstallBindings(ContainerBuilder containerBuilder)
    {
        // Settings
        ISettingsSchema schema = new SettingsSchema();
        containerBuilder.RegisterValue(schema, new[] { typeof(ISettingsSchema) });

        IPersistenceCodec persistenceCodec = new JsonPersistenceCodec();
        containerBuilder.RegisterValue(persistenceCodec, new[] { typeof(IPersistenceCodec) });

        SettingsService settingsService = new SettingsService(schema, persistenceCodec, "settings");
        containerBuilder.RegisterValue(settingsService, new[] { typeof(ISettingsCommand), typeof(ISettingsQuery) });

        SceneChangeService sceneChangeService = new SceneChangeService();
        containerBuilder.RegisterValue(sceneChangeService, new[] { typeof(SceneChangeService) });

        // Post-wiring up calls
        sceneChangeService.Setup();
    }
}
