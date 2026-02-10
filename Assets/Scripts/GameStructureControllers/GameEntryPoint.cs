using Casino.Base;
using System;
using UnityEngine;
using VContainer.Unity;

namespace Casino
{
    public class GameEntryPoint : IStartable, IDisposable
    {
        private readonly GameRootController _gameRootController;

        public GameEntryPoint(GameRootController gameRootController)
        {
            _gameRootController = gameRootController;
        }

        public void Start()
        {
            Debug.Log($"GameEntryPoint Start");
            _gameRootController.Activate();
        }

        public void Dispose()
        {
            _gameRootController.Deactivate();
        }
    }
}
