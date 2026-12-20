using UnityEngine;
namespace TrainingTrack8
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ForceExample : MonoBehaviour
    {
        private Rigidbody body;
        private bool stopped;
        private void Awake() { body = GetComponent<Rigidbody>(); }
        private void FixedUpdate()
        {
            if (!stopped) body.AddForce(Vector3.forward * 2f, ForceMode.Acceleration);
        }
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.GetComponent<Barrier>() == null) return;
            stopped = true;
            body.linearVelocity = Vector3.zero;
        }
        private void OnGUI()
        {
            GUI.Label(new Rect(15, 15, 650, 35), stopped
                ? "Контакт с барьером. Приложение прекратило ускорение."
                : "Куб ускоряется на 2 метра в секунду за каждую секунду.");
        }
    }
}
