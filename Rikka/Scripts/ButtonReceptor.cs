using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Rikka.Scripts
{
    public class ButtonReceptor : MonoBehaviour, IPickable
    {
        [SerializeField] private Button _button;
        [SerializeField] private List<Dendrite> _dendrites;

        public Vector3 position => transform.position;

        public event Action Activated;
        public void AddDendrite(Dendrite dendrite)
        {
            if(_dendrites.Contains(dendrite) == false)
                _dendrites.Add(dendrite);
        }
        public void Activate()
        {
                
        }
    }
}