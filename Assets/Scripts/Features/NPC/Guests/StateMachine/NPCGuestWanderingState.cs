using Casino.Interior;

namespace Casino.NPC
{
    public class NPCGuestWanderingState : NPCGuestBaseState
    {
        private readonly NPCGuestNeedsController _needs;
        private readonly NPCGuestWalletController _wallet;
        private readonly NPCMovementController _movement;
        private readonly CasinoManager _casinoManager;
        private readonly NPCView _view;

        public NPCGuestWanderingState(
            NPCGuestController guest,
            NPCGuestBrainController brain,
            NPCGuestNeedsController needs,
            NPCGuestWalletController wallet,
            NPCMovementController movement,
            CasinoManager casinoManager,
            NPCView view) : base(guest, brain)
        {
            _needs = needs;
            _wallet = wallet;
            _movement = movement;
            _casinoManager = casinoManager;
            _view = view;
        }


        public override void Enter()
        {
            FindNewTarget();
        }

        public override void Tick()
        {
            var urgentNeed = _needs.GetMostUrgentNeed();

            if (urgentNeed != null)
            {
                _brain.ChangeState(urgentNeed.ActionOnThreshold);
                return;
            }

            if (_wallet.IsEmpty)
            {
                _brain.ChangeState(NPCGuestStateType.Leaving);
                return;
            }

            var target = _guest.CurrentTargetInteractable;

            if (target is SlotMachine slot && _movement.IsAtDestination)
            {
                if (target.CurrentOccupant != null && _casinoManager.IsAnyFreeSlot())
                {
                    FindNewTarget();
                    return;
                }
                else
                {
                    if (target.TryJoinQueue(_guest))
                    {
                        if (target.GetQueuePosition(_guest) > 0)
                        {
                            _brain.ChangeState(NPCGuestStateType.WaitingInLine);
                        }
                        else
                        {
                            _brain.ChangeState(NPCGuestStateType.Playing);
                        }
                    }
                    else
                    {
                        if (!_casinoManager.IsAnyAvailableSlot())
                        {
                            _brain.ChangeState(NPCGuestStateType.Leaving);
                        }

                        FindNewTarget();
                    }
                }
            }
        }

        private void FindNewTarget()
        {
            var slotMachine = _casinoManager.GetNearestSlot(_view.Transform.position);

            if (slotMachine != null)
            {
                _guest.SetCurrentInteractable(slotMachine);
                _movement.MoveTo(slotMachine.EntryPoint.position);
            }
            else
            {
                _brain.ChangeState(NPCGuestStateType.Leaving);
            }
        }
    }
}
