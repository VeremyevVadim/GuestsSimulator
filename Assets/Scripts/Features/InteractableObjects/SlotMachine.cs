using Casino.Base;
using Casino.NPC;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace Casino.Interior
{
    public class SlotMachine : InteractableObject
    {
        [SerializeField]
        private int _minBet = 10;

        [SerializeField]
        private int _payout = 30;

        [SerializeField]
        private float _spinDuration = 6f;

        [Range(0f, 1f)]
        [SerializeField]
        private float _winChance = 0.5f;

        [SerializeField]
        private NavMeshObstacle _chair;

        public int MinBet => _minBet;
        public int Payout => _payout;
        public float SpinDuration => _spinDuration;
        public float WinChance => _winChance;

        public override NPCGuestNeedType TypeToSatisfy => NPCGuestNeedType.Boredom;

        protected override void OnServiceCompleted(NPCGuestController guest)
        {
            base.OnServiceCompleted(guest);
        }

        protected override void OnServiceStarted(NPCGuestController guest)
        {
            base.OnServiceStarted(guest);
            guest.Movement.Warp(InteractionPoint.position);
            guest.Movement.RotateTowards(transform.position);

        }
    }
}
