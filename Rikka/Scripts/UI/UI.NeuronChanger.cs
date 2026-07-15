using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rikka.UI
{
    public partial class UI
    {
        [Serializable]
        private class NeuronChanger
        {
            [SerializeField] private Button _closeButton;
            [SerializeField] private GameObject _neuronSettingsTab;
            [SerializeField] private TMP_InputField _maxValue;
            [SerializeField] private TMP_InputField _dempfer;
            [SerializeField] private TMP_InputField _treshold;
            [SerializeField] private TMP_InputField _activationTime;
            [SerializeField] private TMP_InputField _sleepTime;

            private Neuron _pickedNeuron;

            public void Init()
            {
                _maxValue.onEndEdit.AddListener((string newValue) => OnValueChange(newValue));
                _dempfer.onEndEdit.AddListener((string newValue) => OnValueChange(newValue));
                _treshold.onEndEdit.AddListener((string newValue) => OnValueChange(newValue));
                _activationTime.onEndEdit.AddListener((string newValue) => OnValueChange(newValue));
                _sleepTime.onEndEdit.AddListener((string newValue) => OnValueChange(newValue));

                _closeButton.onClick.AddListener(CloseTab);
            }
            public void GetStats(Neuron neuron)
            {
                _neuronSettingsTab.SetActive(true);
                _pickedNeuron = neuron;

                _maxValue.text = neuron.MaxValue.ToString();
                _dempfer.text = neuron.Dempfer.ToString();
                _treshold.text = neuron.Treshold.ToString();
                _activationTime.text = neuron.ActivationTime.ToString();
                _sleepTime.text = neuron.SleepTime.ToString();
            }
            public void CloseTab()
            {
                _neuronSettingsTab.SetActive(false);
            }
            private void OnValueChange(string newValue)
            {
                if (MainScript.DebugMode)
                    Debug.Log($"ValueChanged for {_pickedNeuron}");

                SetStats();
            }
            private void SetStats()
            {
                _pickedNeuron.MaxValue = float.Parse(_maxValue.text);
                _pickedNeuron.Dempfer = float.Parse(_dempfer.text);
                _pickedNeuron.Treshold = float.Parse(_treshold.text);
                _pickedNeuron.ActivationTime = float.Parse(_activationTime.text);
                _pickedNeuron.SleepTime = float.Parse(_sleepTime.text);
            }
        }
    }
}
