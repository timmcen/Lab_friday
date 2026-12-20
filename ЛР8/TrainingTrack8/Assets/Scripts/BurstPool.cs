using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Unity.Profiling;
namespace TrainingTrack8
{
    public sealed class BurstPool : MonoBehaviour
    {
        private ObjectPool<PooledBurst> pool;
        private readonly List<PooledBurst> active=new List<PooledBurst>();
        private TrackSettings settings;
        private Material material;
        private AudioSource sound;
        private bool closing;
        private static readonly ProfilerMarker Marker=new ProfilerMarker("SSRIP8.Burst");
        public bool Ready { get; private set; }
        public bool DemoBusy { get; private set; }
        public bool UsePool { get; private set; }=true;
        public int Created { get; private set; }
        public int Active { get { return active.Count; } }
        public int Inactive { get { return pool==null?0:pool.CountInactive; } }
        public event Action Changed;
        private void Awake()
        {
            settings=GameSession.Instance.Settings;
            material=Resources.Load<Material>("BurstMaterial");
            sound=gameObject.AddComponent<AudioSource>(); sound.playOnAwake=false;
            sound.clip=Resources.Load<AudioClip>("CollectTone");
            pool=new ObjectPool<PooledBurst>(CreateItem,null,item=>item.ResetForPool(),
                item=>Destroy(item.gameObject),true,settings.poolWarmup,settings.maxRetained);
            try { WarmUp(); Ready=true; } catch(Exception ex) { GameSession.Instance.Say(ex.Message); }
        }
        private PooledBurst CreateItem()
        {
            var go=new GameObject("Сигнал сбора"); go.transform.SetParent(transform,false);
            var ps=go.AddComponent<ParticleSystem>(); ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=ps.main; main.loop=false; main.duration=settings.effectLifetime;
            main.startLifetime=settings.effectLifetime; main.startSpeed=2f; // Разлёт: 2 м/с.
            main.startSize=0.18f; // Размер частицы в метрах сцены.
            main.startColor=new Color(1f,0.8f,0.1f); main.playOnAwake=false;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=ps.emission; emission.enabled=false;
            var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Sphere;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;
            var burst=go.AddComponent<PooledBurst>(); burst.Configure(this); go.SetActive(false);
            Created++; return burst;
        }
        public void WarmUp()
        {
            var warmed=new List<PooledBurst>(settings.poolWarmup);
            for(int i=0;i<settings.poolWarmup;i++) warmed.Add(pool.Get());
            for(int i=0;i<warmed.Count;i++) pool.Release(warmed[i]);
        }
        public void PlayAt(Vector3 position)
        {
            if(!Ready || closing) return;
            if(GameSession.Instance!=null && GameSession.Instance.Data!=null && !GameSession.Instance.Data.effects) return;
            using(Marker.Auto())
            {
                bool pooled=UsePool;
                PooledBurst item=pooled?pool.Get():CreateItem();
                active.Add(item);
                item.PlayAt(position,pooled,settings.particlesPerBurst);
            }
            if(sound!=null && sound.clip!=null) sound.PlayOneShot(sound.clip);
            Changed?.Invoke();
        }
        public void Complete(PooledBurst item,bool pooled)
        {
            if(closing || item==null || !active.Remove(item)) return;
            if(pooled) pool.Release(item);
            else Destroy(item.gameObject);
            Changed?.Invoke();
        }
        public void StartComparison(bool pooled)
        {
            if(!Ready || DemoBusy || Active!=0) return;
            if(GameSession.Instance.Data!=null && !GameSession.Instance.Data.effects)
            { GameSession.Instance.Say("Включите эффекты для сравнения."); return; }
            UsePool=pooled; pool.Clear(); Created=0;
            if(UsePool) WarmUp(); DemoBusy=true; Changed?.Invoke(); StartCoroutine(CompareRoutine());
        }
        private IEnumerator CompareRoutine()
        {
            // 20 одинаковых групп по четыре, без искусственного времени измерения.
            for(int group=0;group<20;group++)
            {
                for(int i=0;i<4;i++) PlayAt(new Vector3(-3f+i*2f,1f,0f));
                while(Active>0) yield return null;
                yield return null;
            }
            DemoBusy=false; UsePool=true;
            GameSession.Instance.Say("Сравнение закончено. Создано экземпляров: "+Created); Changed?.Invoke();
        }
        private void OnDestroy() { closing=true; if(pool!=null) pool.Dispose(); active.Clear(); }
    }
}
