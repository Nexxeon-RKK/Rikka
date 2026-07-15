using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rikka.UI
{
    public partial class UI
    {
        [Serializable]
        private class CameraController : IUpdatable
        {
            [SerializeField] private Camera _camera;
            [SerializeField] private float _rotationSpeed;
            [SerializeField] private float _movementSpeed;

            private CameraMovement _movement;
            private CameraRotation _rotation;

            private InputActions _actions;

            public void Init(InputActions actions)
            {
                if (_camera == null)
                    throw new NullReferenceException();

                _actions = actions;

                _movement = new CameraMovement(_camera.transform, _movementSpeed);
                _rotation = new CameraRotation(_camera.transform, _actions, _rotationSpeed);

                Enable();
            }
            public void Update()
            {
                _movement.Update();
                if(_actions.UI.RightClick.IsPressed())
                    _rotation.Update();
            }
            private void Enable()
            {
                _actions.UI.MoveVector.performed += _movement.OnMove;
                _actions.UI.CameraRotation.performed += _rotation.OnRotate;
            }
            private void OnDisable()
            {
                _actions.UI.MoveVector.performed -= _movement.OnMove;
                _actions.UI.CameraRotation.performed -= _rotation.OnRotate;
            }
            private class CameraMovement
            {
                private Vector3 _direction;
                private Transform _transform;
                private float _speed;
                public CameraMovement(Transform transform, float speed)
                {
                    if (speed == 0)
                        Debug.LogWarning($"Speed is zero at {this}");
                    else if (speed < 0)
                        throw new ArgumentOutOfRangeException();

                    _transform = transform;
                    _speed = speed;
                }
                public void Update()
                {
                    _transform.position += _direction * _speed * Time.deltaTime;
                }
                public void OnMove(InputAction.CallbackContext context)
                {
                    _direction = context.ReadValue<Vector3>();
                }
            }

            private class CameraRotation
            {
                private Vector2 _direction;
                private Transform _transform;
                private float _speed;
                private InputActions _actions;
                public CameraRotation(Transform transform, InputActions actions, float speed)
                {
                    if (speed == 0)
                        Debug.LogWarning($"Speed is zero at {this}");
                    else if (speed < 0)
                        throw new ArgumentOutOfRangeException();

                    _transform = transform; 
                    _speed = speed;
                    _actions = actions;
                }
                public void Update()
                {
                    Vector2 rotationVector = _actions.UI.MouseDrag.ReadValue<Vector2>() * _speed * Time.deltaTime * 100;
                    _transform.Rotate(new Vector3(rotationVector.x, rotationVector.y, 0), Space.World);
                    if(_transform.rotation.x > 90 | _transform.rotation.x < -90)
                    {
                        _transform.rotation = Quaternion.Euler(Mathf.Clamp(_transform.rotation.x,-90,90),_transform.rotation.y, 0);
                    }
                }
                public void OnRotate(InputAction.CallbackContext context)
                {
                    
                    //_transform.Rotate(rotationVector);
                }
            }
        }
    }
}
