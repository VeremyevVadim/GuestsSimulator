using Casino.Base;

namespace Casino.NPC
{
    public class NPCGuestBrainController : IController
    {
        private readonly GameTickModel _gameTickModel;

        private NPCGuestWanderingState _wanderingState;
        private NPCGuestPlayingState _playingState;
        private NPCGuestSatisfyNeedState _satisfyNeedState;
        private NPCGuestLeavingState _leavingState;
        private NPCGuestWaitingInLineState _waitingInLineState;

        private NPCGuestBaseState _currentState;

        public NPCGuestBrainController(GameTickModel gameTickModel)
        {
            _gameTickModel = gameTickModel;
        }

        public void Initialize(
            NPCGuestWanderingState wanderingState,
            NPCGuestPlayingState playingState,
            NPCGuestSatisfyNeedState needsState,
            NPCGuestWaitingInLineState waitingInLineState,
            NPCGuestLeavingState leavingState
            )
        {
            _wanderingState = wanderingState;
            _playingState = playingState;
            _satisfyNeedState = needsState;
            _waitingInLineState = waitingInLineState;
            _leavingState = leavingState;

            ChangeState(_wanderingState);
        }

        public void Activate()
        {
            _gameTickModel.OnBrainTick += Evaluate;
        }

        public void Deactivate()
        {
            _gameTickModel.OnBrainTick -= Evaluate;
        }

        public void Evaluate()
        {
            if (_currentState != null)
            {
                _currentState.Tick();
            }
        }

        public void ChangeState(NPCGuestStateType state)
        {
            NPCGuestBaseState newState = state switch
            {
                NPCGuestStateType.Default => _wanderingState,
                NPCGuestStateType.Wandering => _wanderingState,
                NPCGuestStateType.Playing => _playingState,
                NPCGuestStateType.SatisfyNeed => _satisfyNeedState,
                NPCGuestStateType.WaitingInLine => _waitingInLineState,
                NPCGuestStateType.Leaving => _leavingState,
                _ => throw new System.NotImplementedException()
            };

            ChangeState(newState);
        }

        private void ChangeState(NPCGuestBaseState newState)
        {
            if (_currentState == newState) return;

            if (_currentState != null) _currentState.Exit();

            _currentState = newState;

            _currentState.Enter();
        }
    }
}
