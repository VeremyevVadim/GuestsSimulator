using Casino.Settings;
using System;
using UnityEngine;
using VContainer.Unity;

namespace Casino
{
    public class GameTickModel : ITickable
    {
        public event Action<float> OnUpdate;
        public event Action OnBrainTick;
        public event Action OnSpawnTick;

        private const float BrainInterval = 0.5f;

        private float _spawnInterval = 0f;

        private float _brainTimer = 0f;
        private float _spawnTimer = 0f;

        public GameTickModel(CasinoSpawnConfig spawnConfig)
        {
            _spawnInterval = spawnConfig.SpawnIntervalSeconds;
        }

        public void Tick()
        {
            float deltaTime = Time.deltaTime;

            OnUpdate?.Invoke(deltaTime);

            _brainTimer += deltaTime;
            if (_brainTimer >= BrainInterval)
            {
                OnBrainTick?.Invoke();
                _brainTimer -= BrainInterval;
            }

            _spawnTimer += deltaTime;
            if (_spawnTimer >= _spawnInterval)
            {
                OnSpawnTick?.Invoke();
                _spawnTimer -= _spawnInterval;
            }
        }
    }
}
