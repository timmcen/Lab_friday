using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
namespace TrainingTrack8
{
    public sealed class RunPanel : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        [SerializeField] private SceneRouter router;
        private GameSession session;
        private BurstPool effects;
        private RectTransform main,hud,pause,options,confirm;
        private Text selected,records,status,count,timer,poolText,volumeText,effectText,question;
        private Button startOne,startTwo,save,load,newGame,delete,pauseButton;
        private Slider volume;
        private Image bar;
        private int selectedSlot;
        private bool refreshing;
        private float nextRefresh;
        private string page="main",slotInfo="";
        private Action confirmed;
        private void Awake()
        {
            session=GameSession.Instance;effects=gameObject.AddComponent<BurstPool>();
            Transform canvas=CanvasFactory.Create(transform);
            main=CanvasFactory.Panel(canvas,"Main",new Vector2(.18f,.14f),new Vector2(.82f,.97f));
            CanvasFactory.Label(main,"Учебная трасса. Прогресс и настройки",34);
            selected=CanvasFactory.Label(main,"",30);
            var row=new GameObject("Slots",typeof(RectTransform),typeof(HorizontalLayoutGroup),typeof(LayoutElement));row.transform.SetParent(main,false);
            row.GetComponent<LayoutElement>().preferredHeight=34;var layout=row.GetComponent<HorizontalLayoutGroup>();layout.spacing=8;
            layout.childControlWidth=true;layout.childForceExpandWidth=true;
            for(int i=0;i<SaveRules.SlotCount;i++)
            { int slot=i;CanvasFactory.Button(row.transform,"Слот "+(i+1),()=>Select(slot)); }
            records=CanvasFactory.Label(main,"",60);
            load=CanvasFactory.Button(main,"Загрузить выбранный слот",Load);
            newGame=CanvasFactory.Button(main,"Новая игра в выбранном слоте",NewGame);
            save=CanvasFactory.Button(main,"Сохранить активный слот",Save);
            startOne=CanvasFactory.Button(main,"Начать уровень 1",()=>Go("Track01"));
            startTwo=CanvasFactory.Button(main,"Начать уровень 2",()=>Go("Track02"));
            CanvasFactory.Button(main,"Настройки",()=>Show("options"));
            delete=CanvasFactory.Button(main,"Удалить выбранный слот",Delete);
            CanvasFactory.Button(main,"Выход",Quit);

            hud=CanvasFactory.Panel(canvas,"Hud",new Vector2(.015f,.59f),new Vector2(.49f,.98f));
            count=CanvasFactory.Label(hud,"Предметы: 0 / 3");bar=CanvasFactory.Bar(hud);
            timer=CanvasFactory.Label(hud,"Время: 0.0 с");poolText=CanvasFactory.Label(hud,"",50);
            pauseButton=CanvasFactory.Button(hud,"Пауза / Esc",TogglePause);
            pause=CanvasFactory.Panel(canvas,"Pause",new Vector2(.25f,.17f),new Vector2(.75f,.88f));
            CanvasFactory.Label(pause,"Пауза и завершение",38);
            CanvasFactory.Button(pause,"Продолжить",Resume);
            CanvasFactory.Button(pause,"Сохранить прогресс",Save);
            CanvasFactory.Button(pause,"Настройки",()=>Show("options"));
            CanvasFactory.Button(pause,"Новая попытка",()=>Go(SceneManager.GetActiveScene().name));
            CanvasFactory.Button(pause,"Уровень 2",()=>Go("Track02"));
            CanvasFactory.Button(pause,"В меню",()=>Go("Menu"));
            CanvasFactory.Button(pause,"Сравнить: пул",()=>Demo(true));
            CanvasFactory.Button(pause,"Сравнить: создание и удаление",()=>Demo(false));

            options=CanvasFactory.Panel(canvas,"Options",new Vector2(.25f,.25f),new Vector2(.75f,.82f));
            CanvasFactory.Label(options,"Настройки активной игры",40);volumeText=CanvasFactory.Label(options,"Громкость сигнала");
            volume=CanvasFactory.Slider(options,v=>ChangeOptions(v,session.Data!=null&&session.Data.effects));
            effectText=CanvasFactory.Label(options,"");
            CanvasFactory.Button(options,"Включить / выключить эффекты",()=>{if(session.Data!=null)ChangeOptions(session.Data.volume,!session.Data.effects);});
            CanvasFactory.Button(options,"Сохранить настройки",Save);
            CanvasFactory.Button(options,"Назад",()=>Show(level==null?"main":"pause"));

            confirm=CanvasFactory.Panel(canvas,"Confirm",new Vector2(.20f,.30f),new Vector2(.80f,.74f));
            question=CanvasFactory.Label(confirm,"",150);
            CanvasFactory.Button(confirm,"Да",()=>{Action a=confirmed;confirmed=null;Show("main");Safe(a);RefreshSlot();});
            CanvasFactory.Button(confirm,"Нет",()=>{confirmed=null;Show("main");});
            var footer=CanvasFactory.Panel(canvas,"Status",new Vector2(.015f,.01f),new Vector2(.985f,.12f));
            status=CanvasFactory.Label(footer,"",58);status.fontSize=17;
            selectedSlot=session.ActiveSlot<0?0:session.ActiveSlot;
            page=level==null?"main":"hud";
        }
        private void OnEnable()
        { session.Changed+=Refresh;effects.Changed+=Refresh;if(level!=null)level.Changed+=LevelChanged; }
        private void OnDisable()
        { if(session!=null)session.Changed-=Refresh;if(effects!=null)effects.Changed-=Refresh;if(level!=null)level.Changed-=LevelChanged; }
        private void Start() { RefreshSlot();Show(page); }
        private void LevelChanged()
        {
            if(level==null)return;session.Say(level.Status);
            if(level.State!=null&&level.State.Finished&&!effects.DemoBusy)Show("pause");
        }
        private void Safe(Action action)
        { try {action?.Invoke();}catch(Exception ex){session.Say("Не выполнено: "+ex.Message);Debug.LogWarning(ex.Message);}Refresh(); }
        private void Ask(string text,Action action) {question.text=text;confirmed=action;Show("confirm");}
        private void Select(int slot) {selectedSlot=slot;RefreshSlot();Refresh();}
        private void RefreshSlot()
        {
            if(level!=null)return;
            try
            {
                SaveData d=session.Store.Load(selectedSlot);
                slotInfo=d==null?"Слот пуст.":"Рекорды: "+Best(d.bestTimes[0])+" / "+Best(d.bestTimes[1])+"\nЗаписан: "+(string.IsNullOrEmpty(d.savedUtc)?"дата не задана":d.savedUtc);
            }catch(Exception ex){slotInfo="Слот не прочитан: "+ex.Message;}
        }
        private static string Best(float x){return x==0?"нет":x.ToString("F2")+" с";}
        private void NewGame(){Ask("Создать новую игру? Несохранённые изменения текущей игры будут отброшены. Старая копия выбранного слота останется до сохранения.",()=>session.NewGame(selectedSlot));}
        private void Load()
        {if(session.Dirty)Ask("Отбросить несохранённые изменения и загрузить выбранный слот?",()=>session.LoadSlot(selectedSlot));else Safe(()=>session.LoadSlot(selectedSlot));}
        private void Delete(){Ask("Удалить только слот "+(selectedSlot+1)+"? Это действие нельзя отменить.",()=>session.DeleteSlot(selectedSlot));}
        private void Save(){Safe(session.SaveCurrent);RefreshSlot();Refresh();}
        private void Quit()
        {Action action=()=>{session.SetPaused(false);Application.Quit();};if(session.Dirty)Ask("Выйти без сохранения?",action);else action();}
        private void ChangeOptions(float v,bool enabled)
        {if(!refreshing&&session.Data!=null)Safe(()=>session.ChangeOptions(v,enabled));}
        private void Show(string name)
        {
            page=name;main.gameObject.SetActive(name=="main");hud.gameObject.SetActive(level!=null&&name!="confirm");
            pause.gameObject.SetActive(name=="pause");options.gameObject.SetActive(name=="options");confirm.gameObject.SetActive(name=="confirm");Refresh();
        }
        private void TogglePause()
        {
            if(level==null||router.Busy||effects.DemoBusy)return;
            Safe(()=>session.SetPaused(!session.Paused));Show(session.Paused?"pause":"hud");
        }
        private void Resume(){Safe(()=>session.SetPaused(false));Show("hud");}
        private void Go(string scene)
        {if(router==null||effects.DemoBusy)return;Safe(()=>{if(!router.Request(scene))session.Say(router.Status);});}
        private void Demo(bool pooled)
        {
            if(level==null||level.State==null||!level.State.Finished){session.Say("Сначала завершите попытку.");return;}
            if(effects.DemoBusy)return;Safe(()=>session.SetPaused(false));Show("hud");Safe(()=>effects.StartComparison(pooled));
        }
        private void Refresh()
        {
            if(status==null||refreshing)return;refreshing=true;
            try
            {
                bool busy=router!=null&&router.Busy;bool data=session.Data!=null;
                selected.text="Выбран слот "+(selectedSlot+1)+". Активный: "+(session.ActiveSlot<0?"нет":(session.ActiveSlot+1).ToString());
                records.text=slotInfo;startOne.interactable=data&&!busy;startTwo.interactable=data&&session.Data.unlocked>=2&&!busy;
                save.interactable=data&&!busy;load.interactable=!busy;newGame.interactable=!busy;delete.interactable=!busy;
                volume.interactable=data&&!busy;
                if(data){volume.SetValueWithoutNotify(session.Data.volume);volumeText.text="Громкость сигнала: "+Mathf.RoundToInt(session.Data.volume*100)+"%";effectText.text="Эффекты: "+(session.Data.effects?"включены":"выключены");}
                if(level!=null&&level.State!=null)
                {
                    count.text="Предметы: "+level.State.Collected+" / "+level.State.Required+". Контакты: "+level.State.Hits;
                    bar.rectTransform.anchorMax=new Vector2((float)level.State.Collected/level.State.Required,1f);
                }
                poolText.text="Эффекты: создано "+effects.Created+", активно "+effects.Active+", свободно "+effects.Inactive;
                pauseButton.interactable=!busy&&!effects.DemoBusy;
                status.text=(busy?router.Status:session.Status)+(session.Dirty?" Есть несохранённые изменения.":"");
            }finally{refreshing=false;}
        }
        private void Update()
        {
            Keyboard keys=Keyboard.current;
            if(keys!=null&&keys.escapeKey.wasPressedThisFrame&&page!="confirm")TogglePause();
            if(level==null||level.State==null||Time.unscaledTime<nextRefresh)return;
            nextRefresh=Time.unscaledTime+0.1f; // Десять обновлений надписи в секунду.
            timer.text="Время: "+level.State.Seconds.ToString("F1")+" с. Скорость: "+level.Pilot.HorizontalSpeed.ToString("F1");
            if(router.Busy)status.text="Загрузка: "+Mathf.RoundToInt(router.Progress*100)+"%";
        }
    }
}
