using System.Collections.Generic;
using HyperLink.Models;
using UnityEngine;

namespace HyperLink.Views {

    /// <summary>
    /// Pure visual layer: syncs each wheel mesh GameObject to its
    /// WheelCollider's world pose every frame. No physics, no input.
    /// </summary>
    public class CarView : MonoBehaviour {

        [SerializeField] private List<Wheel> wheels;

        private void Update() {
            foreach (var wheel in wheels) {
                SyncWheelMesh(wheel);
            }
        }

        /// <summary>
        /// Ask the WheelCollider where the contact patch actually is
        /// and move the visual mesh to match.
        /// </summary>
        private static void SyncWheelMesh(Wheel wheel) {
            if (wheel.wheelCollider == null || wheel.wheelObject == null) return;

            wheel.wheelCollider.GetWorldPose(out Vector3 position, out Quaternion rotation);
            wheel.wheelObject.transform.SetPositionAndRotation(position, rotation);
        }
    }
}