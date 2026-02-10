using Casino.NPC;
using UnityEngine;

namespace Casino.Base
{
    public class MainSceneController : IController
    {
        private readonly NPCManagerController _npcManagerController;

        public MainSceneController(NPCManagerController npcManagerController)
        {
            _npcManagerController = npcManagerController;
        }

        public void Activate()
        {
            Debug.Log($"MainSceneController Activate");
            _npcManagerController.Activate();
        }

        public void Deactivate()
        {
            _npcManagerController.Deactivate();
        }
    }
}
