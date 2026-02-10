using Casino.Base;
using System.Collections.Generic;
using System.Linq;
using Casino.Settings;

namespace Casino.NPC
{
    public class NPCGuestNeedsController : IController
    {
        public event System.Action<NPCGuestNeedType> OnNeedEmergency;

        private readonly GameTickModel _tickModel;

        private Dictionary<NPCGuestNeedType, NPCGuestNeed> _needs = new Dictionary<NPCGuestNeedType, NPCGuestNeed>();

        public NPCGuestNeedsController(NPCGuestSettings npcSettings, GameTickModel tickModel)
        {
            _tickModel = tickModel;
            Initialize(npcSettings);
        }

        public void Initialize(NPCGuestSettings npcSettings)
        {
            CreateNeed(NPCGuestNeedType.Hunger, npcSettings.HungerRate);
            CreateNeed(NPCGuestNeedType.Bladder, npcSettings.BladderRate);
            CreateNeed(NPCGuestNeedType.Boredom, npcSettings.BoredomRate);

            _needs[NPCGuestNeedType.Hunger].Value = 0;
            _needs[NPCGuestNeedType.Bladder].Value = 0;
            _needs[NPCGuestNeedType.Boredom].Value = 0;
            _needs[NPCGuestNeedType.Boredom].CriticalThreshold = 100;
            _needs[NPCGuestNeedType.Boredom].ActionOnThreshold = NPCGuestStateType.Leaving;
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
            foreach (var need in _needs.Values)
            {
                need.Tick(deltaTime);

                if (need.Value >= 100)
                {
                    OnNeedEmergency?.Invoke(need.Type);
                }
            }
        }

        public NPCGuestNeed GetMostUrgentNeed()
        {
            var criticalNeeds = _needs.Values.Where(n => n.IsCritical);

            if (!criticalNeeds.Any())
            {
                return null;
            }

            var mostUrgent = criticalNeeds.OrderByDescending(n => n.Value).First();

            return mostUrgent;
        }

        public float GetValue(NPCGuestNeedType type)
        {
            return _needs.ContainsKey(type) ? _needs[type].Value : 0;
        }

        public void RefillNeed(NPCGuestNeedType type, float amount = 100f)
        {
            if (_needs.ContainsKey(type))
            {
                _needs[type].Satisfy(amount);
            }
        }

        public void IncreaseNeed(NPCGuestNeedType type, float amount = 100f)
        {
            if (_needs.ContainsKey(type))
            {
                _needs[type].Satisfy(amount);
            }
        }

        public void IncreaseBoredom(float amount) => _needs[NPCGuestNeedType.Boredom].Value += amount;
        public void ReduceBoredom(float amount) => _needs[NPCGuestNeedType.Boredom].Satisfy(amount);

        private void CreateNeed(NPCGuestNeedType type, float rate)
        {
            _needs[type] = new NPCGuestNeed { Type = type, GrowthRate = rate, Value = 0 };
        }
    }
}
