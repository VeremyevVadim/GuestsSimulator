using UnityEngine;

namespace Casino.NPC
{
    public class NPCGuestNeed
    {
        public NPCGuestNeedType Type;
        public float Value;
        public float GrowthRate;
        public float CriticalThreshold = 70f;
        public NPCGuestStateType ActionOnThreshold = NPCGuestStateType.SatisfyNeed;

        public bool IsCritical => Value >= CriticalThreshold;

        public void Tick(float deltaTime)
        {
            Value += GrowthRate * deltaTime;
            Value = Mathf.Clamp(Value, 0, 100);
        }

        public void Satisfy(float amount)
        {
            Value -= amount;
            if (Value < 0) Value = 0;
        }

        public void Increase(float amount)
        {
            Value -= amount;
            if (Value < 0) Value = 0;
        }
    }
}
