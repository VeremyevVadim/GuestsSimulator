using Casino.Base;
using Casino.Settings;
using System;

namespace Casino.NPC
{
    public class NPCGuestController : IController
    {
        public InteractableObject CurrentTargetInteractable { get; private set; }
        public InteractableObject LastInteractable { get; private set; }

        public event Action<NPCGuestController> ReachExitPoint;

        public NPCGuestWalletController Wallet => _wallet;
        public NPCGuestNeedsController Needs => _needs;
        public NPCMovementController Movement => _movement;

        private readonly NPCGuestWalletController _wallet;
        private readonly NPCGuestNeedsController _needs;
        private readonly NPCMovementController _movement;
        private readonly NPCGuestBrainController _brain;
        private readonly NPCView _view;

        public NPCGuestController(
            NPCGuestWalletController npcGuestWalletController,
            NPCGuestNeedsController npcGuestNeedsController,
            NPCGuestBrainController npcGuestBrainController,
            NPCMovementController npcMovementController,
            NPCView view,
            NPCGuestSettings settings)
        {
            _wallet = npcGuestWalletController;
            _needs = npcGuestNeedsController;
            _movement = npcMovementController;
            _brain = npcGuestBrainController;

            _view = view;
            _view.Initialize(settings);
        }

        public void Activate()
        {
            _wallet.Activate();
            _needs.Activate();
            _movement.Activate();
            _brain.Activate();
        }

        public void Deactivate()
        { 
            _wallet.Deactivate();
            _needs.Deactivate();
            _movement.Deactivate();
            _brain.Deactivate();

            if (_view != null)
            {
                UnityEngine.Object.Destroy(_view.gameObject);
            }
        }

        public void OnServiceStarted()
        {
            _view.NavMeshAgent.enabled = false;
        }

        public void OnServiceCompleted()
        {
            _view.NavMeshAgent.enabled = true;
        }

        public void SetBrainState(NPCGuestStateType state)
        {
            _brain.ChangeState(state);
        }

        public void SetLastInteractable(InteractableObject interactableObject)
        {
            LastInteractable = interactableObject;
        }

        public void SetCurrentInteractable(InteractableObject interactableObject)
        {
            CurrentTargetInteractable = interactableObject;
        }

        public void InvokeReachExitPoint()
        {
            ReachExitPoint?.Invoke(this);
        }
    }
}
