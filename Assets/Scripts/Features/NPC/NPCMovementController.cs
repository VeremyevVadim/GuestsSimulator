using Casino.Base;
using Casino.Settings;
using UnityEngine;
using UnityEngine.AI;

namespace Casino.NPC
{
    public class NPCMovementController : IController
    {
        private readonly NavMeshAgent _agent;
        private readonly NPCView _view;
        private readonly GameTickModel _tickModel;

        public bool IsAtDestination
        {
            get
            {
                if (_agent.pathPending) return false;

                if (_agent.remainingDistance <= _agent.stoppingDistance)
                {
                    if (!_agent.hasPath || _agent.velocity.sqrMagnitude == 0f)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public NPCMovementController(NPCGuestSettings data, NPCView view, GameTickModel tickModel)
        {
            _view = view;
            _agent = _view.NavMeshAgent;  
            _tickModel = tickModel;

            _agent.speed = data.MoveSpeed;
            _agent.angularSpeed = data.AngularSpeed;

            _agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            _agent.stoppingDistance = 0.5f;
        }

        public void Activate()
        {
            _tickModel.OnUpdate += Tick;
        }

        public void Deactivate()
        {
            _tickModel.OnUpdate -= Tick;
        }

        public void Tick(float deltaTime)
        {
            var normalizedSpeed = _agent.velocity.magnitude / _agent.speed;
            _view.UpdateMovementAnimation(normalizedSpeed);
        }

        public void MoveTo(Vector3 position)
        {
            if (!_agent.isOnNavMesh)
            {
                return;
            }

            _agent.isStopped = false;
            _agent.updateRotation = true;
            _agent.SetDestination(position);
        }

        public void SetSpeed(float newSpeed)
        {
            _agent.speed = newSpeed;
        }

        public void RotateTowards(Vector3 targetPosition)
        {
            var direction = (targetPosition - _view.Transform.position).normalized;

            direction.y = 0;

            if (direction != Vector3.zero)
            {
                var lookRotation = Quaternion.LookRotation(direction);
                _view.Transform.rotation = Quaternion.Slerp(_view.Transform.rotation, lookRotation, 1);
            }
        }

        public void Warp(Vector3 position)
        {
            _agent.Warp(position);
        }
    }
}
