using Assets.Rikka.Scripts;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Rikka.UI
{
    [Serializable]
    public partial class UI
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private Button _createNeuronButton;
        [SerializeField] private NeuronChanger _neuronChanger;
        [SerializeField] private NeuronPicker _neuronPicker;
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private DendriteCreator _dendriteCreator;
        [SerializeField] private NeuronMover _neuronMover;
        private InputActions _actions;
        public void Init(InputActions actions)
        {
            _actions = actions;
            _actions.UI.Click.performed += OnClick;

            _neuronChanger.Init();
            _cameraController.Init(_actions);
            _neuronMover.Init(_actions);

            _neuronPicker.GetNeuron += NeuronRecieved;
            _neuronPicker.GetNeuron += NeuronRecieved;

            MainScript.AddUpdatable?.Invoke(_cameraController);
            MainScript.AddUpdatable?.Invoke(_neuronMover);
        }
        public void NeuronRecieved(Neuron neuron)
        {
            _neuronChanger.GetStats(neuron);
            _neuronMover.PickNeuron(neuron);
        }
        public void OnClick(InputAction.CallbackContext context)
        {
            Ray ray = _camera.ScreenPointToRay(_actions.UI.ClickPosition.ReadValue<Vector2>());

            _neuronPicker.OnClick(ray);
            _dendriteCreator.OnClick(ray);
            _neuronMover.OnClick(ray);
        }
    }
}
