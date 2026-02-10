using Casino.Base;
using Casino.NPC;

namespace Casino.Interior
{
    public class ToiletCounter : InteractableObject
    {
        public override NPCGuestNeedType TypeToSatisfy => NPCGuestNeedType.Bladder;

        protected override void OnServiceCompleted(NPCGuestController guest)
        {
            base.OnServiceCompleted(guest);

            guest.SetBrainState(NPCGuestStateType.Wandering);
            guest.Needs.RefillNeed(NPCGuestNeedType.Bladder, _settings.NeedRefillAmount);
        }
    }
}
