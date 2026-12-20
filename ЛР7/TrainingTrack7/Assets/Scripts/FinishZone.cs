using UnityEngine;
namespace TrainingTrack7
{
    [RequireComponent(typeof(Collider))]
    public sealed class FinishZone : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        private void OnTriggerEnter(Collider other)
        {
            if (level == null || other.attachedRigidbody == null) return;
            if (other.attachedRigidbody.TryGetComponent<PilotMotor>(out PilotMotor pilot)
                && pilot == level.Pilot) level.TryFinish();
        }
    }
}
