using System;
using UnityEngine;

namespace HyperLink.Models {
    
    [Serializable]
    public struct Wheel {
        public Axel axel;
        public WheelCollider wheelCollider;
        public GameObject wheelObject;
        public TrailRenderer wheelTrailRenderer;
    }

    public enum Axel {
        Front,
        Rear,
    }
}