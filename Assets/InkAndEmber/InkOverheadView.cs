using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        static readonly Vector2Int[] OverheadEdges={Vector2Int.down,Vector2Int.right,Vector2Int.up,Vector2Int.left};

        void PaintOverheadGround(ValleyIllustration g,VertexHelper mesh)
        {
            Color limestone=Hex(StoneTops[theme]);
            Color quarry=Hex(StoneShade[theme]);
            Color light=Hex(StoneLight[theme]);
            Color clay=Color.Lerp(quarry,Night,.43f);
            Color mortar=Color.Lerp(quarry,Ink,.49f);
            var shadow=Alpha(Night,.21f);

            // A second pass draws only the walking surface, so overhanging foundations never cover a path.
            for(int tile=0;tile<state.Level.Floor.Length;tile++)
            {
                char mark=state.Level.Floor[tile];
                g.Opacity=RoomLight(tile);
                if(mark=='_' || g.Opacity<=0 || CourtyardDusk!=null && mark is ('~' or '='))continue;
                Vector2 point=projection.Point(tile);
                float height=projection.IsUpperTerrace(tile)?17:10;
                g.Push(point.x,point.y,unit/68,unit/68);
                g.Quad(-32,-32+height,69,69,shadow);
                if(OverheadNeighbor(tile,2)=='_')
                {
                    g.Quad(-34,29,68,height+5,clay);
                    g.Quad(-34,35,68,1.15f,Alpha(light,.34f));
                    g.Quad(-34,39,68,1.15f,Alpha(Night,.44f));
                    if(height>10)g.Quad(-34,47,68,1.15f,Alpha(light,.26f));
                }
                if(OverheadNeighbor(tile,1)=='_')g.Quad(32,-33,3.8f,68,mortar);
                g.Pop();
            }

            for(int tile=0;tile<state.Level.Floor.Length;tile++)
            {
                char mark=state.Level.Floor[tile];
                if(mark=='_' || CourtyardDusk!=null && mark is ('~' or '='))continue;
                var point=projection.Point(tile);
                g.Opacity=RoomLight(tile);
                if(g.Opacity<=0)continue;
                g.Push(point.x,point.y,unit/68,unit/68);
                if(mark is '~' or '=')PaintOverheadCanal(g,tile);
                else if(mark=='#')PaintOverheadWall(g,tile,limestone,quarry,light,mortar);
                else if(mark=='^')PaintOverheadStairs(g,tile,quarry,light,mortar);
                else PaintOverheadPaving(g,tile,mark,limestone,quarry,light,mortar);
                g.Pop();
            }
        }

        void PaintOverheadStairs(ValleyIllustration g,int tile,Color quarry,Color light,Color mortar)
        {
            g.Quad(-34,-34,68,68,mortar);
            for(int step=0;step<3;step++)
            {
                float x=-31+step*21;
                float tier=projection.CourtRise(tile%state.Level.Width+(step-1)*.33f)/1.44f;
                var stone=Color.Lerp(quarry,light,.37f+tier*.26f);
                g.Quad(x,-28,20,56,stone);
                g.Quad(x,-28,1.65f,56,Alpha(light,.76f));
                g.Quad(x+18,-28,1.8f,56,Alpha(Ink,.39f));
            }
            g.Stroke("M -32 -30 L 31 -30",Alpha(light,.78f),2);
            g.Stroke("M -32 30 L 31 30",Alpha(light,.55f),2);
            g.Stroke("M -4 -6 L 3 0 L -4 6",Alpha(light,.45f),1.25f);
        }

        char OverheadNeighbor(int index,int edge)
        {
            int next=state.Level.Next(index,OverheadEdges[edge]);
            return next<0?'_':state.Level.Floor[next];
        }

        void PaintOverheadPaving(ValleyIllustration g,int tile,char mark,Color limestone,Color quarry,Color light,Color mortar)
        {
            float seam=(tile*37+theme*11)%23/22f;
            Color warm=Color.Lerp(limestone,seam>.42f?light:quarry,Mathf.Abs(seam-.42f)*.39f);
            if(projection.IsUpperTerrace(tile))warm=Color.Lerp(warm,Hex("BCC8BE"),.24f);
            g.Quad(-34,-34,68,68,Color.Lerp(warm,mortar,.27f));
            g.Shape("M -30 -32 L 26 -32 L 32 -27 L 32 29 L 29 32 L -28 32 L -32 28 L -32 -28 Z",
                warm,Alpha(quarry,.40f),.8f);
            g.Fill("M -30 -30 L 27 -30 L 31 -26 L 29 -23 L 25 -27 L -27 -27 L -30 -22 Z",Alpha(light,.44f));
            g.Stroke("M -31 25 L -27 30 L 28 30 L 30 27 L 30 -25",Alpha(quarry,.37f),1.25f);

            for(int edge=0;edge<4;edge++)
            {
                char other=OverheadNeighbor(tile,edge);
                if(other!='#' && other!='_')continue;
                g.Push(0,0,1,1,edge*90);
                if(other=='#')
                {
                    g.Quad(-31,-31,62,4,Alpha(mortar,.16f));
                    g.Quad(-31,-27,62,3,Alpha(mortar,.08f));
                }
                else g.Stroke("M -29 -31 L 29 -31",Alpha(light,.72f),1.4f);
                g.Pop();
            }

            if(mark!='.')return;
            float angle=(tile*23%7-3)*22;
            g.Push(0,0,1,1,angle);
            if(tile%4==0)
            {
                g.Fill("M -24 9 Q -8 3 -2 6 Q 11 2 23 -6 Q 12 4 4 11 Q -9 12 -23 13 Z",Alpha(light,.34f));
                g.Stroke("M -20 11 Q -10 8 -4 9 Q 8 7 15 1",Alpha(quarry,.30f),.86f);
            }
            else if(tile%5==1)
            {
                g.Stroke("M -15 -10 L -10 -3 L 0 0 L 4 8 L 15 11",Alpha(quarry,.26f),.9f);
                g.Stroke("M 1 1 L 7 -1 L 11 2",Alpha(light,.57f),.78f);
            }
            if(tile%7==3)
            {
                g.Shape("M -4 -1 L 0 -4 L 4 -1 L 0 3 Z",Alpha(light,.71f),Alpha(quarry,.33f),.8f);
            }
            g.Pop();
            for(int j=0;j<3;j++)
            {
                float x=(tile*29+j*17)%49-24,y=(tile*37+j*23)%49-24;
                g.Ellipse(x,y,.8f+j*.14f,.54f,Alpha(j==1?light:quarry,.38f),6);
            }
        }

        void PaintOverheadWall(ValleyIllustration g,int tile,Color limestone,Color quarry,Color light,Color mortar)
        {
            bool river=theme is 1 or 3 or 7;
            Color trim=Color.Lerp(quarry,river?Hex("416A61"):Hex("88574B"),.46f);
            Color cap=Color.Lerp(trim,limestone,.13f);
            if(projection.IsUpperTerrace(tile))cap=Color.Lerp(cap,Hex("608080"),.30f);
            g.Quad(-34,-34,68,68,mortar);
            g.Shape("M -32 -30 L 29 -30 L 32 -27 L 32 27 L 29 30 L -29 30 L -32 27 Z",cap,Alpha(Ink,.49f),1.25f);
            g.Fill("M -32 23 L 32 23 L 31 30 L 28 33 L -27 33 L -31 30 Z",Color.Lerp(trim,Ink,.26f));
            g.Stroke("M -29 28 L 28 28",Alpha(light,.30f),1.18f);
            g.Stroke("M -28 19 L 26 19 L 27 -25 L -27 -25 L -27 19 Z",Alpha(light,.45f),1.15f);
            g.Stroke("M -32 21 L -32 -26 L -28 -30 L 28 -30",Alpha(light,.62f),1.25f);
            g.Stroke("M -31 31 L 29 31 L 32 26",Alpha(Night,.55f),1.4f);

            int openEdges=0,orientation=-1;
            for(int edge=0;edge<4;edge++)
            {
                if(OverheadNeighbor(tile,edge)!='_')continue;
                orientation=edge;
                openEdges++;
            }
            if(openEdges>1 || openEdges==1 && (tile+theme)%9==2)
            {
                OverheadPavilion(g,theme,mortar,light);
            }
            else if(openEdges==1 && (tile*5+theme)%7<3)
            {
                g.Push(0,-2,.94f,.94f,orientation*90+tile%3*13);
                OverheadPlant(g,river,light,trim,tile);
                g.Pop();
            }
            else if((tile+theme)%3!=0)
            {
                g.Shape("M 0 -14 L 14 -2 L 0 11 L -14 -2 Z",Alpha(trim,.70f),Alpha(light,.50f),1.15f);
                g.Stroke("M -8 -2 L 0 -9 L 8 -2 L 0 5",Alpha(light,.47f),1.05f);
                if(tile%4==0)g.Ellipse(0,-2,2.4f,2.4f,Alpha(light,.77f),11);
            }
        }

        static void OverheadPavilion(ValleyIllustration g,int palette,Color shadow,Color light)
        {
            Color roof=Hex(palette is 1 or 3 or 7?"477A72":palette is 6?"696683":"AB6253");
            g.Ellipse(8,7,23,19,Alpha(Night,.25f),21);
            g.Shape("M -21 -16 L 16 -16 L 21 -10 L 21 17 L -17 17 L -21 12 Z",shadow,Alpha(light,.52f),1.1f);
            g.Shape("M -23 -23 L -11 -19 L 14 -20 L 22 -23 L 19 -12 L 18 12 L 21 20 L 11 16 L -14 17 L -22 21 L -19 11 L -19 -13 Z",roof,Ink,1.30f);
            g.Fill("M 0 -3 L 22 -23 L 19 -12 L 18 12 L 21 20 Z",Color.Lerp(roof,Ink,.39f));
            g.Fill("M -23 -23 L 0 -3 L -22 21 L -19 11 L -19 -13 Z",Color.Lerp(roof,Pale,.18f));
            g.Stroke("M -21 -20 L 0 -3 L 20 -20",Alpha(light,.79f),1.3f);
            g.Stroke("M -20 19 L 0 -3 L 18 17",Alpha(light,.54f),1.15f);
            g.Stroke("M -14 -17 Q -11 -13 -10 -8",Alpha(light,.31f),.85f);
            g.Stroke("M 9 10 L 13 14",Alpha(light,.31f),.85f);
            g.Ellipse(0,-3,3,2.6f,Gold,12);
        }

        static void OverheadPlant(ValleyIllustration g,bool wet,Color light,Color shade,int tile)
        {
            var leaf=Hex(wet?"4A7B68":"797655");
            var tip=Hex(wet?"A6C39A":"AEAB71");
            g.Ellipse(5,6,25,17,Alpha(Night,.23f),20);
            g.Shape("M -24 -15 L 21 -18 L 25 -12 L 23 14 L -23 15 Z",shade,Alpha(light,.43f),1.11f);
            g.Shape("M -19 -12 L 19 -14 L 20 9 L -19 11 Z",Color.Lerp(shade,Night,.43f),Alpha(Ink,.42f),.8f);
            g.Fill("M 1 4 Q -18 6 -17 -7 Q -15 -13 -5 -11 Q 3 -23 12 -20 Q 23 -17 16 -10 Q 25 -8 18 2 Q 14 7 1 4 Z",leaf);
            g.Fill("M -3 2 Q -16 2 -14 -9 Q -9 -12 -3 -7 Q 2 -18 11 -18 Q 18 -15 12 -10 Q 10 0 -3 2 Z",tip);
            g.Fill("M -4 -3 Q -2 -10 3 -12 Q 3 -6 -2 -2 Z",Alpha(light,.54f));
            g.Fill("M 4 2 Q 6 -4 13 -7 Q 15 -4 10 1 Z",Color.Lerp(leaf,tip,.50f));
            g.Stroke("M -12 1 Q -5 -4 4 -3 L 11 -12",Alpha(light,.67f),1.18f);
            if(!wet || tile%3==2)
            {
                g.Ellipse(12,1,2.2f,2.2f,Hex("D48D64"),9);
                g.Ellipse(-9,-7,1.75f,1.75f,Hex("D5B476"),9);
            }
        }

        void PaintOverheadCanal(ValleyIllustration g,int tile)
        {
            Color deep=Hex(theme==6?"2F5572":"356969");
            Color surface=Hex(theme==6?"75A5AE":"8BBCAF");
            g.Quad(-34,-34,68,68,deep);
            float drift=(tile/state.Level.Width*17+theme*3)%11-5;
            g.Push(0,drift);
            g.Fill("M -34 -20 Q -13 -27 9 -21 Q 26 -17 34 -20 L 34 -13 Q 12 -8 -8 -16 Q -24 -21 -34 -13 Z",
                Alpha(surface,.16f));
            g.Stroke("M -34 17 Q -18 19 -5 16 Q 6 13 16 16 Q 25 19 34 17",Alpha(surface,.39f),1.25f);
            if(tile%4!=3)g.Stroke("M -17 4 Q -6 0 4 2 L 17 2",Alpha(Pale,.25f),.96f);
            g.Pop();
            for(int edge=0;edge<4;edge++)
            {
                char other=OverheadNeighbor(tile,edge);
                if(other is '~' or '=' or '_')continue;
                g.Push(0,0,1,1,edge*90);
                g.Quad(-34,-34,68,3.2f,Color.Lerp(deep,Night,.48f));
                g.Quad(-34,-31,68,4.0f,Alpha(Night,.23f));
                g.Stroke("M -32 -27 Q -15 -23 1 -26 Q 14 -28 32 -26",Alpha(surface,.53f),1.12f);
                if((tile+edge)%6==2 && state.Level.Floor[tile]!='=')
                {
                    g.Push(-20,-24,.72f,.72f);
                    g.Shape("M -10 0 Q -9 -6 -3 -5 Q 0 -2 -1 0 Q 3 2 7 0 Q 8 5 0 7 Q -8 8 -10 0 Z",deep,surface,1.12f);
                    g.Stroke("M -8 1 L -4 3 L 1 3",Alpha(Pale,.45f),.87f);
                    g.Pop();
                }
                g.Pop();
            }
        }
    }

    internal sealed class InkOverheadHorizon : MaskableGraphic
    {
        int palette;

        internal static void Mount(RectTransform host,int scene,bool quiet)
        {
            var art=host.gameObject.AddComponent<InkOverheadHorizon>();
            art.palette=scene;
            art.raycastTarget=false;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),
                Mathf.Abs(rectTransform.lossyScale.x));
            var color=palette switch
            {
                1 or 3=>Hex("477977"),2 or 5=>Hex("7D5B74"),6=>Hex("605780"),7=>Hex("4C727F"),_=>Hex("865E54")
            };
            var ink=Color.Lerp(InkArt.Night,color,.19f);
            var light=Color.Lerp(InkArt.Gold,color,.38f);
            g.Quad(0,0,rect.width,rect.height,ink);
            g.Push(0,0,rect.width/1440,rect.height/810);
            g.Push(730,438,1.46f,.64f);
            g.Glow(0,0,650,Alpha(color,.80f));
            g.Pop();
            g.Push(1292,281,.87f,1);
            g.Glow(0,0,323,Alpha(light,.19f));
            g.Pop();
            g.Fill("M -107 851 L -36 551 Q 107 547 186 600 Q 234 632 319 660 Q 501 715 581 835 Z",Alpha(color,.30f));
            g.Fill("M 1470 168 Q 1300 186 1224 272 Q 1178 335 1257 422 Q 1326 492 1346 641 L 1451 781 Z",Alpha(color,.36f));
            g.Fill("M -82 654 Q 32 596 104 648 Q 193 702 283 711 Q 390 729 443 839 L -125 852 Z",Alpha(InkArt.Night,.40f));
            g.Fill("M 1471 234 Q 1363 231 1309 309 Q 1283 350 1338 409 Q 1418 478 1455 587 Z",Alpha(InkArt.Night,.35f));
            g.Stroke("M -54 592 Q 52 567 130 617 Q 196 657 302 682 Q 454 722 524 814",Alpha(light,.18f),1.1f);
            g.Stroke("M -47 663 Q 24 637 94 678 Q 160 717 259 732 Q 370 755 406 827",Alpha(light,.16f),1.05f);
            g.Stroke("M 1459 202 Q 1341 203 1268 285 Q 1211 353 1303 432 Q 1395 518 1428 694",Alpha(light,.19f),1.15f);
            g.Stroke("M 1467 265 Q 1381 274 1348 318 Q 1318 368 1396 432 L 1455 489",Alpha(light,.12f),1.1f);
            for(int i=0;i<40;i++)
            {
                float x=i*193.12f%1440,y=(i*283.93f+113)%738;
                float size=i%7==0?1.6f:.8f;
                g.Ellipse(x,y,size,size*.78f,Alpha(light,.09f+(i%6)*.022f),8);
            }
            g.Pop();
        }
    }
}
