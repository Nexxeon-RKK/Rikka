using System;
using System.Collections;
using UnityEngine;

public interface IPickable
{
    public Vector3 position { get; }
    public event Action Activated;
    public void AddDendrite(Dendrite dendrite);
    public void Activate();
}