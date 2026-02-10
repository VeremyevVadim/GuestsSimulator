using Casino.Base;
using UnityEngine;
using UnityEngine.InputSystem;


namespace Casino
{
    public class GameStateController : IController
    {
        private GameStateType _currentGameState = GameStateType.Playing;

        private PlacementStateController _placementController;

        private readonly PlacementStateControllerSettings _placementStateControllerSettings;
        private readonly InputManager _inputManager;
        private readonly GameTickModel _tickModel;
        private readonly CasinoEventModel _eventModel;

        public GameStateController(
            PlacementStateControllerSettings placementStateControllerSettings,
            InputManager inputManager,
            GameTickModel tickModel,
            CasinoEventModel eventModel)
        {
            _placementStateControllerSettings = placementStateControllerSettings;
            _inputManager = inputManager;
            _tickModel = tickModel;
            _eventModel = eventModel;
        }

        private void SwitchState(GameStateType newState)
        {
            _currentGameState = newState;
        }

        public void Activate()
        {
            Debug.Log($"GameStateController Activate");
            _inputManager.Actions.Player.PlacementState.performed += OnPlacementState;
            _inputManager.Actions.Player.PickUpObject.performed += OnPickUpPerformed;
            _eventModel.StopPlacement += OnStopPlacement;
        }
        public void Deactivate()
        {
            _inputManager.Actions.Player.PlacementState.performed -= OnPlacementState;
            _inputManager.Actions.Player.PickUpObject.performed -= OnPickUpPerformed;
            _eventModel.StopPlacement -= OnStopPlacement;
        }

        private void OnPlacementState(InputAction.CallbackContext context)
        {
            StartPlacement();
        }

        private void StartPlacement(PlacableObject objectToRelocate = null)
        {
            SwitchState(GameStateType.Placement);
            _placementController = new PlacementStateController(_placementStateControllerSettings, _inputManager, _tickModel, _eventModel, objectToRelocate);
            _placementController.Activate();
            _placementController.StartPlacement();
        }

        private void OnStopPlacement()
        {
            SwitchState(GameStateType.Playing);
            _placementController.Deactivate();
            _placementController = null;
        }

        private void OnPickUpPerformed(InputAction.CallbackContext context)
        {
            if (_currentGameState == GameStateType.Placement)
            {
                return;
            }

            var ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out var hit, 100f, _placementStateControllerSettings.PlacableObjectLayer))
            {
                var placableObject = hit.collider.GetComponentInParent<PlacableObject>();

                if (placableObject != null)
                {
                    StartPlacement(placableObject);
                }
            }
        }
    }
}
