using Casino.Base;
using Casino.Settings;
using UnityEngine;
using UnityEngine.AI;

namespace Casino.NPC
{
    public class NPCView : View
    {
        [SerializeField]
        private Animator _animator;

        [SerializeField]
        private NavMeshAgent _navMeshAgent;

        [SerializeField]
        private float _walkingSpeed = 1f;

        [SerializeField]
        private BoxCollider _seatingBarrier;

        public NavMeshAgent NavMeshAgent => _navMeshAgent;
        public Transform Transform => _transform;

        private readonly int _speedHash = Animator.StringToHash("Speed");
        private readonly int _winSitting = Animator.StringToHash("WinSitting");
        private readonly int _loseSitting = Animator.StringToHash("LoseSitting");
        private readonly int _isSittingHash = Animator.StringToHash("IsSitting");
        private readonly int _walkSpeedMultiplierHash = Animator.StringToHash("WalkSpeedMultiplier");

        private Transform _transform;

        public void Awake()
        {
            _transform = transform;
        }

        public void Initialize(NPCGuestSettings settings)
        {
            _animator.SetFloat(_walkSpeedMultiplierHash, settings.MoveSpeed);
            _navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        }

        public void PlaySeatAnimation()
        {
            _animator.SetBool(_isSittingHash, true);
        }

        public void PlayIdleAnimation()
        {
            _animator.SetBool(_isSittingHash, false);
            _seatingBarrier.enabled = false;
        }

        public void PlaySpinAnimation()
        {
            
        }   

        public void PlayWinAnimation()
        {
            _animator.SetTrigger(_winSitting);
        }

        public void PlayLoseAnimation()
        {
            _animator.SetTrigger(_loseSitting);
        }

        public void PlayWaitingAnimation()
        {

        }

        public void UpdateMovementAnimation(float currentSpeed)
        {
            _animator.SetFloat(_speedHash, currentSpeed, 0.1f, Time.deltaTime);
        }
    }
}
