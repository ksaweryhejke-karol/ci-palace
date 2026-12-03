using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jingyu
{
    internal static class ValleyCanvas
    {
        public static readonly Color Ink = Hex("183E3B"), Dark = Hex("123735"), Pine = Hex("24554F");
        public static readonly Color Parchment = Hex("F7F1E2"), White = Hex("FFFDF4"), Gold = Hex("E8B96E");
        public static readonly Color Muted = Hex("4F6661"), Border = Hex("C9C4B0"), Red = Hex("AC4937");
        static Font body, display, han;
        static Sprite round;
        public static Color Hex(string hex) { ColorUtility.TryParseHtmlString("#" + hex, out var c); return c; }
        public static void Load()
        {
            body = Resources.Load<Font>("Jingyu/Type/ValleySans");
            display = Resources.Load<Font>("Jingyu/Type/ValleySerif");
            han = Resources.Load<Font>("Jingyu/Type/ValleyHan");
        }
        public static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent,false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0,1);
            r.anchoredPosition = new Vector2(x,-y); r.sizeDelta = new Vector2(w,h); return r;
        }
        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        }
        public static void Clear(RectTransform r)
        {
            for (int i=r.childCount-1; i>=0; i--) {
                var obj=r.GetChild(i).gameObject; obj.SetActive(false); UnityEngine.Object.Destroy(obj);
            }
        }
        static Sprite Rounded()
        {
            if(round) return round;
            const int s=32; const float radius=9;
            var t=new Texture2D(s,s,TextureFormat.RGBA32,false) { wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
            for(int y=0;y<s;y++) for(int x=0;x<s;x++) {
                float dx=Mathf.Max(radius-x-.5f, x+.5f-(s-radius),0);
                float dy=Mathf.Max(radius-y-.5f, y+.5f-(s-radius),0);
                t.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(radius+.5f-Mathf.Sqrt(dx*dx+dy*dy))));
            }
            t.Apply(); round=Sprite.Create(t,new Rect(0,0,s,s),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(10,10,10,10));
            return round;
        }
        public static Image Fill(RectTransform r,Color color,bool rounded=false)
        {
            var im=r.gameObject.AddComponent<Image>(); im.color=color; im.raycastTarget=false;
            if(rounded){im.sprite=Rounded();im.type=Image.Type.Sliced;} return im;
        }
        public static RectTransform Panel(Transform p,string name,float x,float y,float w,float h,Color c,bool rounded=false)
        { var r=Box(p,name,x,y,w,h);Fill(r,c,rounded);return r; }
        public static Text Type(Transform p,string s,float x,float y,float w,float h,int size,Color c,TextAnchor align=TextAnchor.MiddleLeft,bool serif=false,bool bold=false)
        {
            var r=Box(p,"Text",x,y,w,h); var t=r.gameObject.AddComponent<Text>();
            bool cjk=false; foreach(char ch in s) if(ch>=0x3000 && ch<=0x9fff){cjk=true;break;}
            t.font=(cjk?han:(serif?display:body)) ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize=size; t.color=c; t.alignment=align; t.text=s; t.supportRichText=false;
            t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal; t.raycastTarget=false;
            t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Overflow;
            t.lineSpacing=.98f; return t;
        }
        public static Button Click(RectTransform r,System.Action action)
        {
            var im=r.GetComponent<Image>(); if(!im)im=Fill(r,new Color(1,1,1,0));
            im.raycastTarget=true; var b=r.gameObject.AddComponent<Button>(); b.targetGraphic=im;
            var colors=b.colors;colors.highlightedColor=new Color(.94f,.95f,.89f); colors.pressedColor=new Color(.83f,.84f,.72f);
            colors.selectedColor=Color.white;colors.disabledColor=new Color(.87f,.88f,.86f,1);
            colors.fadeDuration=.08f; b.colors=colors;b.onClick.AddListener(()=>action());r.gameObject.AddComponent<ValleyFocus>();return b;
        }
        public static void Picture(RectTransform p,string id,float x,float y,float w,float h,float fy=.5f,float fx=.5f)
        {
            var tex=Resources.Load<Texture2D>("Jingyu/Art/"+id); if(!tex)return;
            var r=Box(p,"Painting • "+id,x,y,w,h);var image=r.gameObject.AddComponent<RawImage>();
            image.texture=tex;image.raycastTarget=false;
            float a=(float)tex.width/tex.height, target=w/h;
            float u=Mathf.Min(1,target/a),v=Mathf.Min(1,a/target);
            image.uvRect=new Rect((1-u)*fx,(1-v)*fy,u,v);
        }
        public static void Veil(RectTransform p,float x,float y,float w,float h,Color a,Color b)
        {
            var g=Box(p,"Ink wash",x,y,w,h).gameObject.AddComponent<ValleyWash>();
            g.left=a;g.right=b;g.raycastTarget=false;
        }
        public static Color Alpha(Color c,float a){c.a=a;return c;}
        public static void Icon(Transform p,string kind,Color color,float x,float y,float size)
        {
            var r=Box(p,"Mark • "+kind,x,y,size,size);
            if(ValleyMark.Known(kind)){
                var g=r.gameObject.AddComponent<ValleyMark>();g.symbol=kind;g.color=color;g.raycastTarget=false;
            }else ValleyTheatre.Icon(r,kind,color);
        }
    }

    internal sealed class ValleyStoneLanding : MonoBehaviour
    {
        RectTransform tile;
        Vector2 rest;
        float start;
        void Start(){tile=(RectTransform)transform;rest=tile.anchoredPosition;start=Time.unscaledTime;tile.anchoredPosition=rest+Vector2.down*10;}
        void Update(){
            float t=Mathf.Clamp01((Time.unscaledTime-start)/.22f);
            tile.anchoredPosition=rest+Vector2.down*(10f*(1-t)*(1-t));
            if(t>=1)Destroy(this);
        }
    }

    internal sealed class ValleyFocus : MonoBehaviour,ISelectHandler,IDeselectHandler,IPointerDownHandler
    {
        RectTransform border;
        public void OnSelect(BaseEventData data)
        {
            if(data is PointerEventData)return;
            if(!border){
                var r=(RectTransform)transform;
                border=ValleyCanvas.Box(r,"Keyboard focus",3,3,r.rect.width-6,r.rect.height-6);
                var edge=ValleyCanvas.Hex("BF713F");float w=border.rect.width,h=border.rect.height;
                ValleyCanvas.Panel(border,"Top",0,0,w,3,edge);ValleyCanvas.Panel(border,"Foot",0,h-3,w,3,edge);
                ValleyCanvas.Panel(border,"Left",0,0,3,h,edge);ValleyCanvas.Panel(border,"Right",w-3,0,3,h,edge);
            }
            border.gameObject.SetActive(true);
        }
        public void OnDeselect(BaseEventData data){if(border)border.gameObject.SetActive(false);}
        public void OnPointerDown(PointerEventData data){if(border)border.gameObject.SetActive(false);}
    }

    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class ValleyWash : MaskableGraphic
    {
        internal Color left,right;
        protected override void OnPopulateMesh(VertexHelper v)
        {
            v.Clear(); var r=rectTransform.rect;
            v.AddVert(new Vector2(r.xMin,r.yMin),left,Vector2.zero); v.AddVert(new Vector2(r.xMin,r.yMax),left,Vector2.zero);
            v.AddVert(new Vector2(r.xMax,r.yMax),right,Vector2.zero); v.AddVert(new Vector2(r.xMax,r.yMin),right,Vector2.zero);
            v.AddTriangle(0,1,2);v.AddTriangle(0,2,3);
        }
    }
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class ValleyMark : MaskableGraphic
    {
        internal string symbol;
        internal static bool Known(string s)=>s=="seal"||s=="forward"||s=="back"||s=="gear"||s=="route"||s=="echo"||s=="duo"||s=="bell"||s=="check"||s=="quiet"||s=="lock"||s=="close"||s=="spark"||s=="single"||s=="movement"||s=="thing"||s=="place"||s=="hand";
        VertexHelper vh;
        Vector2 At(float x,float y){var r=rectTransform.rect;return new Vector2(r.xMin+r.width*x/32,r.yMax-r.height*y/32);}
        void Stroke(float x,float y,float u,float v,float width=1.6f)
        {
            Vector2 a=At(x,y), b=At(u,v),d=b-a,n=new Vector2(-d.y,d.x).normalized*width*rectTransform.rect.width/64;
            int k=vh.currentVertCount;vh.AddVert(a+n,color,Vector2.zero);vh.AddVert(b+n,color,Vector2.zero);vh.AddVert(b-n,color,Vector2.zero);vh.AddVert(a-n,color,Vector2.zero);
            vh.AddTriangle(k,k+1,k+2);vh.AddTriangle(k,k+2,k+3);
        }
        void Path(params float[] pts){for(int i=2;i<pts.Length;i+=2) Stroke(pts[i-2],pts[i-1],pts[i],pts[i+1]);}
        void Arc(float x,float y,float r,float a=0,float b=360)
        {
            const int count=25;for(int i=0;i<count;i++){float t=Mathf.Lerp(a,b,i/(float)count)*Mathf.Deg2Rad,u=Mathf.Lerp(a,b,(i+1)/(float)count)*Mathf.Deg2Rad;
                Stroke(x+r*Mathf.Cos(t),y+r*Mathf.Sin(t),x+r*Mathf.Cos(u),y+r*Mathf.Sin(u));}
        }
        protected override void OnPopulateMesh(VertexHelper v)
        {
            vh=v;vh.Clear();
            switch(symbol){
            case "seal": Arc(16,16,14);Path(5,21,12,12,17,19,21,15,28,21);Arc(20,9,2);Path(9,24,23,24);break;
            case "forward": Path(4,16,26,16,18,8);Stroke(26,16,18,24);break;
            case "back": Path(27,16,5,16,13,8);Stroke(5,16,13,24);break;
            case "close":Path(7,7,25,25);Path(25,7,7,25);break;
            case "gear": for(int i=0;i<3;i++){float y=7+9*i,x=i==1?21:11;Stroke(3,y,x-3,y);Arc(x,y,3);Stroke(x+3,y,29,y);}break;
            case "route":Path(3,8,11,5,21,8,29,5,29,24,21,27,11,24,3,27,3,8);Path(11,5,11,24);Path(21,8,21,27);break;
            case "echo":Path(3,13,9,13,16,7,16,25,9,19,3,19,3,13);Arc(14,16,9,-51,51);Arc(14,16,14,-49,49);break;
            case "thing":Path(6,11,16,6,26,11,26,22,16,27,6,22,6,11,16,16,26,11);Stroke(16,16,16,27);break;
            case "place":Arc(16,12,6);Path(9,17,16,26,23,17);Path(5,27,11,29,25,28);break;
            case "movement":Path(4,23,8,19,12,20,16,14,20,14,25,7);Path(18,7,26,6,26,14);break;
            case "hand":Path(8,19,6,16,4,16,4,19,9,26,13,28,21,28,25,24,26,17,24,16,22,17,21,13,19,13,17,15,16,10,14,10,13,12,12,5,10,4,9,6,10,20);break;
            case "single":Arc(16,9,4);Arc(16,25,9,185,355);Stroke(7,25,25,25);break;
            case "duo":Arc(12,10,4);Arc(23,11,3);Arc(12,25,9,185,355);Arc(23,24,6,210,355);break;
            case "bell":Path(8,21,10,17,11,10,14,7,18,7,21,10,22,17,25,21,8,21);Arc(16,22,3,0,180);Stroke(16,4,16,7);break;
            case "check":Path(5,17,13,24,27,8);break;
            case "quiet":Path(4,21,8,18,12,20,16,22,21,19,27,18);Path(5,12,10,10,15,12,19,14,24,12);break;
            case "lock":Path(7,14,25,14,25,27,7,27,7,14);Arc(16,12,6,180,360);Stroke(10,12,10,14);Stroke(22,12,22,14);break;
            case "spark":Path(16,3,19,12,28,16,19,19,16,29,13,19,4,16,13,12,16,3);break;}
        }
    }
}
