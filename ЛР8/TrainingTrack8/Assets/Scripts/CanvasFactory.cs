using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
namespace TrainingTrack8
{
    public static class CanvasFactory
    {
        public static Transform Create(Transform parent)
        {
            var go=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            go.transform.SetParent(parent,false); go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            Configure(go.GetComponent<CanvasScaler>());
            if(Object.FindFirstObjectByType<EventSystem>()==null)
            {
                var events=new GameObject("EventSystem",typeof(EventSystem)); events.transform.SetParent(parent,false);
                events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            }
            return go.transform;
        }
        public static void Configure(CanvasScaler scaler)
        {
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1280f,720f);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight=0.5f;
        }
        public static RectTransform Panel(Transform parent,string name,Vector2 min,Vector2 max)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(VerticalLayoutGroup)); go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=min;rect.anchorMax=max;rect.offsetMin=Vector2.zero;rect.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=new Color(.06f,.09f,.13f,.96f);
            var layout=go.GetComponent<VerticalLayoutGroup>();layout.padding=new RectOffset(16,16,12,12);layout.spacing=6;
            layout.childControlHeight=true;layout.childForceExpandHeight=false;layout.childForceExpandWidth=true;
            return rect;
        }
        public static Text Label(Transform parent,string text,float height=30)
        {
            var go=new GameObject("Text",typeof(RectTransform),typeof(CanvasRenderer),typeof(Text),typeof(LayoutElement));go.transform.SetParent(parent,false);
            var label=go.GetComponent<Text>();label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.fontSize=20;
            label.color=Color.white;label.text=text;label.alignment=TextAnchor.MiddleLeft;label.raycastTarget=false;
            label.horizontalOverflow=HorizontalWrapMode.Wrap;label.verticalOverflow=VerticalWrapMode.Truncate;
            go.GetComponent<LayoutElement>().preferredHeight=height;return label;
        }
        public static Button Button(Transform parent,string text,UnityAction action)
        {
            var go=new GameObject(text,typeof(RectTransform),typeof(Image),typeof(Button),typeof(LayoutElement));go.transform.SetParent(parent,false);
            go.GetComponent<Image>().color=new Color(.24f,.31f,.40f);go.GetComponent<LayoutElement>().preferredHeight=34;
            var button=go.GetComponent<Button>();button.targetGraphic=go.GetComponent<Image>();button.onClick.AddListener(action);
            Text label=Label(go.transform,text);label.alignment=TextAnchor.MiddleCenter;
            label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;
            label.rectTransform.offsetMin=new Vector2(5,0);label.rectTransform.offsetMax=new Vector2(-5,0);return button;
        }
        public static Slider Slider(Transform parent,UnityAction<float> action)
        {
            var go=new GameObject("Volume",typeof(RectTransform),typeof(Image),typeof(Slider),typeof(LayoutElement));go.transform.SetParent(parent,false);
            go.GetComponent<LayoutElement>().preferredHeight=24;go.GetComponent<Image>().color=new Color(.2f,.2f,.2f);
            var h=new GameObject("Handle",typeof(RectTransform),typeof(Image));h.transform.SetParent(go.transform,false);
            var rect=h.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(20,24);
            var slider=go.GetComponent<Slider>();slider.handleRect=rect;slider.targetGraphic=h.GetComponent<Image>();
            slider.minValue=0;slider.maxValue=1;slider.onValueChanged.AddListener(action);return slider;
        }
        public static Image Bar(Transform parent)
        {
            var go=new GameObject("Progress",typeof(RectTransform),typeof(Image),typeof(LayoutElement));go.transform.SetParent(parent,false);
            go.GetComponent<LayoutElement>().preferredHeight=12;go.GetComponent<Image>().color=Color.gray;
            var fill=new GameObject("Fill",typeof(RectTransform),typeof(Image));fill.transform.SetParent(go.transform,false);
            var r=fill.GetComponent<RectTransform>();r.anchorMin=Vector2.zero;r.anchorMax=new Vector2(0,1);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            var image=fill.GetComponent<Image>();image.color=new Color(.25f,.75f,.45f);image.raycastTarget=false;return image;
        }
    }
}
