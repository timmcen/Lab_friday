using System;
using System.IO;
namespace TrainingTrack8
{
    public sealed class SlotStore
    {
        private readonly string folder;
        private readonly float initialVolume;
        public string Folder { get { return folder; } }
        public SlotStore(string folder,float initialVolume)
        {
            if(string.IsNullOrWhiteSpace(folder)) throw new ArgumentException("Не задана папка.");
            this.folder=folder; this.initialVolume=initialVolume;
        }
        public string PathFor(int slot)
        { SaveRules.CheckSlot(slot); return Path.Combine(folder,"slot_"+(slot+1)+".json"); }
        public bool Exists(int slot) { return File.Exists(PathFor(slot)); }
        public SaveData Load(int slot)
        {
            string path=PathFor(slot);
            if(!File.Exists(path)) return null;
            string text=File.ReadAllText(path);
            return SaveCodec.Decode(text,initialVolume);
        }
        public void Save(int slot,SaveData data)
        {
            string path=PathFor(slot);
            SaveData snapshot=SaveRules.Copy(data);
            snapshot.savedUtc=DateTime.UtcNow.ToString("O");
            string text=SaveCodec.Encode(snapshot);
            Directory.CreateDirectory(folder);
            string temp=path+".tmp";
            try
            {
                File.WriteAllText(temp,text);
                if(File.Exists(path))
                    File.Replace(temp,path,null);
                else
                    File.Move(temp,path);
            }
            finally
            {
                if(File.Exists(temp))
                {
                    try { File.Delete(temp); }
                    catch { /* Не скрываем исходную ошибку сохранения. */ }
                }
            }
        }
        public void Delete(int slot)
        { string path=PathFor(slot); if(File.Exists(path)) File.Delete(path); }
    }
}
