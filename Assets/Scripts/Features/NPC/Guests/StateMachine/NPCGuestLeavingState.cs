using UnityEngine;

namespace Casino.NPC
{
    public class NPCGuestLeavingState : NPCGuestBaseState
    {
        private const float DistanceToLeave = 1f;

        private readonly NPCMovementController _movement;
        private readonly CasinoManager _casinoManager;
        private readonly NPCView _view;

        private Vector3 _exitPosition;

        public NPCGuestLeavingState(
            NPCGuestController guest,
            NPCGuestBrainController brain,
            NPCMovementController movement,
            CasinoManager casinoManager,
            NPCView view) : base(guest, brain)
        {
            _movement = movement;
            _casinoManager = casinoManager;
            _view = view;
        }

        public override void Enter()
        {
            _exitPosition = _casinoManager.GetMainExitPosition();
            _movement.MoveTo(_exitPosition);
        }

        public override void Tick()
        {
            if (Vector3.Distance(_view.Transform.position, _exitPosition) < DistanceToLeave)
            {
                _guest.InvokeReachExitPoint();
            }
        }
    }
}
