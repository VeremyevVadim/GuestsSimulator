using Casino.Interior;
using UnityEngine;

namespace Casino.NPC
{
    public class NPCGuestPlayingState : NPCGuestBaseState
    {
        private readonly NPCGuestNeedsController _needs;
        private readonly NPCGuestWalletController _wallet;
        private readonly NPCView _view;

        private float _playTimer;
        private SlotMachine _currentMachine;
        private float _lastTickTime;

        public NPCGuestPlayingState(
            NPCGuestController guest,
            NPCGuestBrainController brain,
            NPCGuestNeedsController needs,
            NPCGuestWalletController wallet,
            NPCView view) : base(guest, brain)
        {
            _needs = needs;
            _wallet = wallet;
            _view = view;
        }

        public override void Enter()
        {
            var target = _guest.CurrentTargetInteractable;
            if (target is SlotMachine)
            {
                _currentMachine = _guest.CurrentTargetInteractable as SlotMachine;
            }

            _view.PlaySeatAnimation();
        }

        public override void Tick()
        {
            var currentTickTime = Time.time;
            var timeSinceLastTick = currentTickTime - _lastTickTime;
            
            _lastTickTime = currentTickTime;
            _playTimer -= timeSinceLastTick;

            if (_playTimer <= 0)
            {
                if (_wallet.CurrentCash < _currentMachine.MinBet)
                {
                    _brain.ChangeState(NPCGuestStateType.Leaving);
                    return;
                }

                var mostUrgentNeed = _needs.GetMostUrgentNeed();
                if (mostUrgentNeed != null)
                {
                    _brain.ChangeState(mostUrgentNeed.ActionOnThreshold);
                }
                else
                {
                    PlayRound();
                    _playTimer = _currentMachine.SpinDuration;
                }
            }
        }

        public override void Exit()
        {
            if (_currentMachine != null)
            {
                _currentMachine.FinishService();
            }
            _currentMachine = null;

            _view.PlayIdleAnimation();
            _guest.SetLastInteractable(_currentMachine);
        }

        private void PlayRound()
        {
            if (_wallet.TrySpend(_currentMachine.MinBet))
            {
                bool guestWon = Random.value < _currentMachine.WinChance;  

                if (guestWon)
                {
                    _wallet.AddMoney(_currentMachine.Payout);
                    _view.PlayWinAnimation();
                    _needs.ReduceBoredom(20);
                }
                else
                {
                    _view.PlayLoseAnimation();
                    _needs.IncreaseBoredom(5);
                }
            }
        }
    }
}
