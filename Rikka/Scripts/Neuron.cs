using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Neuron : MonoBehaviour, IPickable
{
    [SerializeField] private List<Dendrite> _dendrite;

    public float MaxValue;
    public float Dempfer;
    public float Treshold;
    public float ActivationTime;
    public float SleepTime;

    private float _currentValue;
    private bool _takeSignal = true;

    public Vector3 position => transform.position;

    public event Action Activated;
    public void GetValue(float value)
    {
        if (_currentValue + value <= MaxValue)
            _currentValue += value;
    }
    private IEnumerator ValueDecrease(float value)
    {
        float signal = value;
        while (signal != 0)
        {
            yield return new WaitForSeconds(0.01f);
            signal -= Dempfer;
            _currentValue -= Dempfer;
        }    
    }
    private IEnumerator BeforeActivate()
    {
        StartCoroutine(Sleep());
        yield return new WaitForSeconds(ActivationTime);
        Activate();
    }
    private IEnumerator Sleep()
    {
        _takeSignal = false;
        yield return new WaitForSeconds(SleepTime);
        _takeSignal = true;
    }
    public void Activate()
    {
        Activated?.Invoke();
    }

    public void AddDendrite(Dendrite dendrite)
    {
        _dendrite.Add(dendrite);
    }
}
