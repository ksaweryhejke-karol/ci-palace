using Jingyu;
using UnityEngine;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        float Rise(char plate,float duration)
        {
            if(still || !changes.TryGetValue(plate,out float since))return 1;
            return Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-since)/duration));
        }

        float RuleLight(char plate,float duration)
            =>state.Active(plate)?Rise(plate,duration):1-Rise(plate,duration);

        static void DrawTileCue(ValleyIllustration g,float time)
        {
            float pulse=.68f+Mathf.Sin(time*4)*.16f;
            g.Glow(0,0,31,Alpha(Gold,pulse*.31f));
            const string cue="M -31 0 L 0 -14.2 L 31 0 L 0 14.2 Z";
            g.Stroke(cue,Alpha(Night,.60f),2.7f);
            g.Stroke(cue,Alpha(Gold,pulse),1.45f);
            g.Stroke("M -8 10.6 L 0 14.2 L 8 10.6",Alpha(Pale,.93f),1.63f);
            g.Ellipse(-30.8f,0,1.92f,1.25f,Alpha(Pale,pulse),9);
            g.Ellipse(30.8f,0,1.92f,1.25f,Alpha(Pale,pulse),9);
        }

        void LandingSurface(ValleyIllustration g,char tile,bool angled)
        {
            Color pigment=ColorFor(tile);
            float shine=RuleLight(tile,.44f);
            var rim=Color.Lerp(Color.Lerp(pigment,Ink,.43f),Gold,shine*.77f);
            var glaze=Color.Lerp(Color.Lerp(pigment,Pale,.53f),pigment,shine*.70f);
            float flatten=angled?1:1.55f;
            g.Push(0,0,1,flatten);
            if(shine>.01f)g.Glow(0,0,31,Alpha(pigment,shine*.36f));
            // This plate sits flush on the paving, with corner rivets that remain visible under a stone.
            g.Shape("M -29 0 L 0 -13.6 L 29 0 L 0 13.6 Z",Alpha(glaze,.97f),rim,1.3f);
            g.Fill("M -26 0 L 0 -11.9 L 26 0 L 0 11.9 Z",Alpha(pigment,.26f+shine*.1f));
            g.Stroke("M -22 0 L 0 -10 L 22 0 L 0 10 Z",Alpha(Pale,.67f),.92f);
            g.Stroke("M -29 0 L 0 13.6 L 29 0",Alpha(rim,.77f),1.2f);
            g.Ellipse(-23,0,1.6f,1.1f,rim,9);
            g.Ellipse(23,0,1.6f,1.1f,rim,9);
            g.Ellipse(0,10.2f,1.6f,1.1f,rim,9);
            string emblem=tile switch
            {
                'D'=>"M -6 4 L -6 0 Q -6 -5 0 -5 Q 6 -5 6 0 L 6 4",
                'E'=>"M -6 4 L -6 -4 L 6 -4 L 6 4",
                'L'=>"M 0 5 Q -6 4 -5 0 Q -4 -2 0 -5 Q 1 -2 4 0 Q 6 4 0 5 Z",
                'B'=>"M -8 3 Q -4 -4 0 -4 Q 4 -4 8 3",
                _=>"M -8 3 Q -4 0 1 1 Q 6 3 8 -1 Q 8 -5 3 -5"
            };
            g.Stroke(emblem,Alpha(rim,.80f),1.2f);
            g.Pop();
        }

        void WordLanding(ValleyIllustration g,char tile,bool angled,float time)
        {
            float shine=RuleLight(tile,.44f);
            g.Push(-24,angled?-3:-8,.71f,.71f);
            switch(tile)
            {
                case 'L': Lantern(g,shine,time,false);break;
                case 'B': BridgeCrank(g,shine);break;
                case 'W': WindPennant(g,shine,time);break;
                default: GateFinial(g,tile=='E',shine);break;
            }
            g.Pop();
        }

        static void GateFinial(ValleyIllustration g,bool square,float shine)
        {
            var red=Color.Lerp(Hex("9F5247"),Hex("C77A53"),shine);
            var brass=Color.Lerp(Hex("B98058"),Gold,shine);
            g.Ellipse(2,8,14,4,Alpha(Ink,.29f),14);
            g.Shape("M -11 4 L -1 -2 L 11 4 L 10 8 L 0 11 L -11 7 Z",red,Ink,1.25f);
            g.Shape("M -9 3 L -8 -21 Q -7 -28 0 -30 Q 7 -27 8 -21 L 10 3 L 0 8 Z",red,Ink,1.1f);
            g.Stroke("M -6 0 L -5 -20 Q -4 -24 0 -26",Alpha(Pale,.77f),1.15f);
            g.Ellipse(0,-29,2.4f,1.7f,brass,12);
            if(square)g.Shape("M 0 -22 L 5 -17 L 0 -12 L -5 -17 Z",brass,Ink,.8f);
            else g.Ellipse(0,-17,4.1f,4.1f,brass,15);
        }

        static void BridgeCrank(ValleyIllustration g,float lowered)
        {
            var bronze=Hex("926850");
            var wood=Hex("AC7953");
            g.Ellipse(1,8,14,4,Alpha(Ink,.32f),16);
            g.Shape("M -12 6 L -9 -12 L 10 -12 L 12 6 L 0 12 Z",wood,Ink,1.15f);
            g.Stroke("M -9 6 L -7 -11",Alpha(Pale,.55f),1.0f);
            g.Stroke("M 9 6 L 7 -11",Alpha(Pale,.55f),1.0f);
            g.Ellipse(0,-13,9,10,bronze,15);
            g.Ellipse(0,-13,5.8f,6.6f,Hex("4F695E"),14);
            g.Push(0,-13,1,1,Mathf.Lerp(-36,82,lowered));
            g.Stroke("M 0 2 L 0 -14 L 6 -14",Gold,2.15f);
            g.Ellipse(6,-14,2.4f,2.4f,Pale,10);
            g.Pop();
        }

        static void WindPennant(ValleyIllustration g,float calm,float time)
        {
            g.Ellipse(0,9,12,4,Alpha(Ink,.29f),15);
            g.Stroke("M -6 6 L 0 10 L 7 6",Hex("8B694E"),2.0f);
            g.Stroke("M 0 7 L 0 -38",Hex("8B694E"),2.0f);
            g.Ellipse(0,-38,2.3f,2.5f,Gold,12);
            float lean=(1-calm)*(67+Mathf.Sin(time*5.2f)*12)+Mathf.Sin(time*1.55f)*(1.6f+calm*3);
            g.Push(1,-34,1,1,-lean);
            var fabric=Color.Lerp(Hex("ECE0A5"),Hex("A9B6A1"),calm*.68f);
            g.Shape("M 0 -1 Q 6 -2 9 -1 L 9 19 L 5 15 L 0 18 Z",fabric,Ink,.85f);
            g.Stroke("M 3 1 L 3 12",Alpha(Pale,.83f),1);
            g.Pop();
        }

        static void Lantern(ValleyIllustration g,float lit,float time,bool tall)
        {
            var wood=Hex("715343");
            var bronze=Hex("A87850");
            float flicker=1+(Mathf.Sin(time*7)*.07f+Mathf.Sin(time*13)*.045f)*lit;
            if(tall)
            {
                g.Ellipse(3,10,28,8,Alpha(Ink,.31f),20);
                g.Shape("M -21 7 L 0 -3 L 21 7 L 21 12 L 0 22 L -21 12 Z",
                    Hex("775A50"),Ink,1.15f);
                g.Shape("M -21 7 L 0 -3 L 21 7 L 0 16 Z",Hex("D2AA76"),Alpha(Pale,.81f),1.02f);
                g.Shape("M -8 6 L -6 -11 L 7 -11 L 9 6 L 0 11 Z",wood,Ink,1.2f);
                g.Stroke("M -5 -9 L -7 5 L 0 8",Alpha(Pale,.47f),1.1f);
                g.Push(0,-11);
            }
            g.Ellipse(3,8,17,5,Alpha(Ink,.33f),15);
            if(lit>.01f)
            {
                g.Glow(0,-14,43*flicker,Alpha(Hex("DEA269"),lit*.39f));
                g.Glow(0,-14,23*flicker,Alpha(Gold,lit*.68f));
            }
            g.Shape("M -13 1 L 13 1 L 11 5 L 0 10 L -11 5 Z",bronze,Ink,1.16f);
            g.Shape("M -10 1 L -12 -18 L -8 -25 L 8 -25 L 12 -18 L 10 1 L 0 6 Z",
                Color.Lerp(Hex("516A70"),Hex("EBA45A"),lit),Ink,1.28f);
            g.Fill("M 0 -21 L 9 -19 L 8 0 L 0 4 Z",Color.Lerp(Hex("354C52"),Gold,lit*.93f));
            g.Fill("M -8 -18 L -4 -20 L -3 0 L -7 -2 Z",Alpha(Pale,.34f+.22f*lit));
            g.Stroke("M -10 -15 L 0 -12 L 10 -15",Alpha(wood,.79f),.95f);
            g.Stroke("M 0 -22 L 0 4",Alpha(wood,.72f),.95f);
            if(lit>.01f)
            {
                g.Push(Mathf.Sin(time*6)*.5f,-5,1,flicker);
                g.Shape("M -3 1 Q -5 -2 -1 -5 Q 1 -7 0 -10 Q 6 -6 4 -1 Q 3 4 -3 1 Z",
                    Alpha(Pale,lit),Alpha(Gold,lit),.7f);
                g.Pop();
            }
            g.Shape("M -15 -19 L -9 -25 L -4 -28 L 0 -31 L 5 -28 L 10 -25 L 15 -19 L 0 -14 Z",
                Hex("91634D"),Ink,1.16f);
            g.Stroke("M -14 -19 L 0 -15 L 14 -19",Alpha(Gold,.82f),1.05f);
            g.Stroke("M -8 -24 L 0 -29",Alpha(Gold,.70f),1.05f);
            g.Stroke("M -2 -29 L -2 -33 Q 0 -36 2 -33 L 2 -30",Gold,1.0f);
            if(tall)g.Pop();
        }

        static void GateThreshold(ValleyIllustration g,float open,bool angled)
        {
            var brass=Color.Lerp(Hex("9B6955"),Gold,open);
            g.Push(0,0,1,angled?1:1.55f);
            g.Shape("M -31 0 L 0 -14 L 31 0 L 0 14 Z",Alpha(brass,.54f),Alpha(Blue,.59f),1.0f);
            g.Stroke("M -26 0 L 0 11 L 26 0",Alpha(Pale,.49f+open*.36f),1.4f);
            if(open>.01f)g.Glow(0,0,29,Alpha(Gold,open*.59f));
            g.Pop();
        }

        void RoutedBridge(ValleyIllustration g,int index,bool angled)
        {
            float lowered=RuleLight('B',.39f);
            int column=index%state.Level.Width;
            bool nearBank=column>0 && state.Level.Floor[index-1] is not ('~' or '=' or '#' or '_');
            bool farBank=column+1<state.Level.Width && state.Level.Floor[index+1] is not ('~' or '=' or '#' or '_');
            if(angled)
            {
                if(nearBank)BridgeHinge(g,-22,-9);
                if(farBank)BridgeHinge(g,21,8);
            }
            else
            {
                if(nearBank)BridgeHinge(g,-24,0);
                if(farBank)BridgeHinge(g,24,0);
            }
            if(lowered<=.01f)return;

            var wood=Hex("BE885E");
            g.Opacity=.52f+lowered*.48f;
            g.Push(0,-9*(1-lowered));
            if(angled)
            {
                var a=new Vector2(-29,-3);
                var b=new Vector2(-7,-13.5f);
                var c=new Vector2(29,3);
                var d=new Vector2(7,13.5f);
                g.Shape("M -29 -3 L 7 13.5 L 7 17.5 L -29 1 Z",Hex("966550"),Blue,1);
                g.Shape("M 7 13.5 L 29 3 L 29 7 L 7 17.5 Z",Hex("76574C"),Blue,1);
                g.Shape("M -29 -3 L -7 -13.5 L 29 3 L 7 13.5 Z",wood,Blue,1.1f);
                for(int i=1;i<6;i++)
                {
                    var left=Vector2.Lerp(a,d,i/6f);
                    var right=Vector2.Lerp(b,c,i/6f);
                    g.Thread(left,(left+right)*.5f,right,Alpha(Blue,.57f),.86f,3);
                }
                g.Stroke("M -28 -3 L 7 13 L 28 3",Alpha(Pale,.67f),1.1f);
                if(nearBank)BridgePost(g,-23,-2);
                if(farBank)BridgePost(g,26,4);
            }
            else
            {
                g.Shape("M -34 -19 L 34 -19 L 34 19 L -34 19 Z",wood,Ink,1.7f);
                for(int i=1;i<6;i++)
                {
                    float x=-34+i*68/6f;
                    g.Thread(new Vector2(x,-18),new Vector2(x,0),new Vector2(x,18),Alpha(Ink,.49f),1.1f,3);
                }
                g.Stroke("M -34 -17 L 34 -17",Alpha(Pale,.80f),1.2f);
                g.Stroke("M -34 17 L 34 17",Alpha(Pale,.60f),1.2f);
            }
            g.Pop();
            g.Opacity=1;
        }

        static void BridgeHinge(ValleyIllustration g,float x,float y)
        {
            g.Push(x,y);
            g.Shape("M -10 1 L 2 -5 L 11 -1 L -1 5 Z",Hex("90694B"),Ink,1.1f);
            g.Stroke("M -7 0 L 2 -4",Alpha(Pale,.80f),1.1f);
            g.Ellipse(2,-1,.95f,.95f,Gold,8);
            g.Pop();
        }

        static void BridgePost(ValleyIllustration g,float x,float y)
        {
            g.Push(x,y);
            g.Stroke("M 0 3 L 0 -6",Hex("755649"),1.8f);
            g.Ellipse(0,-6,1.6f,1.5f,Gold,10);
            g.Pop();
        }

        void EmberCradle(ValleyIllustration g,float time)
        {
            float lit=state.HasEmber?0:state.EmberLit?Rise('L',.49f):0;
            g.Ellipse(3,10,26,9,Alpha(Ink,.35f),22);
            g.Shape("M -20 9 L -19 0 L 0 -8 L 19 0 L 20 9 L 0 17 Z",
                Hex("806252"),Ink,1.14f);
            g.Shape("M -18 1 L 0 -6 L 18 1 L 0 9 Z",Hex("B78B62"),Alpha(Pale,.73f),.95f);
            g.Push(-.5f,-3,.74f,.74f);
            Lantern(g,lit,time,false);
            g.Pop();
            if(lit>.06f && !state.HasEmber)
            {
                float lift=still?0:2.5f*Mathf.Sin(time*2.7f);
                g.Push(0,-23+lift,.34f,.34f);
                Ember(g,0,1,true,time,1);
                g.Pop();
            }
        }

        void Weather(ValleyIllustration g,char tile,int offset)
        {
            float t=still?0:Time.unscaledTime;
            if(tile=='~' || tile=='=' && !state.Active('B'))
            {
                for(int i=0;i<2;i++)
                {
                    float a=Mathf.Repeat(i*.5f+offset*.13f+t*.22f,1);
                    float x=Mathf.Sin(offset+i)*13,y=-22+a*40;
                    g.Thread(new Vector2(x-8,y),new Vector2(x+2,y-2.7f),new Vector2(x+12,y),
                        Alpha(Hex("9BCBC3"),Mathf.Sin(a*Mathf.PI)*.52f),1.35f,7);
                }
            }
            if(tile=='#' && offset%12==1)
            {
                float x=-19+8*Mathf.Sin(offset+t*.82f),y=-12+5*Mathf.Sin(offset-t*.70f);
                g.Glow(x,y,11,Alpha(Gold,.14f));
                g.Ellipse(x,y,1.7f,1.4f,Alpha(Gold,.50f+.26f*Mathf.Sin(offset+t)),10);
            }
        }

        void DrawWalkTrail(ValleyIllustration g)
        {
            if(walkTrail==null || walkTrail.Count==0)return;
            int remaining=walkTrail.Count;
            foreach(int tile in walkTrail)
            {
                bool last=--remaining==0;
                if(follow!=null && !follow.Visible(tile))continue;
                g.Opacity=RoomLight(tile);
                if(g.Opacity<=0)continue;
                var at=At(tile);
                float radius=(follow==null?unit:follow.UnitAt(tile))*(last?.078f:.036f);
                g.Ellipse(at.x,at.y,radius*1.6f,radius,Alpha(Night,.60f),13);
                g.Ellipse(at.x,at.y-1,radius,radius*.61f,last?Gold:Pale,12);
            }
            g.Opacity=1;
        }

        void RuleTraces(ValleyIllustration g)
        {
            if(still)return;
            float t=Time.unscaledTime;
            foreach(var seal in state.Level.Plates)
            {
                if(!state.Active(seal.plate) || !changes.TryGetValue(seal.plate,out float started))continue;
                float age=t-started;
                if(age<0 || age>1.05f)continue;
                char target=seal.plate switch {'D'=>'+','E'=>':','B'=>'=','W'=>'!',_=>'*'};
                int dest=System.Array.IndexOf(state.Level.Floor,target);
                if(dest<0 || follow!=null && (!follow.Visible(seal.pos) || !follow.Visible(dest)))continue;
                Vector2 a=At(seal.pos),b=At(dest);
                for(int i=0;i<8;i++)
                {
                    float u=Mathf.Clamp01(age*1.35f+i*.052f-.20f);
                    Vector2 p=Vector2.Lerp(a,b,u)+new Vector2(0,-18*Mathf.Sin(u*Mathf.PI));
                    float opacity=(1-age/1.05f)*Mathf.Sin(u*Mathf.PI)*.77f;
                    g.Ellipse(p.x,p.y,i%2==0?2.45f:1.55f,1.65f,Alpha(Gold,opacity),10);
                }
            }
        }

        static void EmberBurst(ValleyIllustration g,float age)
        {
            if(age<0 || age>1.12f)return;
            float step=age/1.12f;
            float o=1-step;
            g.Glow(0,7,28+10*step,Alpha(Gold,.55f*o));
            for(int i=0;i<13;i++)
            {
                float a=i*2.399f,distance=(16+i%4*4)*Mathf.Sqrt(step);
                float x=Mathf.Cos(a)*distance,y=Mathf.Sin(a)*distance-17*step;
                g.Push(x,y,1,1,65*i);
                g.Shape("M -1 -3 L 2 0 L 0 3 L -1 0 Z",Alpha(i%3==0?Pale:Gold,o),Alpha(Rust,.38f*o),.55f);
                g.Pop();
            }
        }

        void LanternStand(ValleyIllustration g,float time)
        {
            bool ready=state.HasEmber;
            float lit=state.Solved?(still?1:Ease(.31f,.70f,time-restored)):0;
            if(ready)g.Glow(0,6,37,Alpha(Gold,.32f+lit*.23f));
            g.Stroke("M -31 0 L 0 -14 L 31 0 L 0 14 Z",ready?Gold:Hex("866B57"),1.6f);
            Lantern(g,lit,time,true);
        }

        void DrawRestoration(ValleyIllustration g,Vector2 at,float age)
        {
            float phase=Mathf.InverseLerp(.30f,RestorationDuration,age);
            if(phase<=0 || phase>=1)return;
            var light=Hex("FFD89D");
            float scale=unit/63;
            g.Push(at.x,at.y,scale,scale);
            float opacity=Mathf.Sin(phase*Mathf.PI);
            g.Push(0,4,1.8f,.59f);
            g.Glow(0,0,39+phase*46,Alpha(Gold,opacity*.62f));
            g.Pop();
            float spread=1+phase*58;
            g.Push(0,6,spread,spread*.45f);
            g.Stroke("M 1 0 C 1 -1.32 -1 -1.32 -1 0 C -1 1.32 1 1.32 1 0 Z",
                Alpha(light,opacity*.89f),1.4f/spread);
            g.Pop();
            for(int i=0;i<19;i++)
            {
                float travel=Mathf.InverseLerp(.021f*i,1,phase);
                if(travel<=0)continue;
                float x=Mathf.Sin(i*2.39f)*travel*(9+i%5*7);
                float y=-travel*(38+i%6*12);
                float alpha=opacity*(1-.45f*travel);
                g.Glow(x,y,9,Alpha(Gold,alpha*.50f));
                g.Ellipse(x,y,i%4==0?2.45f:1.55f,1.4f,Alpha(light,alpha),10);
            }
            g.Pop();
        }
    }
}

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        void Footfall(ValleyIllustration g,Vector2 point,float phase)
        {
            if(phase<=0 || phase>=1)return;
            float opacity=Mathf.Sin(phase*Mathf.PI);
            for(int i=0;i<5;i++)
            {
                float spread=1+phase*1.6f;
                float x=(i-2)*3.2f*spread-walkFacing*phase*4,y=i%2*3-phase*(3+i);
                g.Ellipse(point.x+x,point.y+y,1.4f+i%2*.6f,1.05f,
                    Alpha(Pale,opacity*(.19f+i*.055f)),8);
            }
        }

        static void MoonMirror(ValleyIllustration g,float time,float flash)
        {
            var brass=Hex("C28D63");
            var silver=Hex("CEEEEB");
            g.Ellipse(4,14,34,10,Alpha(Night,.38f),24);
            g.Shape("M -27 13 L -18 3 L 16 3 L 27 13 L 16 19 L -17 19 Z",Blue,brass,1.3f);
            g.Ellipse(0,-12,27,34,Hex("28485D"),32);
            g.Glow(0,-13,48,Alpha(Hex("8FDCEC"),.25f+flash*.52f));
            g.Ellipse(0,-13,24,31,brass,34);
            g.Ellipse(0,-13,21,28,Hex("345C6F"),31);
            g.Ellipse(-2,-15,17,24,Hex("6EADB4"),29);
            float drift=Mathf.Sin(time*1.9f)*3;
            g.Push(drift,-1);
            g.Fill("M -14 -16 Q -11 -34 -1 -36 Q -5 -26 -2 -17 Q 1 -7 10 -1 Q -5 5 -13 -6 Z",
                Alpha(silver,.66f));
            g.Pop();
            g.Stroke("M -23 -19 Q -19 -38 -3 -43",Alpha(Pale,.92f),1.1f);
            g.Stroke("M 24 -14 Q 23 5 10 14",Alpha(Pale,.62f),1.05f);
            g.Shape("M 0 -48 L 4 -42 L 0 -38 L -4 -42 Z",Gold,brass,1);
            for(int i=0;i<5;i++)
            {
                float a=i*2.06f+time*.87f;
                g.Ellipse(Mathf.Cos(a)*22,-14+Mathf.Sin(a)*29,1.4f,1.4f,Alpha(Pale,.59f),9);
            }
        }

        void MirrorTransfer(ValleyIllustration g,Vector2 from,Vector2 to,float phase)
        {
            var silver=Hex("CEF6EF");
            var aqua=Hex("84DCDD");
            from.y-=unit*.28f;
            to.y-=unit*.28f;
            var apex=(from+to)*.5f+Vector2.up*-unit*3.1f;
            float head=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.76f,phase));
            float tail=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.38f,1,phase));
            for(int i=0;i<17;i++)
            {
                float fraction=i/16f;
                float along=Mathf.Lerp(tail,head,fraction);
                var mote=Vector2.Lerp(Vector2.Lerp(from,apex,along),Vector2.Lerp(apex,to,along),along);
                mote.y+=Mathf.Sin(along*19)*unit*.07f;
                float face=Mathf.Sin(fraction*Mathf.PI)*Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.25f,1,phase));
                float radius=(1.1f+fraction*4)*unit/65;
                g.Glow(mote.x,mote.y,radius*6,Alpha(aqua,face*.65f));
                g.Ellipse(mote.x,mote.y,radius,radius*.7f,Alpha(silver,face),12);
            }
            ArrivalRing(g,from,phase,.16f,.48f,silver);
            ArrivalRing(g,to,phase,.61f,1,silver);
        }

        void ArrivalRing(ValleyIllustration g,Vector2 p,float phase,float begin,float end,Color silver)
        {
            float ripple=Mathf.InverseLerp(begin,end,phase);
            if(ripple<=0 || ripple>=1)return;
            float radius=unit*(.18f+.53f*ripple);
            g.Glow(p.x,p.y,radius*1.65f,Alpha(silver,(1-ripple)*.48f));
            g.Push(p.x,p.y+unit*.29f,radius,radius*.46f);
            g.Stroke("M 1 0 C 1 -1.35 -1 -1.35 -1 0 C -1 1.35 1 1.35 1 0 Z",
                Alpha(silver,Mathf.Sin(ripple*Mathf.PI)*.83f),1.65f/radius);
            g.Pop();
        }
    }
}
