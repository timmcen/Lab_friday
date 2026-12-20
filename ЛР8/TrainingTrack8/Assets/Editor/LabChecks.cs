
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
namespace TrainingTrack8.EditorTools
{
 public static class LabChecks
 {
    private static int passed,failed;
    private static void Assert(bool ok){if(!ok)throw new Exception("Неверный результат.");}
    private static void Reject(Action action){bool rejected=false;try{action();}catch{rejected=true;}Assert(rejected);}
    private static void Check(string name,Action action){try{action();passed++;Debug.Log("OK: "+name);}catch(Exception e){failed++;Debug.LogError("FAIL: "+name+": "+e.Message);}}
    [MenuItem("Практикум/ЛР 8/Проверить сохранения")]
    public static void Run()
    {
        passed=failed=0;
        string folder=Path.Combine(Path.GetTempPath(),"SSRIP8Checks_"+Guid.NewGuid().ToString("N"));
        var store=new SlotStore(folder,.7f);
        try {
                Check("Новая игра",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Validate(d);Assert(d.unlocked==1&&d.bestTimes.Length==2);});
                Check("Нулевые рекорды",()=>{SaveRules.Validate(SaveRules.NewGame(.7f));});
                Check("Громкость ноль",()=>{SaveRules.Validate(SaveRules.NewGame(0));});
                Check("Громкость один",()=>{SaveRules.Validate(SaveRules.NewGame(1));});
                Check("Null",()=>{Reject(()=>SaveRules.Validate(null));});
                Check("Версия",()=>{var d=SaveRules.NewGame(.7f);d.version=99;Reject(()=>SaveRules.Validate(d));});
                Check("Отрицательное время",()=>{var d=SaveRules.NewGame(.7f);d.bestTimes[0]=-1;Reject(()=>SaveRules.Validate(d));});
                Check("Не число",()=>{var d=SaveRules.NewGame(.7f);d.bestTimes[0]=float.NaN;Reject(()=>SaveRules.Validate(d));});
                Check("Бесконечность",()=>{var d=SaveRules.NewGame(.7f);d.bestTimes[0]=float.PositiveInfinity;Reject(()=>SaveRules.Validate(d));});
                Check("Нет массива",()=>{var d=SaveRules.NewGame(.7f);d.bestTimes=null;Reject(()=>SaveRules.Validate(d));});
                Check("Один рекорд",()=>{var d=SaveRules.NewGame(.7f);d.bestTimes=new float[1];Reject(()=>SaveRules.Validate(d));});
                Check("Закрыт первый",()=>{var d=SaveRules.NewGame(.7f);d.unlocked=0;Reject(()=>SaveRules.Validate(d));});
                Check("Нет третьего",()=>{var d=SaveRules.NewGame(.7f);d.unlocked=3;Reject(()=>SaveRules.Validate(d));});
                Check("Громкость меньше нуля",()=>{var d=SaveRules.NewGame(.7f);d.volume=-.1f;Reject(()=>SaveRules.Validate(d));});
                Check("Громкость больше одного",()=>{var d=SaveRules.NewGame(.7f);d.volume=1.1f;Reject(()=>SaveRules.Validate(d));});
                Check("Число финишей",()=>{var d=SaveRules.NewGame(.7f);d.totalFinishes=-1;Reject(()=>SaveRules.Validate(d));});
                Check("Независимая копия",()=>{var d=SaveRules.NewGame(.7f);var x=SaveRules.Copy(d);x.bestTimes[0]=10;Assert(d.bestTimes[0]==0);});
                Check("Первый финиш",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Record(d,1,18.5f);Assert(d.bestTimes[0]==18.5f&&d.unlocked==2&&d.totalFinishes==1);});
                Check("Медленнее не ухудшает",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Record(d,1,18.5f);SaveRules.Record(d,1,20);Assert(d.bestTimes[0]==18.5f&&d.totalFinishes==2);});
                Check("Быстрее улучшает",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Record(d,1,20);SaveRules.Record(d,1,18.5f);Assert(d.bestTimes[0]==18.5f);});
                Check("Второй не открывает третий",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Record(d,1,20);SaveRules.Record(d,2,24);Assert(d.unlocked==2);});
                Check("Закрытый уровень",()=>{var d=SaveRules.NewGame(.7f);Reject(()=>SaveRules.Record(d,2,20));Assert(d.totalFinishes==0);});
                Check("Нулевое время финиша",()=>{Reject(()=>SaveRules.Record(SaveRules.NewGame(.7f),1,0));});
                Check("Миграция",()=>{var d=SaveCodec.MigrateV1(new SaveV1{version=1,unlocked=2,bestLevel1=18.5f,bestLevel2=0},.7f);Assert(d.version==2&&d.bestTimes[0]==18.5f&&d.volume==.7f&&d.effects&&d.totalFinishes==0);});
                Check("Неверная старая запись",()=>{Reject(()=>SaveCodec.MigrateV1(new SaveV1{version=1,unlocked=2,bestLevel1=-1},.7f));});
                Check("Чтение старой версии",()=>{var d=SaveCodec.Decode(@"{""version"":1,""unlocked"":2,""bestLevel1"":18.5,""bestLevel2"":0}",.7f);Assert(d.version==2);});
                Check("Круговое преобразование",()=>{var d=SaveRules.NewGame(.7f);var x=SaveCodec.Decode(SaveCodec.Encode(d),.7f);Assert(x.bestTimes.Length==2&&x.volume==.7f);});
                Check("Повреждённый текст",()=>{Reject(()=>SaveCodec.Decode("{",.7f));});
                Check("Пустой объект",()=>{Reject(()=>SaveCodec.Decode("{}",.7f));});
                Check("Будущая версия",()=>{Reject(()=>SaveCodec.Decode(@"{""version"":99}",.7f));});
                Check("Отсутствующий слот",()=>{Assert(store.Load(0)==null);});
                Check("Индекс минус один",()=>{Reject(()=>store.Load(-1));});
                Check("Индекс за границей",()=>{Reject(()=>store.Load(3));});
                Check("Запись и чтение",()=>{store.Save(0,SaveRules.NewGame(.7f));var d=store.Load(0);Assert(d.unlocked==1&&!string.IsNullOrEmpty(d.savedUtc));});
                Check("Три независимых слота",()=>{var d=SaveRules.NewGame(.7f);SaveRules.Record(d,1,18.5f);store.Save(1,d);store.Save(2,SaveRules.NewGame(.2f));Assert(store.Load(0).unlocked==1&&store.Load(1).unlocked==2&&store.Load(2).volume==.2f);});
                Check("Неверная запись сохраняет прежнюю",()=>{string before=File.ReadAllText(store.PathFor(1));var d=SaveRules.NewGame(.7f);d.bestTimes[0]=-1;Reject(()=>store.Save(1,d));Assert(before==File.ReadAllText(store.PathFor(1)));});
                Check("Ошибка записи сохраняет прежнюю",()=>{string path=store.PathFor(1);string before=File.ReadAllText(path);Directory.CreateDirectory(path+".tmp");Reject(()=>store.Save(1,SaveRules.NewGame(.7f)));Assert(before==File.ReadAllText(path));Directory.Delete(path+".tmp");});
                Check("Повторная запись",()=>{store.Save(0,SaveRules.NewGame(.5f));Assert(store.Load(0).volume==.5f);});
                Check("Удаление одного",()=>{store.Delete(1);Assert(!store.Exists(1)&&store.Exists(0)&&store.Exists(2));});
                Check("Повторное удаление",()=>{store.Delete(1);});
                Check("Нет временной копии",()=>{Assert(!File.Exists(store.PathFor(0)+".tmp"));});
        } finally {if(Directory.Exists(folder))Directory.Delete(folder,true);Debug.Log("Проверки: успешно "+passed+", ошибок "+failed);}
    }
    [MenuItem("Практикум/ЛР 8/Открыть папку сохранений")]
    public static void OpenSaves(){string p=Path.Combine(Application.persistentDataPath,"Slots");Directory.CreateDirectory(p);EditorUtility.RevealInFinder(p);}
    [MenuItem("Практикум/ЛР 8/Поместить учебную копию в слот 3")]
    public static void InstallSample()
    {
        if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("Подготовка","Сначала остановите Play.","Хорошо");return;}
        string root=Directory.GetParent(Application.dataPath).FullName;
        string input=EditorUtility.OpenFilePanel("Выберите учебную копию",Path.Combine(root,"Данные"),"json");
        if(string.IsNullOrEmpty(input))return;
        if(!EditorUtility.DisplayDialog("Слот 3","Заменить только слот 3 выбранной учебной копией?","Заменить","Отмена"))return;
        string folder=Path.Combine(Application.persistentDataPath,"Slots");Directory.CreateDirectory(folder);
        File.Copy(input,Path.Combine(folder,"slot_3.json"),true);
        Debug.Log("Учебная копия помещена в слот 3. Запустите Menu и загрузите его.");
    }
    [MenuItem("Практикум/ЛР 8/Собрать для Windows")]
    public static void BuildWindows()
    {
        string folder=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Builds/Windows");Directory.CreateDirectory(folder);
        var options=new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Menu.unity","Assets/Scenes/Track01.unity","Assets/Scenes/Track02.unity"},
            locationPathName=Path.Combine(folder,"TrainingTrack.exe"),target=BuildTarget.StandaloneWindows64,options=BuildOptions.None};
        BuildReport report=BuildPipeline.BuildPlayer(options);
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Сборка не завершена успешно.");
        Debug.Log("Обычная сборка готова: "+folder);
    }
 }
}
