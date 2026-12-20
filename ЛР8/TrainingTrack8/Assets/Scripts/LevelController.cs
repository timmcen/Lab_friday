using System;
using UnityEngine;
namespace TrainingTrack8
{
 public sealed class LevelController:MonoBehaviour
 {
    [SerializeField]private int levelNumber=1;
    [SerializeField]private PilotMotor pilot;
    [SerializeField]private SceneRouter router;
    public int LevelNumber{get{return levelNumber;}}
    public PilotMotor Pilot{get{return pilot;}}
    public SceneRouter Router{get{return router;}}
    public RunState State{get;private set;}
    public string Status{get;private set;}="Соберите три предмета и достигните финиша.";
    public event Action Changed;
    public bool CanMove{get{return State!=null&&!State.Finished&&router!=null&&!router.Busy
       &&GameSession.Instance!=null&&!GameSession.Instance.Paused&&GameSession.Instance.Data!=null
       &&levelNumber<=GameSession.Instance.Data.unlocked;}}
    private void Awake(){State=new RunState(3);}
    private void OnEnable(){if(pilot!=null)pilot.BarrierHit+=OnBarrierHit;}
    private void OnDisable(){if(pilot!=null)pilot.BarrierHit-=OnBarrierHit;}
    private void Start()
    {
       if(GameSession.Instance.Data==null)Status="Сначала создайте или загрузите игру в меню.";
       else if(levelNumber>GameSession.Instance.Data.unlocked)Status="Этот уровень ещё закрыт.";
       Changed?.Invoke();
    }
    private void Update(){if(CanMove)State.Tick(Time.deltaTime);}
    private void OnBarrierHit(){if(!CanMove)return;State.AddHit();Status="Новый контакт с барьером.";Changed?.Invoke();}
    public bool TryCollect(int id)
    {
       if(!CanMove||!State.Collect(id))return false;
       Status="Собрано: "+State.Collected+" из "+State.Required;Changed?.Invoke();return true;
    }
    public bool TryFinish()
    {
       if(!CanMove)return false;
       if(State.Collected!=State.Required){Status="Сначала соберите все три предмета.";Changed?.Invoke();return false;}
       if(!State.Finish())return false;
       pilot.StopMotion();
       try{GameSession.Instance.RecordCompletion(levelNumber,(float)State.Seconds);Status="Уровень завершён. Результат сохранён.";}
       catch(Exception error){Status="Уровень завершён, но запись не выполнена: "+error.Message;Debug.LogWarning(Status);}
       Changed?.Invoke();return true;
    }
 }
}
