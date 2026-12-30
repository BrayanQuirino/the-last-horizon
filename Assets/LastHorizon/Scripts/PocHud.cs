using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace LastHorizon {
    public sealed class PocHud : MonoBehaviour {
        SimcadeCar car;
        ChaseCamera cameraRig;
        Text speed, details, elapsed, result;
        RectTransform safe;
        Image boostFill;
        float start;
        bool finished;
        static Font font;
        public static void Create(SimcadeCar vehicle, ChaseCamera camera) {
            var es = new GameObject("Touch event system",typeof(EventSystem),typeof(StandaloneInputModule));
            var go = new GameObject("Race HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
            var hud=go.AddComponent<PocHud>(); hud.car=vehicle; hud.cameraRig=camera; hud.Build();
        }
        static RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size) {
            var t=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent,false); t.anchorMin=t.anchorMax=anchor; t.anchoredPosition=pos; t.sizeDelta=size; return t;
        }
        static Text Label(Transform parent,string name,string text,Vector2 anchor,Vector2 pos,Vector2 size,int fontSize,TextAnchor alignment) {
            var t=Rect(name,parent,anchor,pos,size).gameObject.AddComponent<Text>();
            t.font=font; t.text=text; t.fontSize=fontSize; t.alignment=alignment; t.color=Color.white; t.raycastTarget=false;
            return t;
        }
        static Image Panel(Transform parent,string name,Vector2 anchor,Vector2 pos,Vector2 size,Color color) {
            var img=Rect(name,parent,anchor,pos,size).gameObject.AddComponent<Image>(); img.color=color; return img;
        }
        void Build() {
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            safe=new GameObject("Safe area",typeof(RectTransform)).GetComponent<RectTransform>();
            safe.SetParent(transform,false);
            ApplySafeArea();
            var dark=new Color(.04f,.07f,.10f,.76f);
            speed=Label(safe,"Speed","0",new Vector2(.5f,1),new Vector2(0,-48),new Vector2(400,85),77,TextAnchor.MiddleCenter);
            details=Label(safe,"Stats","KM/H   •   GEAR 1",new Vector2(.5f,1),new Vector2(0,-110),new Vector2(520,42),24,TextAnchor.MiddleCenter);
            elapsed=Label(safe,"Progress","",new Vector2(0,1),new Vector2(205,-56),new Vector2(370,90),28,TextAnchor.MiddleLeft);
            result=Label(safe,"Result","",new Vector2(.5f,.5f),new Vector2(0,120),new Vector2(900,180),55,TextAnchor.MiddleCenter);
            var baseWheel=Panel(safe,"Steering wheel",new Vector2(0,0),new Vector2(205,194),new Vector2(285,285),new Color(1,1,1,.78f));
            baseWheel.sprite=WheelSprite();
            var wheel=baseWheel.gameObject.AddComponent<SteeringTouch>(); wheel.car=car;
            Hold("BRAKE",new Vector2(1,0),new Vector2(-305,111),new Vector2(160,174),dark, v=>car.brake=v?1:0);
            Hold("THROTTLE",new Vector2(1,0),new Vector2(-111,151),new Vector2(176,254),dark,v=>car.throttle=v?1:0);
            Hold("N₂O",new Vector2(1,0),new Vector2(-111,344),new Vector2(172,90),new Color(.04f,.36f,.55f,.84f),v=>car.boost=v);
            var bar=Panel(safe,"Boost bar",new Vector2(1,0),new Vector2(-111,403),new Vector2(172,9),dark);
            boostFill=Panel(bar.transform,"Remaining",new Vector2(0,.5f),new Vector2(86,0),new Vector2(172,9),new Color(.24f,.8f,1));
            boostFill.raycastTarget=false;
            Tap("CAM",new Vector2(1,1),new Vector2(-68,-47),new Vector2(118,72),dark,cameraRig.NextView);
            Tap("RESET",new Vector2(1,1),new Vector2(-202,-47),new Vector2(132,72),dark,()=>{car.Recover();});
            Tap("RESTART",new Vector2(.5f,0),new Vector2(0,54),new Vector2(185,68),dark,Restart);
            start=Time.time;
        }
        void ApplySafeArea() {
            Rect r=Screen.safeArea; safe.anchorMin=Vector2.Scale(r.position,new Vector2(1f/Screen.width,1f/Screen.height));
            safe.anchorMax=Vector2.Scale(r.position+r.size,new Vector2(1f/Screen.width,1f/Screen.height));
            safe.offsetMin=safe.offsetMax=Vector2.zero;
        }
        void Hold(string name,Vector2 anchor,Vector2 pos,Vector2 size,Color color,System.Action<bool> change) {
            var img=Panel(safe,name,anchor,pos,size,color);
            Label(img.transform,"Label",name,new Vector2(.5f,.5f),Vector2.zero,size,25,TextAnchor.MiddleCenter);
            img.gameObject.AddComponent<HoldTouch>().change=change;
        }
        void Tap(string name,Vector2 anchor,Vector2 pos,Vector2 size,Color color,System.Action action) {
            var img=Panel(safe,name,anchor,pos,size,color);
            Label(img.transform,"Label",name,new Vector2(.5f,.5f),Vector2.zero,size,22,TextAnchor.MiddleCenter);
            img.gameObject.AddComponent<Button>().onClick.AddListener(()=>action());
        }
        void Restart() {
            car.transform.position=new Vector3(PocWorld.Center(12)+2.3f,.85f,12);
            car.Recover(); car.nitrous=1; car.boost=false; finished=false; result.text=""; start=Time.time;
        }
        void Update() {
            ApplySafeArea();
#if UNITY_EDITOR
            if (Input.GetAxisRaw("Horizontal")!=0) car.steering=Input.GetAxisRaw("Horizontal");
            if (Input.GetKey(KeyCode.W)) car.throttle=1;
            if (Input.GetKeyUp(KeyCode.W)) car.throttle=0;
            if (Input.GetKey(KeyCode.S)) car.brake=1;
            if (Input.GetKeyUp(KeyCode.S)) car.brake=0;
            if (Input.GetKeyUp(KeyCode.A)||Input.GetKeyUp(KeyCode.D)||Input.GetKeyUp(KeyCode.LeftArrow)||Input.GetKeyUp(KeyCode.RightArrow)) car.steering=0;
#endif
            speed.text=Mathf.RoundToInt(car.Speed).ToString();
            details.text="KM/H   •   GEAR "+car.Gear;
            if (!finished && car.transform.position.z>=PocWorld.Length-25) { finished=true; result.text="ROUTE COMPLETE\n"+(Time.time-start).ToString("0.0")+" s"; }
            if (!finished) elapsed.text="PACIFIC COAST\n"+Mathf.Clamp((car.transform.position.z-12)/(PocWorld.Length-37)*100,0,100).ToString("0")+"%  •  "+(Time.time-start).ToString("0.0")+"s";
            boostFill.rectTransform.sizeDelta=new Vector2(car.nitrous*172,9);
            boostFill.rectTransform.anchoredPosition=new Vector2(car.nitrous*86,0);
        }
        static Sprite WheelSprite() {
            const int n=256; var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
            for(int y=0;y<n;y++) for(int x=0;x<n;x++) {
                Vector2 p=new Vector2((x-127.5f)/128,(y-127.5f)/128);
                float r=p.magnitude;
                bool ring=r>.75f&&r<.96f, hub=r<.22f, spokes=(Mathf.Abs(p.y)<.075f&&Mathf.Abs(p.x)<.83f)||(Mathf.Abs(p.x)<.075f&&p.y<0&&p.y>-.83f);
                tex.SetPixel(x,y,ring||hub||spokes?new Color(.14f,.19f,.23f,.95f):Color.clear);
            }
            tex.Apply(); return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f));
        }
    }
    public sealed class HoldTouch : MonoBehaviour, IPointerDownHandler,IPointerUpHandler {
        public System.Action<bool> change;
        int pointer=int.MinValue;
        public void OnPointerDown(PointerEventData e) { if(pointer==int.MinValue){pointer=e.pointerId;change?.Invoke(true);} }
        public void OnPointerUp(PointerEventData e) { if(pointer==e.pointerId){pointer=int.MinValue;change?.Invoke(false);} }
        void OnDisable(){pointer=int.MinValue;change?.Invoke(false);}
        void OnApplicationFocus(bool focus){if(!focus){pointer=int.MinValue;change?.Invoke(false);}}
    }
    public sealed class SteeringTouch : MonoBehaviour, IPointerDownHandler,IDragHandler,IPointerUpHandler {
        public SimcadeCar car;
        int pointer=int.MinValue;
        float previous, accumulated;
        float Angle(PointerEventData e) {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform.parent,e.position,e.pressEventCamera,out var p);
            p -= ((RectTransform)transform).anchoredPosition + new Vector2(((RectTransform)transform.parent).rect.xMin, ((RectTransform)transform.parent).rect.yMin);
            return Mathf.Atan2(p.x,p.y)*Mathf.Rad2Deg;
        }
        public void OnPointerDown(PointerEventData e){if(pointer!=int.MinValue)return;pointer=e.pointerId;previous=Angle(e);accumulated=0;}
        public void OnDrag(PointerEventData e){if(pointer!=e.pointerId)return;float a=Angle(e);accumulated=Mathf.Clamp(accumulated+Mathf.DeltaAngle(previous,a),-95,95);previous=a;car.steering=accumulated/95;transform.localRotation=Quaternion.Euler(0,0,-accumulated);}
        public void OnPointerUp(PointerEventData e){if(pointer==e.pointerId)Release();}
        void Release(){pointer=int.MinValue;accumulated=0;car.steering=0;transform.localRotation=Quaternion.identity;}
        void OnApplicationFocus(bool focus){if(!focus&&car)Release();}
        void OnDisable(){if(car)Release();}
    }
}
