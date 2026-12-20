using UnityEngine;

namespace TrainingTrack
{
    public sealed class SpinExample : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 30f;
        private void Update()
        {
            transform.Rotate(Vector3.up, degreesPerSecond * Time.deltaTime, Space.World);
        }
    }
}
