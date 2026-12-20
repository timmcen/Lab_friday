using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace TrainingTrack8
{
 public sealed class SceneRouter:MonoBehaviour
 {
    public bool Busy{get;private set;}
    public float Progress{get;private set;}
    public string Status{get;private set;}="";
    public bool Request(string sceneName)
    {
       if(Busy)return false;
       if(sceneName!="Menu"&&sceneName!="Track01"&&sceneName!="Track02"){Status="Неизвестная сцена.";return false;}
       var data=GameSession.Instance.Data;
       if(sceneName!="Menu"&&data==null){Status="Сначала выберите игру в меню.";return false;}
       if(sceneName=="Track02"&&data.unlocked<2){Status="Второй уровень ещё закрыт.";return false;}
       if(!Application.CanStreamedLevelBeLoaded(sceneName)){Status="Проверьте Scene List: "+sceneName;return false;}
       Busy=true;Progress=0;Status="Открывается "+sceneName;StartCoroutine(LoadRoutine(sceneName));return true;
    }
    private AsyncOperation BeginLoad(string sceneName)
    {
       try{return SceneManager.LoadSceneAsync(sceneName,LoadSceneMode.Single);}
       catch(Exception error){Status="Переход не выполнен: "+error.Message;Debug.LogWarning(Status);return null;}
    }
    private IEnumerator LoadRoutine(string sceneName)
    {
       AsyncOperation operation=BeginLoad(sceneName);
       if(operation==null){Busy=false;yield break;}
       GameSession.Instance.SetPaused(false);
       while(!operation.isDone){Progress=Mathf.Clamp01(operation.progress/0.9f);yield return null;}
       Progress=1;Busy=false;
    }
 }
}
