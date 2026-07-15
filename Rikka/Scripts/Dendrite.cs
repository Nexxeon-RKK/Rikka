using System;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Dendrite : MonoBehaviour
{
    [SerializeField] private IPickable _activatingNeuron;
    [SerializeField] private IPickable _activatedNeuron;
    private LineRenderer _line;
    public void Init(IPickable activating, IPickable activated)
    {
        _activatingNeuron = activating;
        _activatedNeuron = activated;

        _activatingNeuron.Activated += Activate;

        _line = GetComponent<LineRenderer>();
        _line.SetPositions(new Vector3[] { _activatedNeuron.position, _activatingNeuron.position });
    }    
    private void Activate()
    {
        
    }
    
}
