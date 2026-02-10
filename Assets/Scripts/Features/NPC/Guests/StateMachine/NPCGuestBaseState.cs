namespace Casino.NPC
{
    public class NPCGuestBaseState
    {
        protected NPCGuestController _guest;
        protected NPCGuestBrainController _brain;

        public NPCGuestBaseState(NPCGuestController guest, NPCGuestBrainController brain)
        {
            _guest = guest;
            _brain = brain;
        }

        public virtual void Enter() { }
        public virtual void Tick() { }
        public virtual void Exit() { }
    }
}
