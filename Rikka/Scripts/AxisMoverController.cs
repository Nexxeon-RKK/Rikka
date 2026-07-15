using System.Collections;
using UnityEngine;

namespace Assets.Rikka.Scripts
{
    public class AxisMoverController : MonoBehaviour
    {
        private GameObject _object;
        public void SetObject(GameObject @object)
        {
            gameObject.SetActive(true);
            _object = @object;
        }
        public void Disable()
        {
            gameObject.SetActive(false);
        }
        private void Update()
        {
            if(_object != null)
                transform.position = _object.transform.position;
        }
    }
}