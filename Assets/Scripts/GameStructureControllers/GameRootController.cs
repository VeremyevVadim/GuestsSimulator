using UnityEngine;

namespace Casino.Base
{
    public class GameRootController : IController
    {
        private readonly MainSceneController _mainSceneController;
        private readonly GameStateController _gameStateController;

        public GameRootController(MainSceneController mainSceneController, GameStateController gameStateController)
        {
            _mainSceneController = mainSceneController;
            _gameStateController = gameStateController;
        }

        public void Activate()
        {
            Debug.Log($"GameRootController Activate");
            _mainSceneController.Activate();
            _gameStateController.Activate();
        }

        public void Deactivate()
        {
            _mainSceneController.Deactivate();
            _gameStateController.Deactivate();
        }
    }
}
