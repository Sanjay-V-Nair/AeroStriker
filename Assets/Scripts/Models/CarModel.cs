using UnityEngine;

namespace HyperLink.Models {

    /// <summary>
    /// Pure data container for car tuning parameters.
    /// No MonoBehaviour — no Unity lifecycle overhead.
    /// Swap values here without touching controller logic.
    /// </summary>
    [CreateAssetMenu(fileName = "CarModel", menuName = "HyperLink/Car Model")]
    public class CarModel : ScriptableObject {

        [Header("Engine")]
        [Tooltip("Peak torque applied to drive wheels (Nm).")]
        public float maxMotorTorque = 1500f;

        [Header("Steering")]
        [Tooltip("Maximum wheel deflection in degrees.")]
        public float maxSteerAngle = 30f;

        [Header("Brakes")]
        [Tooltip("Brake torque applied to all wheels when braking (Nm).")]
        public float brakeTorque = 3000f;

        [Tooltip("Passive drag applied when neither throttle nor brake is input.")]
        public float coastBrakeTorque = 300f;
    }
}