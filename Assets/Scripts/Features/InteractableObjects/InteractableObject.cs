using Casino.NPC;
using Casino.Settings;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Casino.Base
{
    public abstract class InteractableObject : MonoBehaviour
    {
        [SerializeField]
        private Transform _interactionPoint;

        [SerializeField]
        private Transform _entryPoint;

        [SerializeField]
        private List<Transform> _queueWaitingPoints;

        [SerializeField]
        protected InteractableObjectSettings _settings;

        public abstract NPCGuestNeedType TypeToSatisfy { get; }

        public NPCGuestController CurrentOccupant { get; private set; }
        public bool IsFree => CurrentOccupant == null;
        public bool IsFull => _queue.Count >= _settings.MaxQueueSize && !IsFree;

        public Transform InteractionPoint => _interactionPoint;
        public Transform EntryPoint => _entryPoint;

        private readonly List<NPCGuestController> _queue = new List<NPCGuestController>();

        private float _timer; 
        private bool _isServiceRunning = false;

        private void Update()
        {
            if (CurrentOccupant == null) return;

            if (!_isServiceRunning)
            {
                if (CurrentOccupant.Movement.IsAtDestination)
                {
                    StartServiceInternal(CurrentOccupant);
                }
                return;
            }

            _timer += Time.deltaTime;

            if (_timer >= _settings.ServiceDurationSeconds)
            {
                FinishService();
            }
        }

        public bool TryJoinQueue(NPCGuestController guest)
        {
            if (IsFree)
            {
                UseService(guest);
                return true;
            }

            if (_queue.Count < _settings.MaxQueueSize)
            {
                var newGuestPositionInQueue = _queue.Count;

                _queue.Add(guest);
                if (_queueWaitingPoints.Count < _settings.MaxQueueSize)
                {
                    Debug.LogError("_queueWaitingPoints.Count < _settings.MaxQueueSize. It should be equal");
                }

                guest.Movement.MoveTo(_queueWaitingPoints[newGuestPositionInQueue].position);
                return true;
            }

            return false;
        }

        public int GetQueuePosition(NPCGuestController guest)
        {
            return _queue.IndexOf(guest) + 1;
        }

        public void LeaveQueue(NPCGuestController guest)
        {
            _queue.Remove(guest);
        }

        public void FinishService()
        {
            if (CurrentOccupant == null) return;

            OnServiceCompleted(CurrentOccupant);
            _isServiceRunning = false;
            CurrentOccupant = null;
            TryMoveNextInQueue();
        }

        private void StartServiceInternal(NPCGuestController guest)
        {
            if (_settings.Cost > 0 && !guest.Wallet.TrySpend(_settings.Cost))
            {
                guest.SetBrainState(NPCGuestStateType.Leaving);
                CurrentOccupant = null;
                TryMoveNextInQueue();
                return;
            }

            _timer = 0f;
            _isServiceRunning = true;
            OnServiceStarted(guest);
        }

        private void UseService(NPCGuestController guest)
        {
            if (!IsFree) return;

            CurrentOccupant = guest;

            if (CurrentOccupant.Movement.IsAtDestination)
            {
                StartServiceInternal(CurrentOccupant);
            }
        }

        private void TryMoveNextInQueue()
        {
            if (_queue.Any() && IsFree)
            {
                NPCGuestController nextGuest = _queue.First();
                _queue.RemoveAt(0);
                nextGuest.SetBrainState(NPCGuestStateType.Wandering);

                MoveGuestsInQueue();
            }
        }

        private void MoveGuestsInQueue()
        {
            var queueIndex = 0;

            foreach (NPCGuestController guest in _queue)
            {
                guest.Movement.MoveTo(_queueWaitingPoints[queueIndex++].position);
            }
        }

        protected virtual void OnServiceStarted(NPCGuestController guest)
        {
            guest.OnServiceStarted();
        }

        protected virtual void OnServiceCompleted(NPCGuestController guest)
        {
            guest.OnServiceCompleted();
        }
    }
}