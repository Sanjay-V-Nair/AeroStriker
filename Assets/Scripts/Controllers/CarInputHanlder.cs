using UnityEngine;
using UnityEngine.InputSystem;

namespace HyperLink.Controllers {

    /// <summary>
    /// Reads raw player input from the New Input System and exposes
    /// clean, normalised values for other systems to consume.
    /// This class owns nothing about physics or visuals.
    /// </summary>
    public class CarInputHandler : MonoBehaviour {

        // ── Public read-only state ────────────────────────────────────────────
        /// <summary>Throttle: 1 = full forward, -1 = full reverse.</summary>
        public float Throttle { get; private set; }

        /// <summary>Steering: -1 = full left, 1 = full right.</summary>
        public float Steering { get; private set; }

        /// <summary>True while the brake button is held.</summary>
        public bool IsBraking { get; private set; }

        // ── Input action references ───────────────────────────────────────────
        [Header("Input Actions")]
        [Tooltip("Action that returns a Vector2: x = steer, y = throttle.")]
        [SerializeField] private InputActionReference driveAction;

        [Tooltip("Action that is true while the brake is held.")]
        [SerializeField] private InputActionReference brakeAction;

        // ── Unity lifecycle ───────────────────────────────────────────────────
        private void OnEnable() {
            driveAction.action.Enable();
            brakeAction.action.Enable();
        }

        private void OnDisable() {
            driveAction.action.Disable();
            brakeAction.action.Disable();
        }

        private void Update() {
            var drive = driveAction.action.ReadValue<Vector2>();
            Steering = drive.x;                                  // A/D or Left/Right
            Throttle = drive.y;                                  // W/S or Up/Down
            IsBraking = brakeAction.action.IsPressed();
        }
    }
}