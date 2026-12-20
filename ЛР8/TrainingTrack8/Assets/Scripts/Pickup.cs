using UnityEngine;
namespace TrainingTrack8
{
 [RequireComponent(typeof(Collider))]
 public sealed class Pickup:MonoBehaviour
 {
    [SerializeField]private int id=1;
    [SerializeField]private LevelController level;
    private bool taken;
    public int Id{get{return id;}}
    private void OnTriggerEnter(Collider other)
    {
       if(taken||level==null||other.attachedRigidbody==null)return;
       if(!other.attachedRigidbody.TryGetComponent<PilotMotor>(out var pilot)||pilot!=level.Pilot)return;
       if(!level.TryCollect(id))return;taken=true;
       BurstPool pool=FindFirstObjectByType<BurstPool>();if(pool!=null)pool.PlayAt(transform.position);
       GetComponent<Collider>().enabled=false;gameObject.SetActive(false);
    }
 }
}
