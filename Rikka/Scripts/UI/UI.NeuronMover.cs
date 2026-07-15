using Assets.Rikka.Scripts;
using System;
using UnityEngine;

namespace Rikka.UI
{
    public partial class UI
    {
        [Serializable]
        private class NeuronMover : IUpdatable
        {
            [SerializeField] private AxisMoverController _controller;
            [SerializeField] private LayerMask _axisMask;
            [SerializeField] private float _speed;
            private Neuron _neuron;
            private InputActions _actions;
            private Vector3 _axis;
            public void Init(InputActions actions)
            {
                _actions = actions;
            }
            public void PickNeuron(Neuron neuron)
            {
                _neuron = neuron;
                _controller.SetObject(neuron.gameObject);
            }
            public void OnClick(Ray ray)
            {
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100, _axisMask) && hit.collider.GetComponent<AxisMover>())
                {
                    AxisMover axis = hit.collider.GetComponent<AxisMover>();
                    _axis = axis.Axis;
                }
            }
            public void Update()
            {
                if (_neuron != null && _actions.UI.Click.IsPressed())
                {
                    Vector2 mouseDrag = _actions.UI.MouseDrag.ReadValue<Vector2>();
                    Vector3 move;
                    if (_axis.z == 0)
                        move = _axis * _speed * Time.deltaTime * mouseDrag;
                    else
                        move = new Vector3(0, 0, mouseDrag.x * _axis.z) * _speed * Time.deltaTime;
                    _neuron.transform.position += move;
                }
                else if(_actions.UI.Click.IsPressed() == false)
                {
                    _axis = Vector3.zero;
                }
            }
        }
    }
}
