using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        internal InkProjection projection;
        static readonly string[] StoneTops={"E2B782","DEC18F","D7B3A4","ABCCC0","D7AB87","CDB2BA","A69DC2","9BC0C1"};
        static readonly string[] StoneShade={"A26858","9A8174","A17A80","688B8A","986659","876C92","615D88","547F8C"};
        static readonly string[] StoneLight={"F2C899","EDC999","E6C6AE","BDDBCB","F1BC90","E1B6BE","BAB0CE","B7DADA"};

        void Diorama(ValleyIllustration g)
        {
            float s=projection.HalfWidth/34;
            float slabHeight=projection.HalfHeight/16;
            if(CourtyardLight==null && state.Level.Mirrors.Length==2)
            {
                TerraceShadow(g,false);
                TerraceShadow(g,true);
            }
            else if(CourtyardLight==null)
            {
                var basePoint=At(state.Level.Width*state.Level.Height-1);
                g.Ellipse(projection.Width*.50f,Mathf.Min(606,basePoint.y+59),projection.Width*.402f,42,
                    Alpha(Hex("332B45"),.26f),48);
            }
            // Sweep diagonals back to front so lower objects cannot obscure surfaces behind them.
            for(int depth=0;depth<=state.Level.Width+state.Level.Height-2;depth++)
            for(int x=0;x<state.Level.Width;x++)
            {
                int y=depth-x;
                if(y<0 || y>=state.Level.Height)continue;
                int index=y*state.Level.Width+x;
                char tile=state.Level.Floor[index];
                if(tile=='_' || CourtyardDusk!=null && tile is ('~' or '='))continue;
                Vector2 c=At(index);
                g.Opacity=RoomLight(index);
                if(g.Opacity<=0)continue;
                g.Push(c.x,c.y,s,slabHeight);
                Slab(g,tile,x,y,index);
                g.Pop();
            }
        }

        void TerraceShadow(ValleyIllustration g,bool upper)
        {
            float left=float.MaxValue,right=float.MinValue,bottom=0;
            for(int index=0;index<state.Level.Floor.Length;index++)
            {
                if(state.Level.Floor[index]=='_' || projection.IsUpperTerrace(index)!=upper)continue;
                Vector2 c=At(index);
                left=Mathf.Min(left,c.x);right=Mathf.Max(right,c.x);bottom=Mathf.Max(bottom,c.y);
            }
            float center=(left+right)*.5f,y=bottom+(upper?111:66),width=(right-left)*.46f;
            g.Ellipse(center,y,width,35,Alpha(Hex("17273C"),.19f),42);
            g.Ellipse(center,y,width*.83f,24,Alpha(Hex("17273C"),.11f),42);
        }

        void Slab(ValleyIllustration g,char tile,int x,int y,int index)
        {
            float rise=tile=='#'?projection.WallRise(index):0;
            var top=Hex(StoneTops[theme]);
            var shade=Hex(StoneShade[theme]);
            var light=Hex(StoneLight[theme]);
            if(tile=='^')
            {
                PaintDioramaStairs(g,x,top,shade,light);
                return;
            }
            bool water=tile=='~' || tile=='=';
            bool cliffEast=x==state.Level.Width-1 || state.Level.Floor[index+1]=='_';
            bool cliffSouth=y==state.Level.Height-1 || state.Level.Floor[index+state.Level.Width]=='_';
            bool east=cliffEast || state.Level.Floor[index+1] is '~' or '=';
            bool south=cliffSouth || state.Level.Floor[index+state.Level.Width] is '~' or '=';
            bool edge=cliffEast||cliffSouth;
            bool upper=projection.IsUpperTerrace(index);
            top=Color.Lerp(top,Pale,(index*73%9)*.014f);
            if(water)
            {
                var channel=Hex(theme==6?"486B92":"5CABA4");
                g.Shape("M -34 0 L 0 -16 L 34 0 L 0 16 Z",channel,Alpha(Pale,.075f),.62f);
                g.Fill("M -34 0 L 0 -16 L 34 0 L 0 -10 L -19 0 L 0 12 Z",Alpha(Blue,.12f));
                if((x+y*3+theme)%5==0)g.Stroke("M -17 0 Q -2 -5 16 1",Alpha(Pale,.27f),1.0f);
                return;
            }
            if((cliffSouth || cliffEast) && (index+theme*3)%4==0)
                CarvedPier(g,shade,light,upper);
            if(south || rise>0)
            {
                g.Push(0,-rise);
                g.Shape(edge?(upper?"M -34 0 L 0 16 L 0 68 L -34 52 Z":"M -34 0 L 0 16 L 0 42 L -34 26 Z"):"M -34 0 L 0 16 L 0 25 L -34 9 Z",
                    shade,Alpha(Blue,.48f),.9f);
                if(edge)
                {
                    g.Stroke("M -34 6 L 0 23",Alpha(Pale,.40f),1.45f);
                    g.Stroke("M -31 19 L -3 32",Alpha(Blue,.34f),1.15f);
                    if(index%3==0)
                    {
                        g.Stroke("M -31 13 L -20 18 L -18 25 L -12 28",Alpha(Blue,.45f),.82f);
                        g.Stroke("M -27 21 L -14 28",Alpha(light,.34f),.72f);
                    }
                    if(upper)g.Stroke("M -33 41 L -1 55",Alpha(Gold,.44f),1.15f);
                }
                g.Pop();
            }
            if(east || rise>0)
            {
                g.Push(0,-rise);
                g.Shape(edge?(upper?"M 0 16 L 34 0 L 34 52 L 0 68 Z":"M 0 16 L 34 0 L 34 26 L 0 42 Z"):"M 0 16 L 34 0 L 34 9 L 0 25 Z",
                    Color.Lerp(shade,Blue,.30f),Alpha(Blue,.42f),.9f);
                if(edge)g.Stroke("M 0 23 L 34 6",Alpha(Pale,.35f),1.20f);
                if(edge && upper)g.Stroke("M 0 57 L 34 41",Alpha(Gold,.32f),1.1f);
                g.Pop();
            }
            g.Push(0,-rise);
            var face=tile=='#'?Color.Lerp(shade,Hex(theme==6?"645C7F":theme is 1 or 3 or 7?"46756C":"9B695C"),.63f):top;
            g.Shape("M -34 0 L 0 -16 L 34 0 L 0 16 Z",face,Alpha(shade,tile=='#'?.57f:.33f),.72f);
            g.Stroke("M -32 -1 L 0 -16 L 29 -2",Alpha(Pale,tile=='#'?.54f:.40f),1.02f);
            if(tile=='#')
            {
                g.Stroke("M -26 1 L 0 -11 L 25 1 L 0 13 Z",Alpha(light,.34f),1.08f);
                g.Stroke("M -33 0 L 0 16 L 33 0",Alpha(Blue,.62f),1.4f);
                if(index%5==1)g.Stroke("M -9 1 L 0 -4 L 9 1",Alpha(Pale,.37f),1.1f);
            }
            int edgeRun=x==0?y+4:x;
            if((x==0 || y==0) && tile=='#' && (edgeRun+theme)%6==2)
            {
                g.Push(0,-2);
                if(theme is 1 or 3)Willow(g,shade);
                else Post(g,shade,light,(x+y+theme)%2==0,theme);
                g.Pop();
            }
            else if(tile=='#' && index%7==3)
            {
                g.Shape("M -12 1 L 0 -5 L 12 1 L 0 7 Z",shade,Alpha(Pale,.55f),1);
                g.Stroke("M -6 1 L 0 -2 L 6 1",Alpha(Pale,.72f),1.2f);
            }
            if(tile=='.' && index%12==4)
            {
                g.Shape("M -7 0 L 0 -4 L 8 0 L 0 4 Z",Alpha(light,.34f),Alpha(shade,.24f),1);
                g.Stroke("M -3 0 L 4 0",Alpha(shade,.42f),.75f);
            }
            else if(tile=='.' && (index+theme*3)%11==1)
            {
                g.Stroke("M -22 2 L -12 -3 L -4 -1 L 3 -5",Alpha(shade,.32f),.73f);
                g.Stroke("M -13 -2 L -7 2",Alpha(Pale,.36f),.63f);
            }
            if(tile=='#' && (cliffSouth || cliffEast) && (index+theme)%9==2)
                WallPlant(g,theme is 1 or 3 or 7);
            if(y>0 && state.Level.Floor[index-state.Level.Width]=='#' && tile!='#')
                g.Shape("M -2 -15 L 29 -1 L 23 2 L -10 -10 Z",Alpha(Blue,.20f),Alpha(Blue,.06f),1.0f);
            g.Pop();
        }

        void PaintDioramaStairs(ValleyIllustration g,int column,Color top,Color shade,Color light)
        {
            float center=projection.CourtRise((float)column);
            for(int step=0;step<3;step++)
            {
                float start=step/3f;
                float height=projection.CourtRise(column-.5f+start+1/6f);
                float shift=(height-center)*31.2f;
                g.Push(-34+34*start,16*start-shift);
                g.Shape("M 0 0 L 34 -16 L 45.34 -10.66 L 11.34 5.34 Z",
                    Color.Lerp(top,light,.10f+height*.14f),Alpha(shade,.87f),.8f);
                g.Shape("M 11.34 5.34 L 45.34 -10.66 L 45.34 -3.1 L 11.34 12.9 Z",
                    Color.Lerp(shade,Blue,.21f),Alpha(Ink,.34f),.8f);
                g.Stroke("M 12 5 L 44.6 -10.3",Alpha(Pale,.63f),1.35f);
                g.Pop();
            }
        }

        static void WallPlant(ValleyIllustration g,bool wet)
        {
            var leaf=Hex(wet?"43726E":"806858");
            var light=Hex(wet?"A9C6A0":"D5A573");
            g.Ellipse(4,4,10,3.8f,Alpha(Blue,.30f),13);
            g.Stroke("M -2 5 Q -1 -4 -8 -9",leaf,1.3f);
            g.Stroke("M -1 5 Q 5 -4 9 -6",leaf,1.3f);
            g.Fill("M -4 -3 Q -11 -3 -12 -9 Q -5 -11 -4 -3 Z",leaf);
            g.Fill("M 3 0 Q 3 -8 12 -9 Q 11 -3 3 0 Z",light);
            g.Fill("M -2 -1 Q -5 -7 0 -12 Q 4 -8 -2 -1 Z",light);
        }

        static void CarvedPier(ValleyIllustration g,Color shade,Color light,bool upper)
        {
            g.Push(8,upper?54:29,1,upper?1.18f:.86f);
            g.Fill("M -19 -7 L 2 3 L 20 -6 L 17 26 L 3 36 L -14 27 Z",Color.Lerp(shade,Blue,.52f));
            g.Fill("M -19 -7 L 2 3 L 3 36 L -14 27 Z",shade);
            g.Stroke("M -14 8 L 2 15 L 17 8",Alpha(light,.52f),1.1f);
            g.Stroke("M -13 21 L 3 28 L 16 21",Alpha(Pale,.32f),.9f);
            g.Pop();
        }

        static void Post(ValleyIllustration g,Color shade,Color light,bool large,int scene)
        {
            float scale=large?1.04f:.72f;
            g.Push(0,0,scale,scale);
            g.Ellipse(9,8,27,6,Alpha(Blue,.28f),20);
            g.Shape("M -20 2 L 0 -8 L 20 2 L 0 12 Z",shade,light,1.0f);
            g.Shape("M -13 1 L -13 -38 L 0 -32 L 0 8 Z",light,Alpha(Blue,.54f),.85f);
            g.Shape("M 0 8 L 0 -32 L 14 -39 L 14 1 Z",shade,Alpha(Blue,.53f),.85f);
            g.Fill("M -9 -7 L -9 -24 Q -7 -31 -4 -24 L -4 -4 Z",Hex("50637A"));
            g.Stroke("M -8 -22 L -8 -9",Alpha(Gold,.70f),1.1f);
            var roof=Hex(scene is 6 or 7?"566D86":scene is 2 or 5?"A85D73":"B7574B");
            g.Shape("M -25 -34 Q -17 -36 -13 -43 Q -6 -45 0 -54 Q 6 -45 14 -43 Q 19 -36 26 -36 Q 15 -31 0 -23 Q -14 -26 -25 -34 Z",
                roof,Alpha(Blue,.72f),1.25f);
            g.Fill("M 0 -54 Q 6 -45 14 -43 Q 19 -36 26 -36 L 0 -23 Q 4 -39 0 -54 Z",Color.Lerp(roof,Blue,.46f));
            g.Stroke("M -24 -34 Q -9 -29 0 -24 L 25 -36",Alpha(Gold,.85f),1.4f);
            g.Ellipse(0,-54,2.4f,2.4f,Gold,11);
            if(scene is 0 or 4 or 7)
            {
                g.Stroke("M -13 -14 L 0 -8 L 14 -15",Alpha(Pale,.56f),.86f);
                g.Stroke("M -13 -11 L 0 -5 L 14 -12",Alpha(Pale,.36f),.86f);
                g.Stroke("M 3 -31 L 3 -22 L 9 -25 L 9 -34",Alpha(Gold,.55f),1.0f);
            }
            g.Pop();
        }

        static void Willow(ValleyIllustration g,Color shade)
        {
            g.Ellipse(8,5,24,7,Alpha(Blue,.21f),25);
            g.Shape("M -6 3 Q -3 -20 1 -37 L 5 -34 Q 3 -11 1 4 Z",shade,Alpha(Blue,.67f),1.1f);
            g.Shape("M -26 -29 Q -24 -50 -9 -50 Q 6 -64 16 -45 Q 27 -40 26 -20 Q 15 -31 8 -24 Q 1 -16 -12 -26 Z",
                Hex("639A80"),Alpha(Blue,.62f),1.0f);
            g.Shape("M -23 -33 Q -22 -45 -11 -47 Q 3 -57 13 -46 Q 5 -39 -1 -43 Q -14 -31 -23 -33 Z",
                Hex("9FC195"),Alpha(Pale,.34f),.85f);
            g.Stroke("M -12 -38 Q -16 -28 -15 -19",Alpha(Gold,.45f),1.0f);
            g.Stroke("M 11 -36 Q 18 -25 17 -17",Alpha(Pale,.45f),1.0f);
        }

        void DioramaObject(ValleyIllustration g,char tile,int index)
        {
            float t=still?0:Time.unscaledTime;
            if(InkLevel.IsPlate(tile))
            {
                WordLanding(g,tile,true,t);
                return;
            }
            if(tile=='+' || tile==':')
            {
                char seal=tile=='+'?'D':'E';
                float slide=RuleLight(seal,.32f);
                g.Thread(new Vector2(-5,6),new Vector2(17,9),new Vector2(26,12),Alpha(Blue,.24f),8,5);
                g.Push(0,-8,.86f,.86f);
                Gate(g,slide,tile==':');
                g.Pop();
                return;
            }
            if(tile is '!' or '*' or 'X' or 'O')Object(g,tile);
            if(tile=='#' && index%17==2)
            {
                float q=3*Mathf.Sin(t*.91f+index);
                g.Glow(-5+q,-20,12,Alpha(Gold,.34f));
                g.Ellipse(-5+q,-20,1.55f,1.3f,Gold,10);
            }
        }

        void DioramaWaterline(ValleyIllustration g,int index)
        {
            if((index+theme)%3!=0)return;
            float t=still?0:Time.unscaledTime;
            float u=Mathf.Repeat(index*.21f+t*.48f,1);
            g.Thread(new Vector2(-20+4*u,2),new Vector2(-2,6-4*u),new Vector2(22,0),
                Alpha(Pale,Mathf.Sin(u*Mathf.PI)*.50f),1.25f,8);
        }
    }

    internal sealed class InkHorizon : MaskableGraphic
    {
        static readonly string[] Ambient={"C2947B","8CB7A6","C78E9E","86ACA9","C88772","9E88A9","66608A","608A9F"};
        static readonly string[] Shadows={"32304B","304A59","523B59","254552","593847","403957","292842","213746"};
        int palette;
        bool still;
        float last;
        internal static void Mount(RectTransform host,int scene,bool quiet)
        {
            var art=host.gameObject.AddComponent<InkHorizon>();
            art.palette=scene;
            art.still=quiet;
            art.raycastTarget=false;
        }

        void Update()
        {
            if(still || Time.unscaledTime-last<.12f)return;
            last=Time.unscaledTime;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(r.xMin,r.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),
                Mathf.Abs(rectTransform.lossyScale.x));
            var dusk=Hex(Ambient[palette]);
            var shade=Hex(Shadows[palette]);
            var glow=palette is 6 or 7?Hex("B9D2D7"):Hex("F8C492");
            g.Quad(0,0,r.width,r.height,Color.Lerp(shade,InkArt.Night,.36f));
            g.Push((r.width-1440)*.5f,(r.height-810)*.5f+105,1.46f,1f);
            g.Push(366,248,1.54f,1.13f);
            g.Glow(0,0,500,Alpha(dusk,.91f));
            g.Glow(-111,-36,327,Alpha(glow,.67f));
            g.Pop();
            float sunX=palette switch {1 or 3=>723,4=>780,5=>711,_=>831};
            float t=still?0:Time.unscaledTime;
            g.Push(sunX,104,.82f,1.17f);
            g.Glow(0,0,158,Alpha(glow,.49f));
            g.Ellipse(0,0,49,49,Alpha(glow,.81f),71);
            g.Glow(-9,-12,75,Alpha(InkArt.Pale,.44f));
            g.Pop();
            PaintCloud(g,sunX-105+Mathf.Sin(t*.11f)*17,127,.72f,glow,.42f);
            PaintCloud(g,170+Mathf.Sin(t*.10f+1)*32,117,.61f,glow,.24f);
            DistantPeaks(g,dusk,shade);
            g.Fill("M -70 315 Q 39 252 96 272 Q 147 282 185 263 Q 243 235 299 270 Q 339 277 380 295 Q 491 324 584 277 Q 627 244 666 254 Q 758 227 814 224 Q 900 217 1060 271 L 1060 1160 L -70 1160 Z",
                Alpha(Color.Lerp(dusk,shade,.29f),.48f));
            g.Fill("M -70 398 Q 54 368 99 315 L 153 300 L 202 322 L 244 316 Q 323 369 406 365 Q 475 375 540 343 Q 650 309 728 341 Q 838 298 1060 256 L 1060 1160 L -70 1160 Z",
                Alpha(Color.Lerp(dusk,shade,.72f),.61f));
            g.Fill("M -70 491 Q 14 460 72 433 Q 121 411 187 429 Q 247 430 286 457 Q 471 535 595 475 Q 738 408 815 393 Q 931 383 1060 425 L 1060 1160 L -70 1160 Z",
                Alpha(Color.Lerp(dusk,shade,.65f),.66f));
            for(int i=0;i<4;i++)
                PaintCloud(g,25+i*302+Mathf.Sin(t*.14f+i*.9f)*39,383+i*41,1.15f,glow,.30f);
            g.Fill("M -70 637 Q 22 610 119 573 Q 216 554 316 607 Q 360 626 425 627 Q 563 643 684 581 Q 784 530 861 551 Q 978 573 1060 518 L 1060 1160 L -70 1160 Z",
                Alpha(shade,.72f));
            g.Stroke("M -20 633 Q 90 602 181 585 Q 269 584 306 608",Alpha(glow,.11f),1.2f);
            g.Stroke("M 657 599 Q 724 559 782 554 Q 847 553 913 571",Alpha(glow,.12f),1.1f);
            // Small skyline ruins show scale without competing with the playable architecture.
            for(int i=0;i<3;i++)
            {
                float x=(i==0?66:i==1?751:896)+(palette%3)*15;
                float y=(i==0?378:i==1?321:334)+palette%2*47;
                g.Push(x,y,.76f+i*.21f,.83f+i*.18f);
                var stone=Alpha(Color.Lerp(shade,dusk,.44f),.58f);
                var edge=Alpha(Color.Lerp(shade,dusk,.72f),.57f);
                g.Fill("M -21 3 L -23 -12 L -12 -18 L -10 -41 L 0 -49 L 10 -41 L 12 -18 L 23 -12 L 21 3 L 0 9 Z",stone);
                g.Fill("M 0 -49 L 10 -41 L 12 -18 L 23 -12 L 21 3 L 0 9 Z",edge);
                g.Stroke("M -20 -10 L 0 -3 L 20 -10",Alpha(glow,.23f),.85f);
                g.Pop();
            }
            if(palette is 1 or 3 or 7)
            {
                for(int i=0;i<7;i++)
                {
                    float x=82+i*119+18*Mathf.Sin(t*.27f+i),y=473+24*i;
                    g.Thread(new Vector2(x-68,y),new Vector2(x-18,y+4),new Vector2(x+46,y),
                        Alpha(glow,.16f),1.35f,12);
                }
            }
            else
            {
                for(int i=0;i<5;i++)
                {
                    float u=t*.032f+i*.001f;
                    float x=764+i*23+103*Mathf.Sin(u),y=177+i%3*13+i*3;
                    g.Push(x,y,.70f+i*.10f,.74f+Mathf.Sin(t*2.7f+i*1.3f)*.38f);
                    g.Stroke("M -7 0 Q -2 -5 0 0 Q 3 -5 7 -1",Alpha(shade,.60f),1.25f);
                    g.Pop();
                }
            }
            for(int i=0;i<43;i++)
            {
                float x=Mathf.Repeat(i*.3543f+t*(.004f+i%4*.002f),1)*992;
                float y=33+Mathf.Repeat(i*.7177f,1)*490;
                g.Ellipse(x,y,i%6==0?1.8f:1,1,Alpha(InkArt.Pale,.25f+(i%3)*.10f),8);
            }
            g.Pop();
        }

        static void PaintCloud(ValleyIllustration g,float x,float y,float scale,Color color,float opacity)
        {
            g.Push(x,y,scale,scale);
            g.Push(30,0,2.1f,.19f);
            g.Glow(0,0,122,Alpha(color,opacity*.62f));
            g.Pop();
            g.Fill("M -162 6 Q -87 -1 -55 -13 Q -30 -19 -13 -14 Q 4 -14 24 -19 Q 46 -20 65 -9 Q 91 -8 115 -5 Q 144 -3 177 2 Q 115 10 69 9 Q 19 15 -26 11 Q -80 11 -162 6 Z",
                Alpha(color,opacity*.33f));
            g.Stroke("M -98 5 Q -53 4 -18 1 Q 18 2 44 -1 Q 74 -1 114 3",Alpha(color,opacity*.57f),.85f);
            g.Pop();
        }

        void DistantPeaks(ValleyIllustration g,Color dusk,Color shade)
        {
            var far=Alpha(Color.Lerp(dusk,shade,.45f),.60f);
            var nearer=Alpha(Color.Lerp(dusk,shade,.63f),.67f);
            if(palette is 1 or 3 or 7)
            {
                // This stretch of the garden sits above flooded karst valleys.
                g.Fill("M -38 292 L -11 240 Q 35 237 56 160 L 76 129 L 91 136 Q 113 181 127 202 L 153 197 L 178 262 Q 212 285 276 305 L 300 376 L -38 376 Z",nearer);
                g.Fill("M 623 340 Q 722 275 759 263 L 781 211 L 801 189 L 826 211 L 839 258 L 865 249 Q 900 182 931 169 L 951 191 Q 983 250 1025 258 L 1030 393 L 623 393 Z",far);
                g.Fill("M -14 324 Q 37 312 77 310 Q 116 313 139 328 Q 56 342 -14 338 Z",Alpha(dusk,.31f));
                g.Fill("M 844 309 Q 933 285 1007 300 L 1020 318 Q 956 314 889 326 Z",Alpha(dusk,.29f));
                return;
            }
            g.Fill("M -38 291 L 24 245 L 83 230 L 132 188 L 177 175 L 225 214 L 254 204 L 296 252 L 341 267 L 386 329 L 386 370 L -38 370 Z",nearer);
            g.Fill("M 654 315 L 701 259 L 746 241 L 805 183 L 827 174 L 867 214 L 891 208 L 945 222 L 1010 270 L 1048 285 L 1048 370 L 654 370 Z",far);
            g.Fill("M 24 245 L 83 230 L 132 188 L 177 175 L 149 206 L 107 225 L 93 251 L 48 259 L -4 287 Z",Alpha(dusk,.27f));
            g.Fill("M 746 241 L 805 183 L 827 174 L 812 214 L 788 230 L 787 246 L 737 277 Z",Alpha(dusk,.32f));
        }
    }
}
