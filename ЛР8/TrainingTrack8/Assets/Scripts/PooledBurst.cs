using UnityEngine;
namespace TrainingTrack8
{
    [RequireComponent(typeof(ParticleSystem))]
    public sealed class PooledBurst : MonoBehaviour
    {
        private ParticleSystem particles;
        private BurstPool owner;
        private bool leased,pooled;
        public void Configure(BurstPool value) { owner=value; particles=GetComponent<ParticleSystem>(); }
        public void PlayAt(Vector3 position,bool fromPool,int count)
        {
            transform.position=position; pooled=fromPool; leased=true;
            gameObject.SetActive(true);
            particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            particles.Play(true); particles.Emit(count);
        }
        private void Update()
        {
            if(!leased || particles.IsAlive(true)) return;
            leased=false;
            if(owner!=null) owner.Complete(this,pooled); else Destroy(gameObject);
        }
        public void ResetForPool()
        { leased=false; particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear); gameObject.SetActive(false); }
    }
}
