using Casino.Base;

namespace Casino.NPC
{
    public class NPCGuestSatisfyNeedState : NPCGuestBaseState
    {
        private readonly NPCGuestNeedsController _needs;
        private readonly CasinoManager _casinoManager;
        private readonly NPCView _view;

        private InteractableObject _targetService;

        public NPCGuestSatisfyNeedState(
            NPCGuestController guest,
            NPCGuestBrainController brain,
            NPCGuestNeedsController needs,
            CasinoManager casinoManager,
            NPCView view) : base(guest, brain)
        {
            _needs = needs;
            _casinoManager = casinoManager;
            _view = view;
        }

        public override void Enter()
        {
            var urgentNeed = _needs.GetMostUrgentNeed();

            if (urgentNeed.Type == NPCGuestNeedType.None)
            {
                return;
            }   
            
            _targetService = _casinoManager.GetNearestService(_view.Transform.position, urgentNeed.Type);

            if (_targetService == null)
            {
                _view.PlayLoseAnimation();
                _brain.ChangeState(NPCGuestStateType.Leaving);
                return;
            }

            _guest.SetCurrentInteractable(_targetService);

            if (_targetService.TryJoinQueue(_guest))
            {
                if (_targetService.GetQueuePosition(_guest) > 0)
                {
                    _brain.ChangeState(NPCGuestStateType.WaitingInLine);
                }
            }
            else
            {
                _brain.ChangeState(NPCGuestStateType.Leaving);
            }
        }

        public override void Tick()
        {
            if (_targetService == null || (_targetService.CurrentOccupant != _guest && _targetService.GetQueuePosition(_guest) <= 0))
            {
                _brain.ChangeState(NPCGuestStateType.Wandering);
            }
        }

        public override void Exit()
        {
            _targetService = null;
        }
    }
}
