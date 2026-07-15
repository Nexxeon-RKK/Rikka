using System;
using UnityEngine;

namespace Rikka.UI
{
    public partial class UI
    {
        [Serializable]
        private class NeuronPicker
        {
            [SerializeField] private LayerMask _neuronMask;

            public event Action<Neuron> GetNeuron;
            public void OnClick(Ray ray)
            {
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100, _neuronMask) && hit.collider.GetComponent<Neuron>())
                {
                    Neuron neuron = hit.collider.GetComponent<Neuron>();
                    GetNeuron?.Invoke(neuron);
                }
            }
        }
    }
}
