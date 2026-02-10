using Casino.Base;
using Casino.Settings;
using UnityEngine;

namespace Casino.NPC
{
    public class NPCGuestWaitingInLineState : NPCGuestBaseState
    {
        private readonly NPCView _view;
        private readonly NPCGuestSettings _guestSettings;

        private float _lastTickTime;
        private InteractableObject _queuedService;
        private float _patienceTimer;

        public NPCGuestWaitingInLineState(
            NPCGuestController guest,
            NPCGuestBrainController brain,
            NPCView view,
            NPCGuestSettings guestSettings
            ) : base(guest, brain)
        {
            _view = view;
            _guestSettings = guestSettings;
        }

        public override void Enter()
        {
            _queuedService = _guest.CurrentTargetInteractable;
            _patienceTimer = _guestSettings.MaxTimeInQueue;

            _view.PlayWaitingAnimation();
        }

        public override void Tick()
        {
            if (_queuedService == null)
            {
                _brain.ChangeState(NPCGuestStateType.Wandering);
                return;
            }

            var currentTickTime = Time.time;
            var timeSinceLastTick = currentTickTime - _lastTickTime;

            _lastTickTime = currentTickTime;
            _patienceTimer -= timeSinceLastTick;

            if (_patienceTimer <= 0)
            {
                _queuedService.LeaveQueue(_guest);
                _brain.ChangeState(NPCGuestStateType.Leaving);
                return;
            }
        }

        public override void Exit()
        {
            _queuedService = null;
        }
    }
}
