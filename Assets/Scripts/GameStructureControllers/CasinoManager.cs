using Casino.Base;
using Casino.Interior;
using Casino.NPC;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Casino
{
    public class CasinoManager : MonoBehaviour
    {
        [Header("Interactables")]
        [SerializeField]
        private List<SlotMachine> _allSlotMachines;

        [SerializeField]
        private List<InteractableObject> _allServicePoints;

        [Header("Navigation")]
        [SerializeField]
        private Transform _mainExitPoint;

        public bool IsAnyFreeSlot()
        {
            var isAnyAvailableSlot = false;

            foreach (var slot in _allSlotMachines)
            {
                if (slot.IsFree)
                {
                    isAnyAvailableSlot = true;
                }
            }

            return isAnyAvailableSlot;
        }

        public bool IsAnyAvailableSlot()
        {
            var isAnyAvailableSlot = false;

            foreach (var slot in _allSlotMachines)
            {
                if (!slot.IsFull)
                {
                    isAnyAvailableSlot = true;
                }
            }

            return isAnyAvailableSlot;
        }

        public SlotMachine GetNearestSlot(Vector3 position)
        {
            SlotMachine bestTarget = null;
            var closestDist = float.MaxValue;

            var freeSlots = _allSlotMachines.Where(slot => slot.IsFree).ToList();
            if (freeSlots.Count > 0)
            {
                foreach (var slot in freeSlots)
                {
                    var dist = Vector3.Distance(position, slot.transform.position);
                    if (dist < closestDist)
                    {
                        closestDist = dist;
                        bestTarget = slot;
                    }
                }
            }
            else
            {
                var availableSlots = _allSlotMachines.Where(slot => !slot.IsFull).ToList();
                if (availableSlots.Count > 0)
                {
                    foreach (var slot in availableSlots)
                    {
                        var dist = Vector3.Distance(position, slot.transform.position);
                        if (dist < closestDist)
                        {
                            closestDist = dist;
                            bestTarget = slot;
                        }
                    }
                }
            }

            return bestTarget;
        }

        public InteractableObject GetNearestService(Vector3 position, NPCGuestNeedType type)
        {
            InteractableObject bestTarget = null;
            var closestDist = float.MaxValue;

            foreach (var service in _allServicePoints)
            {
                if (service.TypeToSatisfy != type) continue;

                if (service.IsFull) continue;

                var dist = Vector3.Distance(position, service.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    bestTarget = service;
                }
            }
            return bestTarget;
        }

        public Vector3 GetMainExitPosition()
        {
            return _mainExitPoint.position;
        }
    }
}
