using System.Collections;
using UnityEngine;

namespace Assets.Rikka.Scripts
{
    public class AxisMover : MonoBehaviour
    {
        [SerializeField] private Vector3 _axis;
        public Vector3 Axis => _axis;
    }
}