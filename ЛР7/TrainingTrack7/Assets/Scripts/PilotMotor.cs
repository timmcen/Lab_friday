using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrainingTrack7
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PilotMotor : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        [SerializeField] private float maximumSpeed = 5f; // Метры в секунду.
        [SerializeField] private float acceleration = 15f; // Метры в секунду за секунду.
        private Rigidbody body;
        private Vector2 move;
        public event Action BarrierHit;
        public Vector2 Move { get { return move; } }
        public float HorizontalSpeed
        {
            get
            {
                if (body == null) return 0f;
                Vector3 v = body.linearVelocity;
                return new Vector2(v.x, v.z).magnitude;
            }
        }

        private void Awake() { body = GetComponent<Rigidbody>(); }
        private void Update()
        {
            move = level != null && level.CanMove ? ReadMoveInput() : Vector2.zero;
        }

        private Vector2 ReadMoveInput()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return Vector2.zero;
            float x = 0f;
            float z = 0f;
            if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) x -= 1f;
            if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) x += 1f;
            if (keys.sKey.isPressed || keys.downArrowKey.isPressed) z -= 1f;
            if (keys.wKey.isPressed || keys.upArrowKey.isPressed) z += 1f;
            Vector2 input = new Vector2(x, z);
            return Vector2.ClampMagnitude(input, 1f);
        }

        private void FixedUpdate()
        {
            if (body == null || level == null || !level.CanMove) return;
            ApplyMovement(move);
        }

        private void ApplyMovement(Vector2 direction)
        {
            Vector3 target = new Vector3(direction.x, 0f, direction.y) * maximumSpeed;
            Vector3 current = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
            Vector3 change = Vector3.ClampMagnitude((target - current) / Time.fixedDeltaTime, acceleration);
            body.AddForce(change, ForceMode.Acceleration);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (level == null || !level.CanMove) return;
            if (collision.collider.GetComponentInParent<Barrier>() == null) return;
            BarrierHit?.Invoke();
        }

        public void StopMotion()
        {
            move = Vector2.zero;
            if (body == null) return;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        private void OnApplicationFocus(bool focused) { if (!focused) move = Vector2.zero; }
        private void OnDisable() { move = Vector2.zero; }
    }
}
