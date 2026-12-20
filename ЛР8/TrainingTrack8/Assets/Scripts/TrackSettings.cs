using UnityEngine;
namespace TrainingTrack8
{
    [CreateAssetMenu(menuName="Практикум/Настройки трассы")]
    public sealed class TrackSettings : ScriptableObject
    {
        public float maximumSpeed=5f; // Метры в секунду.
        public float acceleration=15f; // Метры в секунду за секунду.
        [Range(0f,1f)] public float initialVolume=0.7f;
        public int particlesPerBurst=12; // Частиц в одном сигнале.
        public float effectLifetime=0.6f; // Секунды.
        public int poolWarmup=4; // Четыре одновременно показываемых эффекта.
        public int maxRetained=8; // Предел только неактивных экземпляров.
        public bool IsValid()
        {
            return maximumSpeed>0 && acceleration>0 && effectLifetime>0
                && initialVolume>=0 && initialVolume<=1 && particlesPerBurst>0
                && poolWarmup>0 && maxRetained>=poolWarmup;
        }
    }
}
