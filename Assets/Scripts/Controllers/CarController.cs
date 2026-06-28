using System.Collections.Generic;
using HyperLink.Models;
using UnityEngine;

namespace HyperLink.Controllers {

    /// <summary>
    /// Translates normalised input values from <see cref="CarInputHandler"/>
    /// into WheelCollider physics commands, using tuning data from
    /// <see cref="CarModel"/>. Knows nothing about rendering or raw input.
    /// </summary>
    [RequireComponent(typeof(CarInputHandler))]
    public class CarController : MonoBehaviour {

        // ── Inspector wiring ──────────────────────────────────────────────────
        [Header("Dependencies")]
        [SerializeField] private CarModel carModel;
        [SerializeField] private List<Wheel> wheels;

        // ── Cached references ─────────────────────────────────────────────────
        private CarInputHandler _input;

        // ── Unity lifecycle ───────────────────────────────────────────────────
        private void Awake() {
            _input = GetComponent<CarInputHandler>();
        }

        private void FixedUpdate() {
            ApplyMotorTorque();
            ApplySteering();
            ApplyBrakes();
        }

        // ── Private helpers ───────────────────────────────────────────────────

        /// <summary>Drive the rear axle with throttle input.</summary>
        private void ApplyMotorTorque() {
            var torque = _input.Throttle * carModel.maxMotorTorque;

            foreach (var wheel in wheels) {
                if (wheel.axel == Axel.Rear) {
                    wheel.wheelCollider.motorTorque = torque;
                }
            }
        }

        /// <summary>Steer the front axle.</summary>
        private void ApplySteering() {
            float angle = _input.Steering * carModel.maxSteerAngle;

            foreach (Wheel wheel in wheels) {
                if (wheel.axel == Axel.Front) {
                    wheel.wheelCollider.steerAngle = angle;
                }
            }
        }

        /// <summary>
        /// Apply full brake torque when braking, coast drag when coasting,
        /// and zero brake torque when throttle is active.
        /// </summary>
        private void ApplyBrakes() {
            var isThrottling = Mathf.Abs(_input.Throttle) > 0.01f;

            var brake = _input.IsBraking  ? carModel.brakeTorque :
                          !isThrottling     ? carModel.coastBrakeTorque :
                                             0f;

            foreach (var wheel in wheels) {
                wheel.wheelCollider.brakeTorque = brake;
                if (wheel.wheelCollider.isGrounded && wheel.axel == Axel.Rear && _input.IsBraking)  {
                    wheel.wheelTrailRenderer.emitting = true;
                } else {
                    wheel.wheelTrailRenderer.emitting = false;
                }
            }
        }
    }
}