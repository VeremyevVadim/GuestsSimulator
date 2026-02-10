using Casino.Base;
using Casino.NPC;

namespace Casino.Interior
{
    public class BarCounter : InteractableObject
    {
        public override NPCGuestNeedType TypeToSatisfy => NPCGuestNeedType.Hunger;

        protected override void OnServiceCompleted(NPCGuestController guest)
        {
            base.OnServiceCompleted(guest);

            guest.SetBrainState(NPCGuestStateType.Wandering);
            guest.Needs.RefillNeed(NPCGuestNeedType.Hunger, _settings.NeedRefillAmount);
        }
    }
}
