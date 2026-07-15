using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rikka.UI
{
    public partial class UI
    {
        [Serializable]
        private class DendriteCreator
        {
            [SerializeField] private Dendrite _dendritePrefab;
            [SerializeField] private LayerMask _pickableMask;
            [SerializeField] private Toggle _creatingDendrite;

            private IPickable _pickableObject;
            public void OnClick(Ray ray)
            {
                if (_creatingDendrite.isOn)
                {
                    RaycastHit hit;
                    if (Physics.Raycast(ray, out hit, 100, _pickableMask) && hit.collider.GetComponent<IPickable>() != null)
                    {
                        IPickable @object = hit.collider.GetComponent<IPickable>();
                        if (_pickableObject != null)
                        {
                            Dendrite dendrite = GameObject.Instantiate(_dendritePrefab);
                            dendrite.Init(_pickableObject, @object);
                            _pickableObject = null;
                        }
                        else
                        {
                            _pickableObject = @object;
                        }
                    }
                }
            }
        }
    }
}
