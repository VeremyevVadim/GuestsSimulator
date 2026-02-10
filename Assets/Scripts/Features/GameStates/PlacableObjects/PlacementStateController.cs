using Casino.Base;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Casino
{
    public class PlacementStateController : IController
    {
        private readonly InputManager _inputManager;
        private readonly PlacementStateControllerSettings _settings;
        private readonly GameTickModel _tickModel;
        private readonly CasinoEventModel _eventModel;

        private PlacableObject _objectToRelocate;

        private PlacableObject _previewObject;
        private PlacableObject _prefabToPlace;
        private float _currentRotationY;

        public PlacementStateController(
            PlacementStateControllerSettings placementStateControllerSettings,
            InputManager inputManager,
            GameTickModel tickModel,
            CasinoEventModel eventModel,
            PlacableObject objectToRelocate = null)
        {
            _settings = placementStateControllerSettings;
            _inputManager = inputManager;
            _tickModel = tickModel;
            _objectToRelocate = objectToRelocate;
            _eventModel = eventModel;
        }

        public void Activate()
        {
            Debug.Log($"PlacementStateController Activate");

            _tickModel.OnUpdate += Update;
            _inputManager.Actions.PlacementState.Place.performed += OnPlaceClicked;
            _inputManager.Actions.PlacementState.Cancel.performed += OnCancelClicked;
            _inputManager.ChangeInputMap(InputMapType.PlacementState);
        }

        public void Deactivate()
        {
            _tickModel.OnUpdate -= Update;
            _inputManager.Actions.PlacementState.Place.performed -= OnPlaceClicked;
            _inputManager.Actions.PlacementState.Cancel.performed -= OnCancelClicked;
            _inputManager.ChangeInputMap(InputMapType.Player);
        }

        private void Update(float _)
        {
            if (_prefabToPlace == null)
            {
                return;
            }

            MovePreviewToCursor();
            UpdateValidationFeedback();
            HandleRotation();
        }

        private void OnPlaceClicked(InputAction.CallbackContext context)
        {
            ConfirmPlacement();
        }

        private void OnCancelClicked(InputAction.CallbackContext context)
        {
            CancelPlacement();
        }

        public void StartPlacement()
        {
            if (_objectToRelocate == null)
            {
                _prefabToPlace = GetRandomPlacableObject();
                _currentRotationY = 0f;
            }
            else
            {
                _prefabToPlace = _settings.PlacableObjects.FirstOrDefault(o => o.ID == _objectToRelocate.ID);
                _currentRotationY = _objectToRelocate.transform.eulerAngles.y;
                Object.Destroy(_objectToRelocate.gameObject);

            }

            _previewObject = Object.Instantiate(_prefabToPlace, parent: _settings.PlacementRoot);
            _previewObject.transform.rotation = Quaternion.Euler(0, _currentRotationY, 0);
            _previewObject.Collider.isTrigger = true;

            var renderers = _previewObject.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.material = _settings.ValidMat;
            }
        }

        private void MovePreviewToCursor()
        {
            var mouseScreenPosition = Mouse.current.position.ReadValue();
            var ray = Camera.main.ScreenPointToRay(mouseScreenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, _settings.MaxDistance, _settings.FloorLayer))
            {
                _previewObject.transform.position = hit.point;
            }
        }

        private void UpdateValidationFeedback()
        {
            var isValid = !_previewObject.PlacementValidator.IsColliding;
            var renderers = _previewObject.GetComponentsInChildren<Renderer>();
            var targetMat = isValid ? _settings.ValidMat : _settings.InvalidMat;

            foreach (var r in renderers)
            {
                r.material = targetMat;
            }
        }

        private void HandleRotation()
        {
            if (_previewObject == null)
            {
                return;
            }

            var rotationInput = _inputManager.Actions.PlacementState.Rotate.ReadValue<float>();

            if (rotationInput != 0)
            {
                _currentRotationY += rotationInput * _settings.RotationSpeed * Time.deltaTime;
            }

            var targetRotation = Quaternion.Euler(0, _currentRotationY, 0);

            _previewObject.transform.rotation = Quaternion.Slerp(
                _previewObject.transform.rotation,
                targetRotation,
                Time.deltaTime * _settings.Smoothness
            );
        }

        private void ConfirmPlacement()
        {
            if (_previewObject.PlacementValidator.IsColliding)
            {
                return;
            }

            var finalObject = Object.Instantiate(
                _prefabToPlace,
                _previewObject.transform.position,
                _previewObject.transform.rotation,
                _settings.PlacementRoot.transform);

            CancelPlacement();
        }

        private void CancelPlacement()
        {
            _eventModel.InvokeStopPlacement();
            Object.Destroy(_previewObject.gameObject);
            _prefabToPlace = null;
            _objectToRelocate = null;
        }

        private PlacableObject GetRandomPlacableObject()
        {
            return _settings.PlacableObjects[Random.Range(0, _settings.PlacableObjects.Count - 1)];
        }
    }
}
