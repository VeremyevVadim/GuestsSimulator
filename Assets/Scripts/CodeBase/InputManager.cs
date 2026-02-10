using System;
using VContainer.Unity;

namespace Casino.Base
{
    public class InputManager : IInitializable, IDisposable
    {
        public InputSystemActions Actions;

        public void ChangeInputMap(InputMapType inputMapType)
        {
            switch (inputMapType)
            {
                case InputMapType.Player:
                    Actions.Player.Enable();
                    Actions.PlacementState.Disable();
                    break;
                case InputMapType.PlacementState:
                    Actions.PlacementState.Enable();
                    Actions.Player.Disable();
                    break;
            }
        }

        public void Initialize()
        {
            Actions = new InputSystemActions();
            Actions.Enable();

            ChangeInputMap(InputMapType.Player);
        }

        public void Dispose()
        {
            Actions?.Disable();
            Actions?.Dispose();
        }
    }
}

