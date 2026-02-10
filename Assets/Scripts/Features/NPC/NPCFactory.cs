using Casino.Base;
using Casino.Settings;
using UnityEngine;
using VContainer;

namespace Casino.NPC
{
    public class NPCFactory
    {
        private readonly IObjectResolver _container;

        public NPCFactory(IObjectResolver container)
        {
            _container = container;
        }

        public NPCGuestController Create(NPCView guestPrefab, NPCGuestSettings settings, Transform spawnPoint, int npcId)
        {
            var tickModel = _container.Resolve<GameTickModel>();
            var eventModel = _container.Resolve<CasinoEventModel>();
            var input = _container.Resolve<InputManager>();
            var casinoManager = _container.Resolve<CasinoManager>();

            var view = Object.Instantiate(guestPrefab, spawnPoint.position, spawnPoint.rotation);
            view.name = $"Guest_{npcId}_NPC";

            var wallet = new NPCGuestWalletController(settings.InitialBudget);
            var needs = new NPCGuestNeedsController(settings, tickModel);
            var movement = new NPCMovementController(settings, view, tickModel);
            var brain = new NPCGuestBrainController(tickModel);

            var guest = new NPCGuestController(wallet, needs, brain, movement, view, settings);

            var wanderingState = new NPCGuestWanderingState(guest, brain, needs, wallet, movement, casinoManager, view);
            var playingState = new NPCGuestPlayingState(guest, brain, needs, wallet, view);
            var satisfyNeedState = new NPCGuestSatisfyNeedState(guest, brain, needs, casinoManager, view);
            var leavingState = new NPCGuestLeavingState(guest, brain, movement, casinoManager, view);
            var waitingInLineState = new NPCGuestWaitingInLineState(guest, brain, view, settings);

            brain.Initialize(wanderingState, playingState, satisfyNeedState, waitingInLineState, leavingState);

            return guest;
        }
    }
}
