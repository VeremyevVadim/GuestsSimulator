using Casino.Base;
using UnityEngine;

namespace Casino
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(PlacementValidator))]
    [RequireComponent(typeof(Rigidbody))]
    public class PlacableObject : View
    {
        [SerializeField]
        private Collider _collider;

        [SerializeField]
        private PlacementValidator _placementValidator;

        [SerializeField]
        private string _id;

        public Collider Collider { get { return _collider; } }
        public PlacementValidator PlacementValidator { get { return _placementValidator; } }
        public string ID { get { return _id; } }


        protected override void OnValidate()
        {
            base.OnValidate();

            _collider = GetComponent<Collider>();
            _placementValidator = GetComponent<PlacementValidator>();
        }
    }
}
