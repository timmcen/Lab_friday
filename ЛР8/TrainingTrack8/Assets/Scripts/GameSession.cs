using System;
using System.IO;
using UnityEngine;
namespace TrainingTrack8
{
    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }
        public TrackSettings Settings { get; private set; }
        public SlotStore Store { get; private set; }
        public SaveData Data { get; private set; }
        public int ActiveSlot { get; private set; }=-1;
        public bool Dirty { get; private set; }
        public bool Paused { get; private set; }
        public string Status { get; private set; }="Выберите слот и создайте или загрузите игру.";
        public event Action Changed;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { Instance=null; Time.timeScale=1f; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        { if(Instance==null) new GameObject("GameSession").AddComponent<GameSession>(); }
        private void Awake()
        {
            if(Instance!=null && Instance!=this) { Destroy(gameObject); return; }
            Instance=this; DontDestroyOnLoad(gameObject);
            Settings=Resources.Load<TrackSettings>("TrackSettings");
            if(Settings==null || !Settings.IsValid()) throw new InvalidOperationException("Проверьте TrackSettings.");
            Store=new SlotStore(Path.Combine(Application.persistentDataPath,"Slots"),Settings.initialVolume);
            AudioListener.volume=Settings.initialVolume;
        }
        public void Say(string text) { Status=text; Changed?.Invoke(); }
        public void NewGame(int slot)
        {
            SaveRules.CheckSlot(slot); Data=SaveRules.NewGame(Settings.initialVolume);
            ActiveSlot=slot; Dirty=true; ApplyOptions();
            Say("Новая игра создана в памяти. Сохраните активный слот.");
        }
        public bool LoadSlot(int slot)
        {
            SaveData candidate=Store.Load(slot);
            if(candidate==null) { Say("Слот пуст. Выберите новую игру."); return false; }
            Data=candidate; ActiveSlot=slot; Dirty=false; ApplyOptions();
            Say("Слот "+(slot+1)+" загружен. Уровень начнётся у старта."); return true;
        }
        public void SaveCurrent()
        {
            if(Data==null || ActiveSlot<0) throw new InvalidOperationException("Сначала создайте игру.");
            Store.Save(ActiveSlot,Data); Dirty=false; Say("Слот "+(ActiveSlot+1)+" сохранён.");
        }
        public void DeleteSlot(int slot)
        {
            Store.Delete(slot);
            if(ActiveSlot==slot) { Data=null; ActiveSlot=-1; Dirty=false; }
            Say("Слот "+(slot+1)+" удалён. Остальные не изменены.");
        }
        public void RecordCompletion(int level,float seconds)
        { if(Data==null) throw new InvalidOperationException("Нет активной игры."); SaveRules.Record(Data,level,seconds); Dirty=true; SaveCurrent(); }
        public void ChangeOptions(float volume,bool effects)
        {
            if(Data==null) throw new InvalidOperationException("Сначала выберите игру.");
            Data.volume=Mathf.Clamp01(volume); Data.effects=effects; Dirty=true; ApplyOptions(); Say("Настройки изменены. Сохраните слот.");
        }
        private void ApplyOptions() { if(Data!=null) AudioListener.volume=Data.volume; }
        public void SetPaused(bool value)
        {
            Paused=value;
            Time.timeScale=value?0f:1f;
            Changed?.Invoke();
        }
        private void OnDestroy() { if(Instance==this) { Time.timeScale=1f; Instance=null; } }
    }
}
