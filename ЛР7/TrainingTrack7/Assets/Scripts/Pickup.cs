using UnityEngine;

namespace TrainingTrack7
{
    [RequireComponent(typeof(Collider))]
    public sealed class Pickup : MonoBehaviour
    {
        [SerializeField] private int id = 1;
        [SerializeField] private LevelController level;
        private bool taken;
        public int Id { get { return id; } }

        private void OnTriggerEnter(Collider other)
        {
            if (taken || level == null || other.attachedRigidbody == null) return;
            if (!other.attachedRigidbody.TryGetComponent<PilotMotor>(out PilotMotor pilot) || pilot != level.Pilot) return;
            if (!level.TryCollect(id)) return;
            taken = true;
            GetComponent<Collider>().enabled = false;
            gameObject.SetActive(false);
        }
    }
}
