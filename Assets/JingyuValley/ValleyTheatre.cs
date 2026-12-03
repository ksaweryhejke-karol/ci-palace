using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyIllustration;

namespace Jingyu
{
    /// <summary>A paper-puppet performance laid over the district painting. All poses use the same local stage marks.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed partial class ValleyTheatre : MaskableGraphic
    {
        static readonly Color Ink=Hex(0x293d3d), Coal=Hex(0x333837), Boot=Hex(0x544341), Cream=Hex(0xffe6bf), Peach=Hex(0xe4ab83), Rose=Hex(0xc78266), Light=Hex(0xffdc89), Red=Hex(0xc45948), Coral=Hex(0xea795c), Jade=Hex(0x548980), Pine=Hex(0x355d59), Deep=Hex(0x344953), Blue=Hex(0x56717b), Silk=Hex(0xb7d2bd), Gold=Hex(0xc39958);
        int room=-1, pieces;
        bool quiet, celebrating;
        string[] message = System.Array.Empty<string>(), prepared = System.Array.Empty<string>();
        string glyph;
        Color glyphInk;
        float start, lastFrame;
        static Texture2D brushGrain;
        public override Texture mainTexture => glyph==null && room>=0 ? BrushGrain() : base.mainTexture;

        static Texture2D BrushGrain()
        {
            if(brushGrain)return brushGrain;
            const int size=256;
            brushGrain=new Texture2D(size,size,TextureFormat.RGBA32,true,true){
                name="Gouache on paper",hideFlags=HideFlags.HideAndDontSave,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear
            };
            var colors=new Color32[size*size];
            var random=new System.Random(38104);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                // Unpainted geometry samples the chalk-white swatch in the corner.
                if(x<16 && y<16){colors[y*size+x]=new Color32(255,255,255,255);continue;}
                float fleck=(float)random.NextDouble();
                float tooth=Mathf.PerlinNoise(x*.23f+5.1f,y*.24f+9.7f);
                float wash=Mathf.PerlinNoise(x*.033f+7.6f,y*.046f+4.4f);
                float bristle=Mathf.PerlinNoise((x+y*.3f)*.078f+2.7f,y*.44f+6.9f);
                float pigment=.80f+.13f*wash+.065f*tooth+.075f*bristle;
                if(fleck>.90f) pigment+=.08f;
                else if(fleck<.10f) pigment-=.065f;
                colors[y*size+x]=new Color(pigment+.012f,pigment,pigment-.014f,1);
            }
            brushGrain.SetPixels32(colors);brushGrain.Apply(true,true);return brushGrain;
        }

        public static ValleyTheatre Create(RectTransform parent) => Make(parent,"Living story",null,Color.white);
        public static void Icon(RectTransform parent,string icon, Color ink) => Make(parent,"Drawing • " + icon,icon,ink);
        static ValleyTheatre Make(RectTransform parent,string name,string icon,Color ink)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(ValleyTheatre));
            var t=go.GetComponent<ValleyTheatre>();t.raycastTarget=false;t.glyph=icon;t.glyphInk=ink;
            var r=t.rectTransform;r.SetParent(parent,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;
            return t;
        }
        public void ShowRoom(int district) { room=district; celebrating=false;pieces=0;message=prepared=System.Array.Empty<string>();SetVerticesDirty();SetMaterialDirty(); }
        public void SetSentence(string[] wordIds)
        {
            prepared=wordIds??System.Array.Empty<string>();pieces=0;
            foreach(var id in prepared)if(!string.IsNullOrEmpty(id))pieces++;
            if(room==0||room>=5)celebrating=false;
            SetVerticesDirty();
        }
        bool Chosen(string id)=>System.Array.IndexOf(celebrating?message:prepared,id)>=0;
        public void Celebrate(string[] wordIds){message=wordIds==null?System.Array.Empty<string>():(string[])wordIds.Clone();celebrating=true;start=Time.unscaledTime;SetVerticesDirty();}
        public void SetQuiet(bool reducedMotion){quiet=reducedMotion;SetVerticesDirty();}
        bool Has(string id)=>System.Array.IndexOf(message,id)>=0;
        void Update(){if(glyph!=null||quiet||Time.unscaledTime-lastFrame<1f/24) return;lastFrame=Time.unscaledTime;SetVerticesDirty();}
        static float Ease(float a) { a=Mathf.Clamp01(a);return a*a*(3-2*a); }
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); var r=rectTransform.rect;if(r.width<1||r.height<1) return;
            var g=new ValleyIllustration(vh,Matrix4x4.TRS(new Vector3(r.xMin,r.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            if(glyph!=null){float s=Mathf.Min(r.width,r.height)/64f;g.Push((r.width-s*64)*.5f,(r.height-s*64)*.5f,s,s);DrawGlyph(g,glyph,glyphInk);g.Pop();return;}
            g.LiveStage=room>=0;
            float w=r.width,h=r.height,time=quiet?0:Time.unscaledTime;
            float elapsed=celebrating?(quiet?4:Mathf.Max(0,Time.unscaledTime-start)):0;
            if(!quiet) Motes(g,time,w,h,room<0?14:7);
            if(room<0) return;
            float unit=Mathf.Min(w*.50f/320f,h*.53f/140f);
            // The tea house floor begins below the open garden window.
            float baseline=h*(room==7?.93f:.78f);
            g.Push(w*.728f,baseline,unit,unit);
            if(room==1) Drizzle(g,time);
            if(room==3 && celebrating) EchoLights(g,elapsed,time);
            if(room<5) Platform(g,room,pieces);
            float breath=Mathf.Sin(time*1.35f), swing=Mathf.Sin(time*.95f);
            switch(room)
            {
                case 0:
                    g.Push(113,-1,-.82f,.82f);Keeper(g,breath,0);g.Pop();
                    Crate(g,1,-1);
                    if(celebrating&&Has("dog")&&Has("sleeps")){
                        RestBesideCrate(g,time,elapsed);
                        break;
                    }
                    float jump=celebrating?Ease((elapsed-.24f)/1.50f):0;
                    float apex=Mathf.Sin(jump*Mathf.PI), dogX=Mathf.Lerp(-54,50,jump);
                    Shadow(g,dogX,1,26-apex*10,3-apex,1-apex*.68f);
                    g.Push(dogX,-1-apex*53,1.03f+apex*.10f,1.03f-apex*.08f,-11*Mathf.Sin(2*Mathf.PI*jump));Dog(g,swing,apex);g.Pop();
                    break;
                case 1:
                    g.Push(-42,-1,.91f,.91f);Keeper(g,breath,celebrating?Mathf.Sin(Mathf.PI*Mathf.Clamp01(elapsed/2)):0);g.Pop();
                    Frame(g,54,-2);
                    bool light=celebrating&&Has("lights");bool opened=celebrating&&Has("opens");
                    g.Push(50,-78,1,1,swing*1.5f);Lamp(g,light?Ease(elapsed/1.35f):0);g.Pop();
                    g.Push(87,-2,.75f,.75f,9);Parasol(g,opened?Ease(elapsed/1.5f):0);g.Pop();
                    if(light) Spark(g,50,-73,elapsed);
                    break;
                case 2:
                    float give=celebrating?Ease((elapsed-.10f)/1.25f):0;
                    float girlX=Mathf.Lerp(-48,-24,give);
                    g.Push(girlX,-1,.80f,.80f);Child(g,breath,give);g.Pop();
                    g.Push(57,0,-.89f,.89f);Keeper(g,breath,give*.6f);g.Pop();
                    // The unopened basket still shows both possible gifts. After sharing, the chosen gift reaches Lin's hand.
                    g.Push(-83,-2,.77f,.77f);Basket(g,!(celebrating&&Has("apple")),!(celebrating&&Has("flower")));g.Pop();
                    if(celebrating){float flight=Ease((elapsed-.42f)/1.25f);g.Push(Mathf.Lerp(girlX+19,37,flight),Mathf.Lerp(-38,-51,flight)-12*Mathf.Sin(flight*Mathf.PI),.72f,.72f,-6+flight*11);Gift(g,Has("flower"));g.Pop();}
                    break;
                case 3:
                    TellPicture(g,breath,swing,elapsed,false);
                    break;
                case 4:
                    TellPicture(g,breath,swing,elapsed,true);
                    break;
                case 5: FerryPerformance(g,time,elapsed);break;
                case 6: KitePerformance(g,time,elapsed);break;
                case 7: TeaPerformance(g,time,elapsed);break;
                case 8: ObservatoryPerformance(g,time,elapsed);break;
            }
            g.Pop();
        }
        void TellPicture(ValleyIllustration g,float breath,float swing,float elapsed,bool terrace)
        {
            bool lin=terrace && Has("lin"), imagine=Has("imagine")||Has("imagines"), grove=Has("grove");
            float reach=celebrating?Ease(elapsed/.9f):0;
            if(terrace || (celebrating && !grove)) TerraceRail(g,96,-7,terrace);
            else if(celebrating) SmallGrove(g,96,-7,reach);
            float step=imagine ? reach*.24f : reach*.58f+Mathf.Sin(Mathf.Clamp01(elapsed/1.65f)*Mathf.PI)*.42f;
            float girlX=-60+(lin?0:step*19),linX=73-(lin?step*29:0);
            g.Push(girlX,0,.90f,.90f);Child(g,breath,lin?0:reach*.77f);g.Pop();
            Easel(g,0,-1);
            if(terrace){g.Push(linX,0,-.86f,.86f);Keeper(g,-breath,lin?reach*.80f:0);g.Pop();}
            if(!celebrating) return;
            string objectId=Has("flower")?"flower":Has("bird")?"bird":"boat";
            float emerge=Ease((elapsed-.24f)/1.30f);
            if(imagine)
            {
                float drift=quiet?0:swing*1.6f;
                float cloudX=lin?4:5,cloudY=-78-emerge*8+drift;
                float tipX=lin?linX-9:girlX+8;
                DrawThought(g,cloudX,cloudY,tipX,lin?-62:-55,emerge,objectId);
            }
            else
            {
                float stroke=72*Ease((elapsed-1.6f)/.55f);
                if(!quiet) stroke+=Mathf.Sin(Mathf.Clamp01(elapsed/1.7f)*Mathf.PI*2)*2.5f;
                // The brush handle meets the storyteller's outstretched hand; dry ink remains on the paper.
                float handX=lin?linX-24:girlX+22, handY=lin?-33:-42;
                Brush(g,handX,handY,lin?-1:1,stroke);
                float scale=.49f*emerge;
                if(scale>.005f){g.Push(-1,-44,scale,scale);g.Push(-32,-32);DrawGlyph(g,objectId,Ink);g.Pop();g.Pop();}
                if(elapsed>1.3f) {g.Push(10,-31,.65f,.65f);g.Fill("M 0 0 L 6 0 L 6 6 L 0 6 Z",Red);g.Stroke("M 1 4 L 4 2 L 3 5",Cream,.72f);g.Pop();}
            }
        }
        static void Brush(ValleyIllustration g,float x,float y,float facing,float lift)
        {
            g.Push(x,y,facing,1,-14+lift);
            g.Stroke("M -4 5 L 11 -7",Boot,2.4f);g.Stroke("M 9 -5 L 12 -8",Gold,2.8f);
            g.Fill("M 11 -9 Q 15 -13 21 -12 Q 18 -8 13 -7 Z",Ink);g.Pop();
        }
        static void DrawThought(ValleyIllustration g,float x,float y,float handX,float handY,float emerge,string id)
        {
            if(emerge<.005f) return;
            Color paper=Hex(0xfdeac2,.92f);
            for(int i=1;i<=2;i++){float t=i/3.5f;float cx=Mathf.Lerp(handX,x,t),cy=Mathf.Lerp(handY,y+15,t);g.Ellipse(cx,cy,1.3f+i,1.1f+i,Alpha(Light,emerge*.86f),10);}
            g.Push(x,y,emerge,emerge);
            g.Glow(0,0,45,Alpha(Light,.43f));
            g.Shape("M -27 13 Q -39 9 -31 -2 Q -39 -16 -22 -21 Q -17 -31 -3 -26 Q 12 -34 22 -21 Q 37 -22 37 -8 Q 46 2 34 12 Q 30 23 14 19 Q 2 27 -9 19 Q -23 23 -27 13 Z",paper,Gold,1.05f);
            g.Push(-20,-20,.64f,.64f);DrawGlyph(g,id,Pine);g.Pop();
            g.Fill("M 27 -17 L 28 -21 L 30 -18 L 33 -17 L 30 -16 L 29 -12 L 27 -15 L 24 -16 Z",Gold);g.Pop();
        }
        static void TerraceRail(ValleyIllustration g,float x,float y,bool sun)
        {
            g.Push(x,y);
            g.Fill("M -26 -7 L 29 -13 L 29 -8 L -26 -2 Z",Hex(0xb28b6b));
            for(int j=0;j<4;j++){g.Push(-21+j*15,-j*1.5f);g.Fill("M 0 -7 L 0 -21 L 2 -23 L 5 -21 L 5 -7 Z",Hex(0xac9277));g.Pop();}
            g.Shape("M -28 -23 L 30 -29 L 32 -27 L 31 -24 L -29 -18 Z",Hex(0xd0b795),Hex(0x877b6b),.8f);
            Finial(g,-28,0,.78f);Finial(g,31,-5,.78f);
            if(sun){g.Push(36,-2,.67f,.67f);g.Shape("M -8 -9 L 8 -9 L 6 0 L -5 0 Z",Red,Boot,.8f);Sprig(g,0,-8,.6f,Pine);g.Ellipse(5,-26,2,2,Coral,10);g.Pop();}
            g.Pop();
        }
        static void SmallGrove(ValleyIllustration g,float x,float y,float reach)
        {
            g.Push(x,y,.76f,.76f);
            for(int i=0;i<4;i++)
            {
                float tilt=(i-1.6f)*8, scale=(.68f+i%2*.18f)*(.62f+.38f*reach);
                g.Push(-18+i*11,0,scale,scale,tilt);
                g.Stroke("M 0 0 Q -5 -40 3 -91",Pine,3);
                g.Stroke("M -4 -28 L 1 -29",Silk,1.1f);g.Stroke("M -3 -50 L 1 -51",Silk,1.1f);g.Stroke("M -2 -68 L 2 -69",Silk,1.1f);
                g.Fill("M 0 -67 Q -17 -67 -22 -82 Q -9 -82 0 -67 Z",Jade);
                g.Fill("M 0 -51 Q 11 -67 24 -64 Q 17 -54 0 -51 Z",Pine);
                g.Fill("M 1 -79 Q 5 -95 17 -99 Q 17 -88 1 -79 Z",Jade);
                g.Fill("M -2 -36 Q -20 -37 -26 -49 Q -12 -51 -2 -36 Z",Pine);g.Pop();
            }
            g.Pop();
        }
        static void Shadow(ValleyIllustration g,float x,float y,float rx,float ry,float alpha=1){g.Ellipse(x,y,rx*1.16f,ry*1.22f,Alpha(Ink,.10f*alpha));g.Ellipse(x,y,rx,ry,Alpha(Ink,.21f*alpha));}
        static void Motes(ValleyIllustration g,float time,float w,float h,int n)
        {
            for(int i=0;i<n;i++){
                float phase=i*.7548777f%1f;float y=Mathf.Repeat(i*.321f-time*(.0075f+phase*.004f),.88f)+.05f;
                float x=.12f+.82f*Mathf.Repeat(phase+.015f*Mathf.Sin(time*.26f+i),1);
                float f=(.4f+.6f*Mathf.Pow(Mathf.Sin(i+time*.34f),2))*Mathf.Clamp01((.92f-y)*8)*Mathf.Clamp01((y-.05f)*8);
                float rad=Mathf.Clamp(h*(.0017f+.0013f*phase),.5f,1.7f);g.Glow(x*w,y*h,rad*5,Alpha(Light,.30f*f));g.Ellipse(x*w,y*h,rad,rad,Alpha(Cream,.85f*f),8);
            }
        }
        static void Spark(ValleyIllustration g,float x,float y,float elapsed)
        {
            float t=Mathf.Clamp01((elapsed-.12f)/2.8f);float alpha=Mathf.Sin(t*Mathf.PI)*.82f;if(alpha<=0) return;
            for(int i=0;i<8;i++){float a=i*2.39f,dist=(10+25*t)*(1+(i%3)*.14f);float px=x+Mathf.Cos(a)*dist,py=y+Mathf.Sin(a)*dist-t*16;g.Glow(px,py,4,Alpha(Light,alpha*.6f));g.Ellipse(px,py,1,1.8f,Alpha(Cream,alpha),6);}
        }
        static void Drizzle(ValleyIllustration g,float time)
        {
            // Short, sparse slivers of rain connect the umbrella choice to its visual setting.
            for(int i=0;i<17;i++) {
                float d=Mathf.Repeat(i*.377f+time*(.17f+(i%3)*.016f),1);
                float x=-156+Mathf.Repeat(i*.618034f,1)*298+d*8, y=-126+d*104;
                g.Push(x,y);g.Stroke("M 0 0 L -1.6 4.5",Alpha(Cream,.44f*Mathf.Sin(d*Mathf.PI)),.85f);g.Pop();
            }
        }
        static void EchoLights(ValleyIllustration g,float elapsed,float swingTime)
        {
            for(int i=0;i<5;i++) {
                float appear=Ease((elapsed-i*.22f)/1.2f);if(appear<=.001f)continue;
                float x=-104+49*i,y=-79-Mathf.Sin((i+.5f)*Mathf.PI/5)*42-appear*9;
                g.Push(x,y+Mathf.Sin(swingTime*.83f+i)*2,.36f*appear,.36f*appear,Mathf.Sin(swingTime*.65f+i)*4);
                Lamp(g,1);g.Pop();
            }
        }
        static void Platform(ValleyIllustration g,int district,int marks)
        {
            // Feather the contact plane into the painted paving. Gaps in the shallow rings leave the stone visible.
            g.Push(0,1,136,9);g.Glow(0,0,1,Alpha(Ink,.24f));g.Pop();
            Color seam=Alpha(district==2?Pine:Boot,.42f), edge=Alpha(Cream,.46f);
            const string back="M -137 -1 Q -131 -9 -72 -12";
            const string nearLeft="M -133 4 Q -115 12 -51 14";
            const string nearRight="M 49 14 Q 111 12 134 4";
            const string farRight="M 87 -10 Q 129 -7 135 -2";
            g.Stroke(back,seam,.9f);g.Stroke(nearLeft,seam,1.05f);g.Stroke(nearRight,seam,1.05f);g.Stroke(farRight,seam,.9f);
            g.Push(0,.9f);g.Stroke(nearLeft,edge,.85f);g.Stroke(nearRight,edge,.85f);g.Pop();
            g.Stroke("M -111 3 Q -102 7 -72 9",Alpha(Gold,.52f),.8f);g.Stroke("M 70 9 Q 103 7 110 3",Alpha(Gold,.52f),.8f);
            int slots=district==0?2:district==1||district==4?3:4;
            for(int i=0;i<slots;i++)
            {
                float x=(i-(slots-1)*.5f)*14;
                g.Push(x,12.5f);
                if(i<marks){g.Push(0,0,8,2.9f);g.Glow(0,0,1,Alpha(Light,.42f));g.Pop();}
                g.Shape("M -4 0 L 0 -1.65 L 4 0 L 0 1.65 Z",i<marks?Light:Alpha(Gold,.42f),Alpha(Boot,.46f),.64f);g.Pop();
            }
        }
        static void Sprig(ValleyIllustration g,float x,float y,float s,Color c)
        {
            g.Push(x,y,s,s);g.Stroke("M 0 0 Q -1 -11 8 -25",c,1.8f);
            g.Fill("M 2 -10 Q -8 -9 -12 -18 Q -4 -21 2 -10 Z",c);g.Fill("M 4 -16 Q 8 -26 18 -25 Q 16 -17 4 -16 Z",c);g.Fill("M 7 -22 Q 4 -30 11 -35 Q 14 -28 7 -22 Z",Jade);g.Pop();
        }
        static void Finial(ValleyIllustration g,float x,float y,float s){g.Push(x,y,s,s);g.Fill("M -7 0 L -5 -3 L -4 -25 L -8 -28 L -8 -30 L 6 -30 L 6 -28 L 3 -25 L 5 -3 L 7 0 Z",Blue);g.Ellipse(-1,-33,3,4,Gold);g.Pop();}
        // Paper puppets face right. Painted folds and overlapping sleeves stay aligned as the hands lift.
        static void Keeper(ValleyIllustration g,float breath,float reach)
        {
            Shadow(g,0,1,25,3);
            g.PaintingFigure=true;
            g.Fill("M -24 -2 Q -16 -12 -3 -12 L 4 -4 Q 5 -1 1 0 L -20 1 Z",Boot);
            g.Fill("M 2 -10 L 16 -7 Q 23 -6 26 -2 Q 25 0 20 0 L 4 -1 Z",Coal);
            g.Push(0,breath*.48f);
            g.Shape("M -9 -62 Q -20 -60 -22 -43 L -25 -21 Q -28 -12 -31 -7 Q -16 -1 -4 -7 Q 11 -2 23 -7 L 17 -18 Q 13 -26 15 -44 Q 14 -56 6 -60 Z",Blue,Deep,1.3f);
            g.Fill("M -21 -48 Q -14 -40 -18 -21 L -26 -8 L -31 -7 Q -25 -28 -24 -41 Z",Deep);
            g.Fill("M 0 -53 L 12 -52 Q 17 -43 13 -26 Q 12 -18 22 -8 Q 11 -8 3 -12 L 7 -26 Z",Hex(0x44616b));
            if(g.HasPigment){
                // Muted indigo in the deep pleats and warm reflected stone at the hem.
                g.Fill("M -15 -54 Q -9 -56 -8 -47 Q -11 -37 -11 -27 L -14 -18 L -13 -34 Z",Hex(0x68828a));
                g.Fill("M -5 -36 Q -2 -32 -3 -20 L -7 -12 L -5 -23 Z",Hex(0x748990));
                g.Fill("M 11 -29 Q 10 -20 17 -13 L 19 -10 L 13 -11 L 7 -19 Z",Hex(0x3c545f));
                g.Stroke("M -27 -9 Q -21 -7 -16 -8",Hex(0xa6a086),1.0f);
                g.Stroke("M -9 -20 L -6 -24",Hex(0x809291),.76f);
            }
            g.Shape("M -10 -60 L 0 -64 L 9 -59 L 6 -51 L -3 -44 L -12 -54 Z",Silk,Deep,.9f);
            g.Fill("M 7 -56 L 11 -53 Q 3 -37 -5 -33 L -11 -34 Q -1 -43 7 -56 Z",Gold);
            g.Stroke("M -20 -11 Q -9 -6 -3 -11 Q 8 -6 18 -10",Gold,1.3f);
            g.Stroke("M -12 -41 Q -15 -33 -14 -22",Alpha(Cream,.25f),.8f);
            g.Stroke("M -11 -18 L -8 -21 L -5 -18 L -8 -15 Z",Alpha(Cream,.45f),.8f);
            g.Push(0,-62+breath*.3f,1,1,-1.2f*breath);
            g.Shape("M -14 -16 Q -12 -27 -1 -26 Q 10 -27 13 -20 Q 16 -16 13 -8 L 16 -4 L 12 -2 Q 10 5 3 6 Q -5 5 -10 -1 Q -15 -4 -14 -16 Z",Peach,Deep,1);
            g.Ellipse(-12,-19,8,7.2f,Hex(0x666d66));g.Ellipse(-14,-24,5.3f,5.5f,Hex(0x8e9589));
            g.Fill("M -15 -15 Q -16 -28 -4 -31 Q 7 -32 13 -23 Q 12 -20 7 -18 Q 3 -23 -1 -20 Q -6 -15 -7 -9 L -10 -3 Q -14 -5 -15 -15 Z",Hex(0x586461));
            g.Stroke("M -13 -18 Q -11 -27 -2 -28",Hex(0xa6aba0),1.3f);
            g.Stroke("M -9 -17 Q -6 -23 -1 -24",Hex(0xb7b9a6),.85f);
            g.Stroke("M -16 -24 L -6 -26",Light,1.35f);
            g.Ellipse(-8,-8,3.8f,4.5f,Rose);g.Ellipse(-8,-7,1.6f,2.4f,Peach);
            g.Fill("M -4 -1 Q 1 1 4 -1 Q 7 -4 12 -2 Q 14 -1 13 1 Q 9 2 7 3 Q 5 9 -1 11 Q -1 7 -5 5 Z",Hex(0xb5b7a4));
            if(g.HasPigment){
                g.Fill("M -3 -16 Q 0 -21 6 -21 Q 9 -21 11 -18 Q 6 -18 3 -16 L 1 -12 Z",Hex(0xf4c59a));
                g.Fill("M -5 -7 Q -3 -4 1 -4 Q 5 -5 7 -6 Q 4 -2 0 -1 L -4 -2 Z",Hex(0xce8f72));
                g.Fill("M 0 2 Q 4 3 6 1 Q 6 5 1 8 L 2 5 L -1 6 Z",Hex(0xd9d3b9));
                g.Stroke("M -12 -24 Q -6 -29 1 -28",Hex(0xc8c1a8),.9f);
                g.Stroke("M 1 -27 Q 5 -27 8 -25",Hex(0x9ba193),1.1f);
                g.Stroke("M 9 -7 L 11 -7.3",Hex(0xc88d72),.8f);
            }
            g.Stroke("M 4 -13 Q 8 -15 12 -13",Deep,1.3f);g.Stroke("M 6 -9 Q 8 -10 10 -9",Ink,1.1f);
            g.Ellipse(9,-9,1,1.3f,Ink,10);g.Stroke("M 10 -4 L 12 -4",Rose,.85f);
            g.Pop();
            // Low open palm communicates a patient listener. The small wrist movement acknowledges a delivered gift.
            g.Push(-8,-47,1,1,-8*reach+breath*.8f);
            g.Shape("M -9 -5 Q -4 -11 1 -4 L 9 10 L 22 11 L 23 19 L 6 22 Q -1 22 -6 10 Z",Blue,Deep,1.2f);
            if(g.HasPigment){
                g.Fill("M -6 -4 Q -2 -7 0 -2 L 8 11 L 5 13 Q -1 6 -3 1 Z",Hex(0x798e90));
                g.Fill("M 0 14 Q 3 17 7 17 L 17 14 L 17 17 L 7 20 Q 2 20 0 14 Z",Hex(0x405963));
            }
            g.Fill("M 14 10 L 23 10 L 24 19 L 16 20 Z",Silk);
            g.Shape("M 22 12 Q 26 11 29 9 Q 31 8 31 10 L 29 12 Q 34 12 35 13 Q 31 18 24 17 Z",Peach,Deep,.8f);
            g.Stroke("M -4 12 Q 0 20 7 18",Alpha(Cream,.32f),.8f);g.Pop();
            g.Pop();
            g.PaintingFigure=false;
        }
        static void Child(ValleyIllustration g,float breath,float give)
        {
            Shadow(g,-1,1,18,2.8f);
            g.PaintingFigure=true;
            g.Fill("M -13 -24 L -2 -22 L -6 -5 L -12 -4 Z",Deep);g.Fill("M 1 -25 L 12 -22 L 14 -5 L 7 -4 Z",Hex(0x42565a));
            g.Fill("M -13 -8 L -5 -7 Q 1 -5 1 -2 Q -2 0 -14 0 Z",Boot);g.Fill("M 6 -8 L 13 -8 Q 20 -6 21 -3 L 20 -1 L 7 -1 Z",Boot);
            g.Push(0,breath*.38f);
            g.Shape("M -6 -53 Q -16 -51 -17 -41 L -19 -25 L -16 -21 L -18 -18 Q -6 -13 3 -17 Q 10 -16 15 -21 L 10 -43 Q 10 -52 4 -54 Z",Jade,Pine,1.2f);
            g.Fill("M -16 -42 L -12 -45 L -10 -26 L -15 -20 L -19 -25 Z",Pine);
            g.Stroke("M -15 -21 Q -7 -18 0 -21 Q 9 -20 12 -24",Hex(0xdac99a),1.4f);
            g.Shape("M -12 -52 Q -19 -56 -22 -52 Q -20 -46 -24 -43 Q -16 -42 -10 -48 Z",Red,Boot,.75f);
            g.Shape("M -7 -54 Q 0 -58 8 -51 L 5 -46 L -4 -45 L -11 -49 Z",Coral,Boot,1);
            g.Fill("M -6 -47 Q -3 -45 1 -47 L 0 -34 L -6 -31 L -8 -38 Z",Red);
            g.Push(0,-56+breath*.2f,1,1,-1.2f*breath);
            g.Shape("M -14 -15 Q -12 -25 -2 -26 Q 9 -27 13 -17 L 13 -12 L 16 -8 L 14 -6 Q 12 3 5 4 Q -5 5 -10 -2 Q -17 -4 -14 -15 Z",Peach,Deep,1);
            g.Fill("M -15 -9 Q -21 -18 -12 -28 Q -1 -36 10 -28 Q 18 -23 14 -15 Q 9 -14 6 -19 L 4 -14 L 1 -18 Q -7 -15 -9 -8 L -8 -2 Q -13 -3 -15 -9 Z",Coal);
            g.Ellipse(-14,-16,5.5f,7,Coal);g.Ellipse(-16,-9,4.5f,5.5f,Coal);
            g.Ellipse(-17,-4,3.6f,4.2f,Coal);g.Stroke("M -19 -6 L -14 -4",Coral,1.6f);
            g.Stroke("M -12 -21 Q -7 -31 2 -30",Hex(0x6d6257),1.4f);
            g.Stroke("M -13 -21 Q -7 -27 3 -26",Coral,1.35f);
            g.Ellipse(-8,-7,2.8f,3.6f,Rose);g.Ellipse(-7.5f,-7,1.7f,2.2f,Peach);
            g.Stroke("M 5 -13 Q 8 -14 10 -13",Coal,.85f);g.Ellipse(9,-10,1.25f,1.7f,Coal,12);
            g.Ellipse(7,-5,2.4f,1.3f,Alpha(Rose,.76f));g.Stroke("M 9 -2 Q 11 -1 12 -3",Boot,.8f);g.Pop();
            g.Push(0,-44,1,1,-give*31);
            g.Shape("M 0 -4 Q 7 -7 10 -2 L 13 6 L 18 8 L 16 14 L 9 13 Q 4 11 2 7 Z",Jade,Pine,1.15f);
            g.Fill("M 14 6 L 18 7 L 17 14 L 13 13 Z",Silk);g.Shape("M 17 8 L 21 5 Q 24 5 22 8 Q 27 9 25 11 Q 21 15 16 13 Z",Peach,Pine,.8f);g.Pop();
            g.Pop();
            g.PaintingFigure=false;
        }
        static void Dog(ValleyIllustration g,float tail,float leap)
        {
            g.PaintingFigure=true;
            Color fur=Hex(0xc38351),darkFur=Hex(0x916345),ivory=Hex(0xffdfae);
            g.Push(-16,-21,1,1,tail*3-5*leap);
            g.Shape("M 3 5 Q -6 4 -10 -4 Q -16 -11 -12 -18 Q -11 -22 -6 -23 Q -9 -17 -5 -14 Q -1 -20 3 -16 Q 0 -14 1 -10 Q -1 -6 4 -4 Z",fur,darkFur,1.1f);
            g.Fill("M -13 -16 Q -12 -22 -6 -23 Q -9 -17 -5 -14 Q -1 -20 3 -16 Q 0 -14 1 -10 Q -4 -14 -9 -10 Z",ivory);g.Pop();
            g.Push(10,-16,1,1,leap*34);g.Fill("M -4 -2 L 3 0 L 7 12 L 13 15 Q 12 17 4 16 L -1 9 Z",darkFur);g.Pop();
            g.Push(-12,-15,1,1,-leap*34);g.Fill("M -5 -4 L 4 -2 L 1 8 L 5 13 L 8 14 L 8 16 L -1 16 L -6 9 Z",darkFur);g.Pop();
            g.Shape("M -15 -28 Q -3 -29 9 -28 Q 15 -30 20 -35 L 22 -24 Q 21 -16 14 -14 Q 6 -7 -8 -10 Q -18 -9 -21 -17 Q -22 -24 -15 -28 Z",fur,darkFur,1.1f);
            if(g.HasPigment){
                // Ochre guard hair lies over a cool chestnut undercoat. The broad
                // shoulder and haunch planes still read at speaking distance.
                g.Fill("M -17 -25 Q -9 -28 0 -26 Q 8 -27 13 -29 L 11 -26 L 8 -25 L 6 -24 L 0 -23 L 2 -25 Q -5 -24 -8 -23 L -7 -25 L -14 -23 Z",Hex(0xe4aa74));
                g.Fill("M -18 -21 Q -13 -23 -9 -21 Q -5 -18 -4 -15 Q -9 -17 -13 -15 L -11 -17 L -15 -16 L -18 -17 Z",Hex(0xaf714b));
                g.Fill("M 4 -17 Q 11 -20 14 -25 L 17 -27 L 15 -22 L 13 -20 L 14 -22 L 11 -19 L 10 -18 L 10 -20 L 6 -17 Z",Hex(0xe1a473));
                g.Stroke("M -13 -24 L -8 -25",Hex(0xf1bd82),.92f);
                g.Stroke("M -10 -20 Q -6 -20 -4 -18",Hex(0xd19a6c),.85f);
            }
            g.Fill("M -14 -13 Q -5 -15 2 -15 Q 11 -15 16 -22 Q 18 -25 20 -24 Q 20 -15 11 -12 Q 3 -7 -10 -11 Z",ivory);
            g.Push(-14,-15,1,1,-leap*55);g.Shape("M -5 -3 L 3 -2 L 1 6 L -1 9 L 2 13 L 5 14 Q 7 16 4 16 L -2 16 L -7 9 Z",fur,darkFur,1);g.Fill("M -3 12 L 0 12 L 2 13 L 5 14 L 5 16 L -2 16 Z",ivory);g.Pop();
            g.Push(13,-15,1,1,leap*49);g.Shape("M -5 -3 L 2 -2 L 1 6 L 3 13 L 6 14 Q 8 16 6 16 L -1 16 L -4 9 Z",fur,darkFur,.85f);g.Fill("M -1 11 L 2 11 L 3 13 L 6 14 L 7 16 L -1 16 Z",ivory);g.Pop();
            g.Push(17,-29,1,1,-leap*4);
            g.Shape("M -7 -7 L -9 -18 Q -9 -21 -7 -20 L 0 -14 L 3 -15 L 7 -22 Q 9 -22 10 -19 L 11 -12 Q 15 -8 15 -5 L 21 -3 Q 24 -2 22 1 Q 19 6 11 7 Q 4 12 -3 8 L -9 5 Q -12 -2 -7 -7 Z",fur,darkFur,1.1f);
            g.Fill("M -7 -17 L -2 -14 L -6 -12 Z",Rose);g.Fill("M 6 -15 L 8 -20 L 9 -14 Z",Rose);
            g.Fill("M 8 0 Q 13 -6 16 -4 L 22 -2 L 23 0 Q 21 6 13 7 Q 8 11 3 9 L -2 6 Z",ivory);
            if(g.HasPigment){
                g.Fill("M -7 -9 L -5 -12 L -1 -13 Q 5 -15 7 -13 L 3 -10 L 2 -11 L -2 -8 L -1 -10 L -5 -7 Z",Hex(0xe5ac79));
                g.Fill("M -6 -2 Q -3 -1 1 -3 L 6 -4 Q 3 0 -1 1 L 1 -1 L -4 2 Z",Hex(0xdeb083));
                g.Stroke("M 8 -10 Q 10 -11 12 -9",Hex(0xf6d095),1.2f);
                g.Stroke("M 14 2 L 14.6 2.2",darkFur,.85f);
                g.Stroke("M 16 1 L 16.7 1.1",darkFur,.72f);
            }
            g.Ellipse(11.6f,-6,1.5f,1.8f,Coal,12);g.Ellipse(21.3f,-2,2,1.55f,Coal,12);g.Stroke("M 16 3 Q 19 4 21 2",Boot,.65f);
            g.Pop();g.Fill("M 10 -26 Q 16 -22 22 -24 L 21 -20 L 18 -20 L 17 -14 L 13 -20 L 9 -22 Z",Coral);g.Ellipse(18,-19,1.5f,1.8f,Light,10);
            g.PaintingFigure=false;
        }
        static void RestBesideCrate(ValleyIllustration g,float time,float elapsed)
        {
            float lower=Beat(elapsed,.03f,.67f),curl=Beat(elapsed,.38f,.46f);
            float breath=Mathf.Sin(time*1.65f);
            Shadow(g,-54,1,25+3*lower,3.2f);
            if(curl<1){
                g.Opacity=1-curl;
                g.Push(-54,-1,1.03f+lower*.025f,1.03f-lower*.48f,lower*2);
                Dog(g,(1-lower)*Mathf.Sin(time),0);g.Pop();
            }
            if(curl>0){
                g.Opacity=curl;
                g.Push(-54,-1,1.04f,1.04f);
                CurledPup(g,breath,curl);g.Pop();
            }
            g.Opacity=1;
        }
        static void CurledPup(ValleyIllustration g,float breath,float settle)
        {
            g.PaintingFigure=true;
            Color fur=Hex(0xc38351),darkFur=Hex(0x916345),ivory=Hex(0xffdfae);
            g.Push(0,0,1,1+.018f*breath);
            g.Shape("M -26 -7 Q -28 -15 -19 -22 Q -10 -29 1 -25 Q 14 -25 20 -14 Q 24 -4 15 -2 Q 3 2 -12 -1 Q -24 0 -26 -7 Z",fur,darkFur,1.15f);
            if(g.HasPigment){
                g.Fill("M -22 -16 Q -18 -22 -11 -23 Q -5 -25 1 -23 L -4 -22 L -3 -22 L -9 -21 L -8 -22 L -13 -20 L -16 -19 L -15 -21 Z",Hex(0xe4aa74));
                g.Fill("M -23 -12 Q -18 -16 -14 -15 Q -10 -15 -7 -12 L -13 -12 L -12 -13 L -16 -12 L -16 -13 Z",Hex(0xb6754f));
            }
            g.Stroke("M -19 -19 Q -12 -25 -5 -24",Hex(0xe4aa74),1.25f);
            g.Fill("M -11 -3 Q -4 -7 5 -10 Q 13 -15 18 -11 Q 20 -4 12 -2 Q 2 1 -11 -3 Z",ivory);
            g.Shape("M 2 -4 Q 5 -9 12 -9 L 21 -5 Q 24 -2 20 0 L 10 0 Z",ivory,darkFur,.85f);
            g.Stroke("M 16 -3 L 18 -1",darkFur,.65f);
            // The hound tucks its nose toward its chest, closing the same eye seen in the jumping pose.
            g.Push(12,-10-(1-settle)*4,-.79f,.79f,-6+settle*2);
            g.Shape("M -10 -7 L -13 -18 Q -14 -21 -11 -20 L -2 -15 L 3 -16 L 8 -22 Q 10 -23 10 -19 L 10 -13 Q 16 -9 16 -6 L 23 -4 Q 26 -3 23 0 Q 21 5 13 7 Q 4 11 -3 8 L -10 3 Q -13 -2 -10 -7 Z",fur,darkFur,1.1f);
            g.Fill("M -11 -18 L -5 -15 L -8 -12 Z",Rose);g.Fill("M 5 -15 L 8 -19 L 8 -14 Z",Rose);
            g.Fill("M 9 0 Q 13 -4 17 -4 L 23 -3 L 24 -1 Q 21 5 13 7 Q 8 10 4 7 L 0 5 Z",ivory);
            g.Stroke("M 6 -7 Q 9 -3 13 -7",Coal,1.5f);g.Ellipse(22,-2.5f,2.1f,1.55f,Coal,12);
            g.Stroke("M 15 3 Q 18 4 20 2",Boot,.75f);g.Pop();
            g.Shape("M 12 -7 Q 17 -8 19 -12 L 20 -8 L 18 -5 L 20 -1 L 14 -3 Z",Coral,darkFur,.75f);
            g.Ellipse(16,-4,1.45f,1.45f,Light,10);g.Pop();
            // The cream-tipped tail wraps around the paws instead of wagging through the head.
            g.Shape("M -25 -13 Q -31 -7 -23 -2 Q -14 5 -4 1 L 4 -3 Q 2 -6 -3 -5 Q -13 -2 -17 -7 L -18 -11 Z",fur,darkFur,1);
            g.Fill("M -10 -3 Q -5 -3 -3 -5 Q 1 -6 4 -3 Q 0 1 -4 2 L -10 1 L -7 -1 Z",ivory);
            g.Stroke("M -22 -3 Q -18 1 -13 1",Hex(0xd99c68),.85f);
            g.PaintingFigure=false;
        }
        static void Crate(ValleyIllustration g,float x,float y)
        {
            g.Push(x,y);Shadow(g,0,1,18,3);g.Shape("M -15 -19 L 6 -21 L 16 -17 L 16 -2 L -5 1 L -15 -2 Z",Hex(0xb68257),Boot,1.15f);
            g.Fill("M -14 -18 L -5 -15 L 15 -17 L 6 -21 Z",Hex(0xe4b581));g.Fill("M -15 -18 L -5 -15 L -5 0 L -15 -2 Z",Hex(0x926a50));
            g.Stroke("M -4 -13 L 13 -15 L 13 -4 L -3 -2 Z",Hex(0x735640),1.2f);g.Stroke("M -2 -3 L 12 -14",Hex(0xdbad73),2);g.Stroke("M -11 -15 L -11 -4",Hex(0xd0a47c),1.2f);g.Pop();
        }
        static void Frame(ValleyIllustration g,float x,float y)
        {
            g.Push(x,y);Shadow(g,6,1,40,4);
            g.Fill("M -26 0 L -25 -92 L -19 -91 L -19 -3 L -16 -2 L -16 0 Z",Boot);g.Fill("M 23 -2 L 23 -92 L 28 -91 L 29 0 L 20 0 Z",Boot);
            g.Fill("M -34 -94 Q -5 -90 34 -94 L 34 -90 Q 1 -84 -33 -89 Z",Hex(0x8e6954));
            g.Stroke("M -33 -94 Q -2 -90 32 -94",Gold,1.2f);g.Stroke("M -23 -84 L -13 -88",Boot,2);g.Stroke("M 25 -84 L 16 -89",Boot,2);
            g.Stroke("M -22 -74 L -22 -10",Hex(0xa08266),1.2f);g.Stroke("M -5 -88 L -5 -78",Gold,1.4f);
            g.Pop();
        }
        static void Lamp(ValleyIllustration g,float lit)
        {
            Color paper=Color.Lerp(Hex(0xce846d),Hex(0xffcc79),lit);Color slat=Color.Lerp(Hex(0x965e50),Hex(0xe89c54),lit);
            g.Glow(0,8,36,Alpha(Light,.77f*lit));g.Glow(0,8,23,Alpha(Light,.43f*lit));
            g.Shape("M -6 0 Q -13 3 -13 11 Q -13 20 -6 23 L 5 23 Q 13 20 13 11 Q 13 4 6 0 Z",paper,Boot,1.1f);
            g.Stroke("M -6 1 Q -12 11 -6 22",slat,1);g.Stroke("M 6 1 Q 12 11 6 22",slat,1);g.Stroke("M 0 1 Q -2 12 0 22",Alpha(Cream,.65f),1);
            g.Quad(-7,-1,14,2.4f,Gold);g.Quad(-6,22,12,2.1f,Gold);g.Stroke("M 0 25 L 0 29",Boot,.9f);g.Fill("M 0 28 L 2 32 L 1 36 L -2 36 L -2 33 Z",Coral);
        }
        static void Parasol(ValleyIllustration g,float open)
        {
            Shadow(g,0,2,7+open*8,2.2f);g.Stroke("M 0 0 L 0 -71",Boot,2.4f);
            g.Push(0,-71,.24f+open*.82f,1.30f-open*.55f);
            g.Shape("M -34 22 Q -23 7 -3 1 L 0 -2 L 3 1 Q 23 8 35 22 L 31 22 Q 28 21 25 24 Q 20 22 15 26 Q 9 23 3 27 Q -4 24 -10 26 Q -15 22 -21 24 Q -25 22 -31 22 Z",Coral,Boot,1.15f);
            g.Fill("M 0 1 Q 16 11 16 25 Q 8 22 3 26 Z",Hex(0xe98e6c));g.Fill("M 0 1 Q -17 11 -21 23 Q -27 20 -34 22 Q -25 9 0 1 Z",Hex(0xc76652));
            g.Stroke("M 0 1 Q -9 10 -10 25",Gold,1.1f);g.Stroke("M 0 1 Q 20 9 25 23",Gold,1);g.Stroke("M 0 1 Q 5 11 3 26",Gold,1.1f);g.Ellipse(0,0,1.8f,2.2f,Light,10);g.Pop();
        }
        static void Gift(ValleyIllustration g,bool flower)
        {
            if(flower)
            {
                g.Stroke("M -3 8 Q 0 -1 3 -10",Pine,1.8f);g.Fill("M -1 2 Q -10 1 -9 -6 Q -2 -6 -1 2 Z",Jade);
                for(int i=0;i<5;i++){g.Push(3,-9,1,1,i*72);g.Ellipse(0,-4,4.2f,5.4f,Hex(0xee9b8b),12);g.Pop();}g.Ellipse(3,-9,3,3,Light,12);
            }
            else {
                g.Shape("M -1 -6 Q -7 -10 -10 -4 Q -12 2 -6 8 Q -4 11 -1 8 Q 3 11 7 6 Q 12 -1 9 -6 Q 5 -10 -1 -6 Z",Coral,Red,1);
                g.Stroke("M -1 -6 Q -1 -10 2 -13",Boot,1.8f);g.Fill("M 0 -8 Q 4 -14 11 -13 Q 8 -8 0 -8 Z",Jade);g.Stroke("M -7 -3 Q -8 -1 -7 2",Alpha(Cream,.72f),1.1f);
            }
        }
        static void Basket(ValleyIllustration g,bool apple,bool flower)
        {
            Shadow(g,0,2,25,3);g.Stroke("M -17 -11 Q -17 -35 0 -35 Q 17 -35 19 -11",Boot,2);
            if(flower){g.Push(8,-18,.92f,.92f,14);Gift(g,true);g.Pop();}if(apple){g.Push(-7,-14,.85f,.85f);Gift(g,false);g.Pop();}
            g.Shape("M -22 -13 Q 0 -8 23 -14 L 17 -2 Q 3 6 -15 0 Z",Hex(0xc68a55),Boot,1.1f);
            g.Stroke("M -22 -14 Q 0 -9 23 -15",Light,1.5f);g.Stroke("M -15 -7 Q 0 -4 18 -8",Hex(0x916549),1);
            g.Stroke("M -12 -11 L -7 1",Hex(0x9c6e4a),1);g.Stroke("M -2 -10 L 1 2",Hex(0x9c6e4a),1);g.Stroke("M 9 -10 L 7 1",Hex(0x9c6e4a),1);
        }
        static void Easel(ValleyIllustration g,float x,float y)
        {
            g.Push(x,y);Shadow(g,-2,2,30,3);g.Stroke("M -16 1 L -7 -69",Boot,2.8f);g.Stroke("M 17 1 L 9 -67",Boot,2.8f);
            g.Fill("M -25 -64 L 19 -65 L 23 -21 L -26 -20 Z",Hex(0x927c66));g.Fill("M -23 -63 L 17 -63 L 20 -24 L -24 -22 Z",Hex(0xf6e3ba));
            g.Stroke("M -19 -56 L -19 -31",Hex(0xcbae85),.8f);g.Stroke("M -19 -59 L -8 -59",Hex(0xcbae85),.8f);g.Quad(-27,-65,49,2.5f,Gold);g.Quad(-27,-23,52,2.4f,Gold);g.Pop();
        }
        static void DrawGlyph(ValleyIllustration g,string id,Color ink)
        {
            Color wash=Alpha(ink,.14f),mid=Alpha(ink,.44f);
            void Line(string p,float size=2.65f){g.Stroke(p,ink,size);}
            void Wash(string p){g.Shape(p,wash,ink,2.65f);}
            void Dot(float x,float y,float a=1.6f){g.Ellipse(x,y,a,a,ink,12);}
            switch(id)
            {
                case "dog":
                    // A long muzzle, hanging hound ear and collar keep this silhouette distinct from a kitten.
                    Wash("M 12 41 Q 9 36 11 27 Q 12 16 23 14 Q 33 11 40 17 Q 43 20 44 24 L 55 27 Q 59 28 59 32 Q 59 38 50 40 L 40 40 Q 38 44 31 46 L 28 53 L 15 50 Z");
                    Wash("M 19 18 Q 26 15 29 19 Q 30 25 25 33 Q 23 39 19 38 Q 15 37 16 31 L 16 22 Z");
                    g.Ellipse(56,29,3.8f,2.4f,ink,14);Dot(38.5f,23,1.9f);Line("M 46 35 Q 51 36 54 34",1.55f);
                    Line("M 14 43 Q 21 48 32 46",2.55f);g.Ellipse(26,51,2,2.5f,ink,12);break;
                case "jumps":
                    // The gate's crate gives the spring in the dog's legs a visible destination.
                    g.Push(31,56,.48f,.48f);Crate(g,0,0);g.Pop();
                    g.Stroke("M 4 43 Q 7 39 11 38",mid,1.55f);
                    g.Push(29,44,.83f,.77f,-6);Dog(g,.2f,-.89f);g.Pop();
                    break;
                case "sleeps":
                    Shadow(g,32,49,26,2.4f);
                    g.Push(35,47,1.05f,1.05f);CurledPup(g,.15f,1);g.Pop();
                    break;
                case "lin":case "to_lin":
                    Wash("M 14 53 Q 13 45 24 42 L 29 40 L 38 41 L 46 46 L 50 54 Z");
                    Wash("M 19 27 Q 18 15 29 15 Q 41 13 44 24 L 46 31 L 43 33 Q 42 41 35 42 Q 27 42 23 35 L 20 34 Z");
                    g.Ellipse(20,18,6,6,ink,16);g.Fill("M 19 29 Q 16 10 32 11 Q 42 10 46 20 Q 38 18 35 22 Q 28 19 24 30 Z",ink);
                    Line("M 27 34 Q 31 36 34 34 Q 37 33 41 35 Q 39 42 32 44",1.8f);Dot(38,27);Line("M 22 45 L 31 53 L 41 45",1.75f);break;
                case "girl":
                    Wash("M 13 54 Q 14 44 27 39 L 38 40 Q 48 43 52 54 Z");Wash("M 21 26 Q 20 14 31 14 Q 43 12 47 25 L 48 32 Q 44 41 35 42 Q 24 42 21 33 Z");
                    g.Fill("M 18 30 Q 13 19 23 12 Q 38 4 46 15 Q 50 19 48 27 L 42 22 L 39 25 L 36 20 Q 29 25 24 24 L 21 33 Z",ink);g.Ellipse(16,31,4.3f,6,ink,13);g.Ellipse(14,39,3.8f,4.5f,ink,13);
                    Dot(39,29);Line("M 37 35 Q 40 37 43 34",1.5f);Line("M 23 43 Q 29 49 37 43",2.1f);break;
                case "i":
                    Wash("M 20 25 Q 19 13 30 12 Q 42 11 44 24 Q 45 36 34 38 Q 23 40 20 28 Z");
                    Wash("M 12 54 Q 11 43 24 39 Q 30 43 36 39 Q 49 41 51 53 Z");Line("M 50 36 L 43 42 L 33 45 L 38 39",2.6f);Dot(29,25,1.15f);Dot(36,25,1.15f);Line("M 29 31 Q 33 34 37 30",1.6f);break;
                case "lights":
                    Wash("M 19 43 L 42 43 L 39 54 L 23 54 Z");Wash("M 24 40 Q 18 34 25 27 Q 31 20 30 15 Q 38 19 37 25 Q 45 34 36 40 Z");
                    Line("M 30 38 Q 34 34 32 29",1.8f);Line("M 13 16 L 18 21",2.1f);Line("M 45 22 L 51 16",2.1f);Line("M 32 7 L 32 11",2.1f);break;
                case "opens":
                    Wash("M 8 35 Q 13 21 27 21 L 29 19 L 31 21 Q 42 24 46 35 Q 39 32 35 37 Q 27 33 24 37 Q 18 33 15 37 Q 12 34 8 35 Z");Line("M 29 36 L 29 49 Q 28 54 24 53 Q 21 53 21 49",2.5f);
                    Line("M 40 14 L 50 8 L 49 16",2.6f);Line("M 43 23 L 54 25 L 50 20",2.35f);break;
                case "lantern":case "bell-lantern":
                    Wash("M 22 18 Q 13 22 14 34 Q 15 43 22 46 L 41 46 Q 50 42 50 32 Q 50 22 41 18 Z");
                    Line("M 20 15 L 43 15",3.4f);Line("M 22 48 L 41 48",2.7f);Line("M 32 49 L 32 54",2.5f);Line("M 28 57 L 36 57",2.2f);Line("M 24 20 Q 19 32 24 44",1.8f);Line("M 39 20 Q 44 31 40 43",1.8f);
                    Line("M 25 14 Q 25 5 32 5 Q 39 5 39 14",2);break;
                case "parasol":
                    Wash("M 6 32 Q 12 17 30 13 L 32 10 L 34 13 Q 52 18 58 32 Q 50 30 45 35 Q 39 32 32 35 Q 25 32 20 35 Q 14 32 6 32 Z");Line("M 32 14 Q 21 22 20 33",1.9f);Line("M 32 14 Q 43 22 45 33",1.9f);Line("M 32 15 L 32 33",1.9f);Line("M 32 36 L 32 49 Q 32 55 27 55 Q 23 55 23 51",2.8f);break;
                case "offers":
                    Wash("M 7 40 L 16 36 Q 20 34 24 35 L 33 37 Q 38 37 39 40 L 50 33 Q 54 31 56 34 Q 53 39 43 45 L 33 51 L 17 49 L 9 52 Z");Line("M 20 40 L 31 43 Q 36 44 39 40",2.1f);
                    Wash("M 24 21 Q 22 16 26 14 Q 30 11 34 15 Q 38 11 42 15 Q 47 20 41 25 L 34 31 Z");break;
                case "apple":
                    Wash("M 30 21 Q 22 15 15 21 Q 7 29 14 43 Q 21 56 28 50 Q 32 48 35 51 Q 43 55 51 40 Q 57 26 49 20 Q 42 15 34 21 Z");Line("M 31 23 Q 29 16 33 10",2.8f);Wash("M 34 17 Q 39 8 49 10 Q 47 18 34 18 Z");Line("M 19 27 Q 15 30 18 36",2.1f);break;
                case "flower":
                    Line("M 24 55 Q 30 42 33 25",2.7f);Wash("M 28 45 Q 16 46 12 36 Q 24 33 28 45 Z");Wash("M 31 38 Q 35 28 46 31 Q 42 39 31 39 Z");
                    Wash("M 29 18 Q 26 9 33 8 Q 41 6 40 16 Q 47 12 50 18 Q 53 24 44 26 Q 51 31 46 36 Q 41 41 35 32 Q 33 41 27 38 Q 19 35 25 28 Q 17 29 17 23 Q 17 16 26 18 Z");g.Ellipse(34,23,3.8f,3.8f,ink,16);break;
                case "draw":case "draws":
                    Wash("M 14 46 L 16 36 L 43 9 Q 45 7 48 9 L 53 14 Q 54 16 52 19 L 25 44 Z");Line("M 38 14 L 47 23",2);Line("M 17 35 L 26 43",2);Line("M 22 37 L 41 18",1.5f);Line("M 12 52 Q 23 45 32 51 Q 40 56 53 48",2.2f);break;
                case "imagine":case "imagines":
                    Wash("M 19 37 Q 9 36 11 28 Q 12 22 19 22 Q 17 12 27 12 Q 34 9 39 16 Q 48 12 51 21 Q 56 23 55 29 Q 54 38 44 38 Z");
                    Line("M 33 17 L 34 22 L 39 23 L 35 26 L 35 31 L 31 28 L 26 30 L 27 25 L 24 22 L 30 21 Z",1.65f);g.Ellipse(20,44,3.4f,3,mid,16);g.Ellipse(13,50,2.2f,2,ink,12);break;
                case "boat":
                    Wash("M 8 39 L 53 39 L 44 49 L 22 49 Z");Line("M 31 39 L 31 9",2.6f);Wash("M 28 13 L 12 34 L 28 34 Z");Wash("M 35 15 L 48 34 L 35 34 Z");Line("M 10 54 Q 16 51 22 54 Q 28 57 35 54 Q 41 51 49 54",1.85f);break;
                case "bird":
                    Wash("M 8 30 Q 19 33 26 29 Q 17 22 17 12 Q 25 19 35 22 Q 41 10 48 17 Q 51 19 50 23 L 57 25 L 50 28 Q 45 40 32 44 Q 24 46 19 43 L 13 48 L 15 39 Z");
                    Line("M 21 23 Q 27 32 35 32",1.8f);Dot(45,21,1.4f);Line("M 30 46 L 28 51 L 24 52",1.7f);Line("M 35 44 L 34 49 L 31 50",1.7f);break;
                case "terrace":
                    Wash("M 7 49 L 19 40 L 48 40 L 57 46 L 46 53 L 17 54 Z");Line("M 17 41 L 17 26 L 47 26 L 47 41",2.8f);Line("M 14 24 L 50 24",2.8f);Line("M 23 27 L 23 39",2.1f);Line("M 32 27 L 32 39",2.1f);Line("M 41 27 L 41 39",2.1f);g.Ellipse(43,14,5,5,mid,18);break;
                case "grove":
                    Wash("M 5 38 Q 4 30 12 28 Q 10 18 19 17 Q 28 15 30 26 Q 37 26 37 33 Q 36 41 26 40 Q 14 43 5 38 Z");Line("M 21 34 L 21 50",2.6f);
                    Wash("M 31 28 Q 30 22 36 20 Q 35 12 42 11 Q 50 9 53 18 Q 59 18 59 25 Q 57 32 47 32 Q 39 34 31 28 Z");Line("M 44 26 L 44 47",2.6f);Line("M 10 52 Q 29 54 52 49",1.8f);break;
                case "bell":
                    Wash("M 13 43 Q 20 39 20 28 Q 20 16 29 15 Q 31 10 34 14 Q 45 16 45 29 Q 45 39 51 43 Z");Line("M 14 47 L 51 47",2.5f);g.Ellipse(32,50,4,3,ink,14);Line("M 10 22 Q 10 16 15 13",1.9f);Line("M 49 13 Q 54 17 54 22",1.9f);break;
                case "ear":case "listen":
                    Line("M 15 31 Q 13 14 27 11 Q 42 7 48 21 Q 52 32 40 40 Q 36 43 34 50 Q 32 56 25 54 Q 20 53 19 47",3.3f);Line("M 23 30 Q 21 21 29 18 Q 39 15 41 26 Q 42 31 36 34 Q 32 36 31 40",2.6f);Line("M 23 29 Q 29 27 32 31",2.3f);break;
                case "settings":
                    for(int i=0;i<3;i++){float y=16+i*15,x=i==1?39:23;g.Quad(10,y-1.3f,44,2.6f,ink);g.Ellipse(x,y,5,5,ink,16);}break;
                case "map":
                    Wash("M 8 18 L 23 12 L 40 18 L 55 12 L 55 47 L 40 53 L 23 47 L 8 53 Z");Line("M 23 13 L 23 47",2);Line("M 40 18 L 40 52",2);break;
                case "arrow":case "next":Line("M 13 32 L 51 32",3.4f);Line("M 36 18 L 51 32 L 36 46",3.4f);break;
                case "back":Line("M 51 32 L 13 32",3.4f);Line("M 28 18 L 13 32 L 28 46",3.4f);break;
                case "sound":case "speaker":Wash("M 9 26 L 19 26 L 32 15 L 32 49 L 19 38 L 9 38 Z");Line("M 38 24 Q 46 32 38 40",2.6f);Line("M 45 18 Q 59 32 45 46",2.6f);break;
                default:
                    if(!JourneyGlyph(g,id,ink)) { Wash("M 32 8 L 51 32 L 32 55 L 13 32 Z");Dot(32,32,3); }
                    break;
            }
        }
    }
}
