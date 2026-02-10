using Casino.Base;
using UnityEngine;

namespace Casino.NPC
{
    public class NPCManagerController : IController
    {
        private readonly NPCCasinoGuestsController _npcCasinoGuestsController;
        //private NPCCasinoStuffController _casinoStuffController;
        //private NPCSceneCrowdController _sceneCrowdController;

        public NPCManagerController(NPCCasinoGuestsController npcCasinoGuestsController)
        {
            _npcCasinoGuestsController = npcCasinoGuestsController;
        }
        

        public void Activate()
        {
            Debug.Log($"NPCManagerController Activate");

            _npcCasinoGuestsController.Activate();
            //_casinoStuffController.Acticate();
            //_sceneCrowdController.Acticate();
        }

        public void Deactivate()
        {
            _npcCasinoGuestsController.Deactivate();
        }
    }
}
