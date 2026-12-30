using UnityEngine;

namespace LastHorizon {
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SimcadeCar : MonoBehaviour {
        public WheelCollider[] wheels = new WheelCollider[4]; // FL FR RL RR
        public Transform[] visualWheels = new Transform[4];
        public float steering, throttle, brake;
        public float nitrous = 1f;
        public bool boost;
        public int Gear { get; private set; } = 1;
        public float Speed => body ? body.linearVelocity.magnitude * 3.6f : 0;
        Rigidbody body;
        float steerAngle;
        public void Configure() {
            body = GetComponent<Rigidbody>();
            body.mass = 1540;
            body.centerOfMass = new Vector3(0, -.28f, 0);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.linearDamping = .045f;
            body.angularDamping = .45f;
        }
        void Awake() { Configure(); }
        void FixedUpdate() {
            if (wheels[0] == null) return;
            float speed = Speed;
            float forward = Vector3.Dot(body.linearVelocity, transform.forward);
            Gear = Mathf.Clamp(1 + Mathf.FloorToInt(speed / 37), 1, 6);
            float torque = Mathf.Lerp(1900, 650, Mathf.Clamp01(speed / 210));
            float requested = Mathf.Clamp(steering, -1, 1) * Mathf.Lerp(34, 9, Mathf.Clamp01(speed / 135));
            steerAngle = Mathf.MoveTowards(steerAngle, requested, 115 * Time.fixedDeltaTime);
            wheels[0].steerAngle = wheels[1].steerAngle = steerAngle;
            bool useBoost = boost && throttle > .2f && nitrous > .01f && speed < 230;
            if (useBoost) { torque *= 1.45f; nitrous = Mathf.Max(0, nitrous - Time.fixedDeltaTime / 7); }
            float braking = Mathf.Clamp01(brake);
            float motor = braking > .05f || speed > 230 ? 0 : torque * Mathf.Clamp01(throttle);
            for (int i = 0; i < 4; i++) {
                wheels[i].motorTorque = i >= 2 ? motor / 2 : 0;
                wheels[i].brakeTorque = braking * (i < 2 ? 2600 : 1900);
                var friction = wheels[i].sidewaysFriction;
                friction.stiffness = i < 2 ? 1.45f : Mathf.Lerp(1.5f, .95f, Mathf.Clamp01(throttle * Mathf.Abs(steering) * speed / 95));
                wheels[i].sidewaysFriction = friction;
            }
            if (forward > 0) body.AddForce(-transform.up * (forward * forward * 1.8f));
            if (transform.position.y < -15) Recover();
        }
        void LateUpdate() {
            for (int i = 0; i < 4; i++) if (wheels[i] && visualWheels[i]) {
                wheels[i].GetWorldPose(out var p, out var q);
                visualWheels[i].SetPositionAndRotation(p, q);
            }
        }
        public void Recover() {
            float z = Mathf.Clamp(transform.position.z, 10, PocWorld.Length - 20);
            transform.SetPositionAndRotation(new Vector3(PocWorld.Center(z), 1.1f, z), Quaternion.LookRotation(new Vector3(PocWorld.Center(z + 1) - PocWorld.Center(z), 0, 1)));
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            steering = throttle = brake = 0;
        }
    }
}
