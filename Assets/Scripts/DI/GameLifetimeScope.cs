using Casino;
using Casino.Base;
using Casino.NPC;
using Casino.Settings;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField]
    private CasinoManager _casinoManager;

    [SerializeField]
    private PlacementStateControllerSettings _placementStateControllerSettings;

    [SerializeField]
    private CasinoSpawnConfig _casinoSpawnConfig;

    [SerializeField]
    private NPCView _npcGuestPrefab;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(_casinoManager);
        builder.RegisterInstance(_placementStateControllerSettings);
        builder.RegisterInstance(_casinoSpawnConfig);
        builder.RegisterInstance(_npcGuestPrefab);
        
        builder.Register<GameTickModel>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<InputManager>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        builder.Register<NPCFactory>(Lifetime.Singleton);
        builder.Register<CasinoEventModel>(Lifetime.Singleton);
        
        builder.Register<GameRootController>(Lifetime.Singleton);
        builder.Register<MainSceneController>(Lifetime.Singleton);
        builder.Register<NPCManagerController>(Lifetime.Singleton);
        builder.Register<NPCCasinoGuestsController>(Lifetime.Singleton);
        builder.Register<GameStateController>(Lifetime.Singleton);

        builder.RegisterEntryPoint<GameEntryPoint>(Lifetime.Singleton);

    }
}
