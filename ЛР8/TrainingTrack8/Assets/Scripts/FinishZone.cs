using UnityEngine;
namespace TrainingTrack8
{
 public sealed class FinishZone:MonoBehaviour
 {
    [SerializeField]private LevelController level;
    private void OnTriggerEnter(Collider other)
    {
       if(level==null||other.attachedRigidbody==null)return;
       if(other.attachedRigidbody.TryGetComponent<PilotMotor>(out var pilot)&&pilot==level.Pilot)level.TryFinish();
    }
 }
}
