using Casino.Base;
using Casino.Settings;
using System.Collections.Generic;
using UnityEngine;

namespace Casino.NPC
{
    public class NPCCasinoGuestsController : IController
    {
        private readonly CasinoSpawnConfig _spawnConfig;
        private readonly NPCView _guestPrefab;
        private readonly GameTickModel _gameTickModel;
        private readonly NPCFactory _npcFactory;

        private int _spawnedCount = 0;
        private List<NPCGuestController> _activeGuests = new List<NPCGuestController>();

        public NPCCasinoGuestsController(
            CasinoSpawnConfig spawnConfig,
            NPCView guestPrefab,
            GameTickModel gameTickModel,
            NPCFactory npcFactory)
        {
            _spawnConfig = spawnConfig;
            _guestPrefab = guestPrefab;
            _gameTickModel = gameTickModel;
            _npcFactory = npcFactory;
        }

        public void Activate()
        {
            Debug.Log($"NPCCasinoGuestsController Activate");
            _gameTickModel.OnSpawnTick += TrySpawnGuest;
        }

        public void Deactivate()
        {
            _gameTickModel.OnSpawnTick -= TrySpawnGuest;

            foreach (var controller in _activeGuests)
            {
                controller.Deactivate();
            }
            _activeGuests.Clear();
            _activeGuests = null;
        }

        private void TrySpawnGuest()
        {
            if (_spawnedCount < _spawnConfig.TotalNPCCount)
            {
                SpawnGuest();
            }
        }

        private void SpawnGuest()
        {
            if (_spawnConfig.SpawnPoints == null || _spawnConfig.SpawnPoints.Count == 0)
            {
                Debug.LogError("Нет доступных точек спавна.");
                return;
            }

            var randomNPCSettings = GetRandomNPCType();
            var spawnPoint = GetRandomSpawnPoint();

            var guestController = _npcFactory.Create(_guestPrefab, randomNPCSettings, spawnPoint, ++_spawnedCount);
            guestController.Activate();
            guestController.ReachExitPoint += OnGuestReachExitPoint;
            _activeGuests.Add(guestController);
        }

        private Transform GetRandomSpawnPoint()
        {
            if (_spawnConfig.SpawnPoints.Count == 0)
            {
                Debug.LogError("_spawnConfig.SpawnPoints.Count == 0");
                return null;
            }
            
            var index = Random.Range(0, _spawnConfig.SpawnPoints.Count);
            return _spawnConfig.SpawnPoints[index];
        }

        private NPCGuestSettings GetRandomNPCType()
        {
            if (_spawnConfig.AvailableNPCTypes.Count == 0)
            {
                Debug.LogError("_spawnConfig.AvailableNPCTypes.Count == 0");
                return null;
            }


            var index = Random.Range(0, _spawnConfig.AvailableNPCTypes.Count);
            return _spawnConfig.AvailableNPCTypes[index];
        }

        public void RegisterGuestDeparture(NPCGuestController guest)
        {
            if (_activeGuests.Contains(guest))
            {
                _activeGuests.Remove(guest);
                guest.Deactivate();
            }
        }

        private void OnGuestReachExitPoint(NPCGuestController guest)
        {
            guest.ReachExitPoint -= OnGuestReachExitPoint;
            RegisterGuestDeparture(guest);
        }
    }
}
