using System;
namespace TrainingTrack8
{
    public static class SaveRules
    {
        public const int CurrentVersion=2, SlotCount=3, LevelCount=2;
        public static SaveData NewGame(float volume)
        {
            return new SaveData { version=CurrentVersion, unlocked=1,
                bestTimes=new float[LevelCount], volume=volume, effects=true,
                totalFinishes=0, savedUtc="" };
        }
        public static bool Finite(float x) { return !float.IsNaN(x) && !float.IsInfinity(x); }
        public static void CheckSlot(int slot)
        { if(slot<0 || slot>=SlotCount) throw new ArgumentOutOfRangeException(nameof(slot),"Выберите слот от 1 до 3."); }
        public static void Validate(SaveData data)
        {
            if(data==null) throw new ArgumentException("Сохранение отсутствует.");
            if(data.version!=CurrentVersion) throw new ArgumentException("Неподдерживаемая версия сохранения: "+data.version+".");
            if(data.unlocked<1 || data.unlocked>LevelCount) throw new ArgumentException("Недопустимый доступный уровень: "+data.unlocked+".");
            if(data.bestTimes==null || data.bestTimes.Length!=LevelCount) throw new ArgumentException("Ожидался массив из "+LevelCount+" рекордов.");
            for(int i=0;i<data.bestTimes.Length;i++)
                if(!Finite(data.bestTimes[i]) || data.bestTimes[i]<0f) throw new ArgumentException("Недопустимый рекорд для уровня "+(i+1)+".");
            if(!Finite(data.volume) || data.volume<0f || data.volume>1f) throw new ArgumentException("Громкость должна быть от 0 до 1.");
            if(data.totalFinishes<0) throw new ArgumentException("Число завершений не может быть отрицательным.");
        }
        public static SaveData Copy(SaveData data)
        {
            Validate(data);
            return new SaveData { version=data.version, unlocked=data.unlocked,
                bestTimes=(float[])data.bestTimes.Clone(), volume=data.volume,
                effects=data.effects, totalFinishes=data.totalFinishes, savedUtc=data.savedUtc??"" };
        }
        public static void Record(SaveData data,int level,float seconds)
        {
            Validate(data);
            if(level<1 || level>LevelCount || level>data.unlocked) throw new ArgumentException("Недоступный уровень.");
            if(!Finite(seconds) || seconds<=0) throw new ArgumentException("Нужно положительное время финиша.");
            int count=checked(data.totalFinishes+1);
            int index=level-1;
            if(data.bestTimes[index]==0 || seconds<data.bestTimes[index]) data.bestTimes[index]=seconds;
            data.unlocked=Math.Max(data.unlocked,Math.Min(LevelCount,level+1));
            data.totalFinishes=count;
        }
    }
}
