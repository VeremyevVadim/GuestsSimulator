using System.Collections.Generic;
using UnityEngine;

namespace Casino
{
    [System.Serializable]
    public class PlacementStateControllerSettings
    {
        public LayerMask FloorLayer;
        public LayerMask PlacableObjectLayer;

        public Transform PlacementRoot;
        public Material ValidMat;
        public Material InvalidMat;
        public float RotationSpeed = 150f;
        public float Smoothness = 8f;
        public float MaxDistance = 10f;
        
        public List<PlacableObject> PlacableObjects;
    }
}
