using Casino.Base;
using System;
using UnityEngine;

namespace Casino.NPC
{
    public class NPCGuestWalletController : IController
    {
        public event Action<float, float> OnBalanceChanged;
        public event Action OnBankrupt;

        public int TotalSpent { get; private set; }
        public int TotalWon { get; private set; }
        public int CurrentCash => _currentCash;
        public bool IsEmpty => _currentCash <= 0;
        public float ReturnOnInvestment => _initialCash > 0 ? _currentCash / _initialCash : 0;

        private int _currentCash;
        private int _initialCash;

        public NPCGuestWalletController(int startMoney)
        {
            _initialCash = startMoney;
            _currentCash = startMoney;
            TotalSpent = 0;
            TotalWon = 0;
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0)
            {
                Debug.LogError("Cannot spend negative amount!");
                return false;
            }

            if (_currentCash >= amount)
            {
                _currentCash -= amount;
                TotalSpent += amount;

                OnBalanceChanged?.Invoke(_currentCash, -amount);

                CheckBankruptcy();
                return true;
            }
            else
            {
                return false;
            }
        }

        public void AddMoney(int amount)
        {
            if (amount < 0) return;

            _currentCash += amount;
            TotalWon += amount;

            OnBalanceChanged?.Invoke(_currentCash, amount);
        }

        private void CheckBankruptcy()
        {
            if (_currentCash <= 0)
            {
                _currentCash = 0;
                OnBankrupt?.Invoke();
            }
        }

        public void Activate()
        {
        }

        public void Deactivate()
        {
        }
    }
}
