using System;
namespace TrainingTrack8
{
    [Serializable] public sealed class SaveData
    {
        public int version;
        public int unlocked;
        public float[] bestTimes;
        public float volume;
        public bool effects;
        public int totalFinishes;
        public string savedUtc;
    }
    [Serializable] public sealed class SaveV1
    {
        public int version;
        public int unlocked;
        public float bestLevel1;
        public float bestLevel2;
    }
    [Serializable] public sealed class SaveHeader { public int version; }
}
