using System.Collections.Generic;
using UnityEngine;

namespace Casino
{
    public class PlacementValidator : MonoBehaviour
    {
        private readonly List<Collider> _collidingObjects = new List<Collider>();

        public bool IsColliding => _collidingObjects.Count > 0;

        private void OnTriggerEnter(Collider other)
        {
            if (other.isTrigger || other.gameObject.layer == LayerMask.NameToLayer("Floor"))
            {
                return;
            }

            if (!_collidingObjects.Contains(other))
            {
                _collidingObjects.Add(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (_collidingObjects.Contains(other))
            {
                _collidingObjects.Remove(other);
            }
        }
    }
}
