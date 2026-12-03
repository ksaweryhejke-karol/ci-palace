using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed class InkMasterLinArt : MaskableGraphic
    {
        static readonly Color Ink=Hex("203334"),Indigo=Hex("3C5664"),Jade=Hex("547D71"),
            Celadon=Hex("9FB299"),Gold=Hex("D7B579"),Ivory=Hex("F9E6BA"),
            Skin=Hex("C89473"),WarmSkin=Hex("E2B48B"),Silver=Hex("CFCCB6");
        float light,nextDraw;
        bool still;

        internal static InkMasterLinArt Mount(RectTransform host)
        {
            var art=host.gameObject.AddComponent<InkMasterLinArt>();
            art.raycastTarget=false;
            return art;
        }

        internal void Set(float bloom,bool quiet)
        {
            bloom=Mathf.Clamp01(bloom);
            if(Mathf.Abs(light-bloom)<.004f && still==quiet)return;
            light=bloom;
            still=quiet;
            SetVerticesDirty();
        }

        void Update()
        {
            if(still || Time.unscaledTime<nextDraw)return;
            nextDraw=Time.unscaledTime+.041f;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var bounds=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(bounds.xMin,bounds.yMax,0),
                Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            float time=still?0:Time.unscaledTime;
            float breath=still?0:Mathf.Sin(time*1.72f)*.67f;
            float flame=still?0:Mathf.Sin(time*5.7f)*.11f+Mathf.Sin(time*11.3f)*.04f;
            g.Push(0,0,bounds.width/112,bounds.height/112);
            g.Push(54,99);
            DrawSeat(g,light);
            DrawRobe(g,breath);
            DrawFace(g,breath,still?1:Mathf.Repeat(time+.85f,5.45f));
            DrawHands(g,breath);
            g.Push(31,-28+breath*.54f,1,1,breath*.92f);
            DrawLantern(g,light,flame);
            g.Pop();
            g.Pop();
            g.Pop();
        }

        static void DrawSeat(ValleyIllustration g,float bloom)
        {
            g.Ellipse(8,7,48,7.6f,Alpha(Ink,.29f),32);
            g.Ellipse(-2,6,40,4.35f,Alpha(Ink,.39f),28);
            g.Push(29,3,1.42f,.29f);
            g.Glow(0,0,29+bloom*21,Alpha(Gold,.32f+bloom*.30f));
            g.Pop();
            g.Shape("M -42 1 Q -32 -7 -12 -7 L 26 -6 Q 39 -5 43 2 L 37 8 Q 2 11 -39 7 Z",
                Hex("765F56"),Ink,1.18f);
            g.Fill("M -41 2 Q -14 5 14 2 Q 32 1 43 2 L 37 7 Q 7 11 -39 7 Z",Hex("9C795D"));
            g.Stroke("M -38 3 Q -8 6 36 4",Alpha(Gold,.57f),1.05f);
            for(int i=0;i<5;i++)
            {
                float x=-28+i*14;
                g.Thread(new Vector2(x,5),new Vector2(x+2,5.4f),new Vector2(x+4,5),Alpha(Ivory,.36f),.82f,3);
            }
        }

        static void DrawRobe(ValleyIllustration g,float breath)
        {
            g.Shape("M -42 -2 Q -40 -15 -25 -19 Q -10 -22 5 -19 Q 19 -23 30 -16 Q 41 -10 42 -1 Q 21 5 -10 4 Z",
                Indigo,Ink,1.24f);
            g.Fill("M -37 -5 Q -23 -11 -8 -9 Q -2 -1 -11 4 L -34 3 Z",Hex("6A8590"));
            g.Fill("M 1 -11 Q 16 -14 29 -12 Q 37 -9 40 -2 Q 22 4 8 3 Z",Hex("506E7D"));
            g.Stroke("M -37 -2 Q -22 -3 -12 -8",Alpha(Celadon,.60f),1.06f);
            g.Stroke("M 15 -2 Q 28 -3 34 -7",Alpha(Celadon,.47f),1.06f);
            g.Push(0,breath);
            g.Shape("M -35 -10 Q -27 -36 -21 -47 Q -11 -53 3 -51 Q 14 -52 23 -43 Q 31 -30 36 -11 Q 18 2 -7 0 Q -23 1 -35 -10 Z",
                Jade,Ink,1.35f);
            g.Fill("M -22 -44 Q -29 -31 -34 -13 Q -25 -4 -13 -3 L -12 -21 Q -8 -40 -17 -47 Z",Hex("34584F"));
            g.Fill("M 5 -49 Q 15 -46 21 -37 Q 27 -23 31 -13 Q 22 -6 15 -4 Q 13 -26 5 -49 Z",Hex("789881"));
            g.Stroke("M -31 -12 Q -20 -6 -10 -6 Q 11 -1 31 -12",Alpha(Gold,.77f),1.27f);
            g.Stroke("M -26 -12 Q -22 -34 -16 -39",Alpha(Celadon,.55f),1.03f);
            g.Stroke("M 24 -13 Q 23 -23 18 -34",Alpha(Celadon,.63f),1.08f);
            g.Shape("M -12 -49 L 0 -41 L 10 -49 L 18 -42 L 2 -27 L -17 -42 Z",Hex("BCC1A2"),Ink,1.12f);
            g.Shape("M -6 -45 L 1 -40 L 9 -46 L 12 -44 L 1 -31 L -11 -42 Z",Hex("E5D7AE"),Alpha(Ink,.33f),.79f);
            g.Stroke("M 15 -42 Q 8 -33 -4 -26 L -11 -12",Gold,1.36f);
            g.Stroke("M -14 -14 Q -8 -21 -5 -23",Alpha(Ivory,.61f),.9f);
            g.Shape("M -6 -19 L 0 -24 L 6 -19 L 0 -14 Z",Hex("678975"),Alpha(Gold,.84f),.84f);
            g.Pop();
        }

        static void DrawFace(ValleyIllustration g,float breath,float eyes)
        {
            g.Push(0,breath);
            g.Shape("M -16 -67 Q -17 -78 -10 -82 Q 6 -88 14 -74 Q 20 -65 15 -54 Q 11 -45 2 -47 L -10 -48 Q -18 -54 -16 -67 Z",
                Skin,Ink,1.13f);
            g.Ellipse(-15,-62,3.8f,5.65f,Skin,13);
            g.Stroke("M -17 -64 Q -16 -66 -14 -63 L -14 -60",Hex("976D60"),.84f);
            g.Fill("M -10 -66 Q -10 -74 -1 -76 Q 10 -80 14 -70 Q 17 -58 8 -53 Q -3 -55 -8 -60 Z",WarmSkin);
            g.Fill("M -15 -67 Q -15 -74 -11 -76 Q -10 -66 -9 -62 L -11 -56 L -15 -58 Z",Hex("929588"));
            g.Fill("M 10 -77 Q 16 -74 17 -68 L 15 -63 L 12 -68 Z",Hex("9B9D89"));
            g.Stroke("M -8 -68 Q -4 -71 0 -68",Silver,1.55f);
            g.Stroke("M 5 -69 Q 10 -70 13 -68",Silver,1.42f);
            if(eyes>.13f)
            {
                g.Ellipse(-3,-64,1.55f,1.39f,Ink,10);
                g.Ellipse(9,-64.7f,1.44f,1.24f,Ink,10);
                g.Ellipse(-2.7f,-64.95f,.40f,.35f,Ivory,7);
                g.Ellipse(9.3f,-65.35f,.38f,.34f,Ivory,7);
            }
            else
            {
                g.Stroke("M -5 -64 Q -3 -62 -1 -64",Ink,.74f);
                g.Stroke("M 7 -65 Q 9 -63 11 -65",Ink,.74f);
            }
            g.Stroke("M 3 -64 L 5 -58 Q 4 -57 2 -57",Hex("A47159"),.86f);
            g.Stroke("M -9 -61 Q -8 -57 -6 -55",Alpha(Hex("A77866"),.79f),.81f);
            g.Stroke("M 10 -60 Q 12 -59 13 -60",Alpha(Hex("A77866"),.73f),.80f);
            g.Ellipse(-6,-57.7f,2.1f,1.0f,Alpha(Hex("BC725D"),.42f),10);
            g.Shape("M -11 -55 Q -5 -51 1 -54 Q 6 -56 11 -55 L 13 -53 Q 8 -48 2 -47 Q -1 -40 -8 -46 Z",
                Silver,Alpha(Ink,.57f),.91f);
            g.Fill("M -5 -48 Q 0 -47 2 -47 L -1 -43 L -7 -46 Z",Hex("ABA998"));
            g.Stroke("M -3 -53 Q 2 -50 7 -53",Hex("674C49"),.92f);
            g.Stroke("M -10 -53 Q -7 -51 -4 -51",Ivory,.73f);
            g.Stroke("M 7 -53 L 11 -54",Ivory,.73f);
            g.Shape("M -20 -73 Q -21 -81 -13 -87 Q -4 -92 6 -90 Q 13 -87 18 -79 L 17 -73 Q -3 -69 -20 -73 Z",
                Hex("3F5E62"),Ink,1.21f);
            g.Fill("M -19 -75 Q -12 -78 1 -77 Q 9 -76 17 -78 L 17 -74 Q 0 -71 -19 -73 Z",Hex("75948C"));
            g.Stroke("M -18 -75 Q 1 -72 15 -76",Alpha(Gold,.69f),1.02f);
            g.Stroke("M -13 -82 Q -7 -88 -1 -88",Alpha(Celadon,.58f),1.0f);
            g.Ellipse(0,-88.2f,3.3f,1.4f,Hex("A79E7A"),11);
            g.Pop();
        }

        static void DrawHands(ValleyIllustration g,float breath)
        {
            g.Push(0,breath*.62f);
            g.Shape("M -30 -29 Q -23 -33 -18 -24 L -8 -15 L -11 -10 Q -22 -10 -30 -20 Z",
                Hex("658D80"),Ink,1.12f);
            g.Shape("M -14 -19 L -8 -21 L -5 -15 L -10 -11 L -15 -14 Z",Hex("BAC1A2"),Ink,.88f);
            g.Shape("M -11 -17 Q -8 -22 -2 -20 L 2 -17 Q 1 -13 -4 -12 L -9 -11 Z",WarmSkin,Ink,.88f);
            g.Stroke("M -5 -16 Q -1 -16 0 -18",Hex("A9755F"),.79f);
            g.Shape("M 14 -35 Q 22 -38 28 -29 L 32 -23 L 28 -18 Q 19 -19 13 -26 Z",
                Hex("6B8C77"),Ink,1.04f);
            g.Shape("M 24 -27 L 31 -29 L 34 -22 L 28 -18 L 24 -21 Z",Celadon,Ink,.86f);
            g.Shape("M 28 -30 Q 28 -35 32 -37 Q 36 -37 36 -34 L 33 -30 L 36 -29 Q 37 -25 32 -24 L 28 -25 Z",
                WarmSkin,Ink,.86f);
            g.Stroke("M 30 -29 L 34 -30",Hex("A5755C"),.69f);
            g.Pop();
        }

        static void DrawLantern(ValleyIllustration g,float bloom,float flicker)
        {
            var bronze=Hex("986E53");
            var amber=Color.Lerp(Hex("DDA665"),Hex("F7C778"),bloom);
            g.Glow(4,-2,23+bloom*16,Alpha(Gold,.33f+bloom*.40f));
            g.Glow(4,-3,14+bloom*8,Alpha(Ivory,.22f+bloom*.34f));
            g.Stroke("M -2 -10 L -2 -21 Q 3 -25 8 -21 L 8 -11",Ink,2.05f);
            g.Stroke("M -2 -12 L -2 -21 Q 3 -24 7 -21",Gold,1.05f);
            g.Shape("M -5 -13 L 13 -13 L 16 -8 L 15 11 L 10 16 L -1 16 L -7 11 L -8 -7 Z",
                amber,Ink,1.13f);
            g.Fill("M 8 -12 L 14 -8 L 13 10 L 9 14 L 7 12 Z",Hex("BE805A"));
            g.Fill("M -4 -8 L 7 -9 L 7 11 L -2 12 L -4 9 Z",Alpha(Ivory,.44f+bloom*.30f));
            g.Shape("M -9 -9 L 1 -15 L 11 -13 L 17 -8 L 14 -5 L -7 -6 Z",bronze,Ink,.93f);
            g.Stroke("M -7 -8 L 14 -7",Gold,1.12f);
            g.Stroke("M -6 -5 L -5 10 L -1 13 L 10 13 L 14 9 L 14 -4",bronze,1.26f);
            g.Stroke("M 7 -5 L 7 12",Alpha(bronze,.79f),.94f);
            g.Stroke("M -5 -1 L -1 1 L 0 4 L 4 5",Alpha(Hex("9E674E"),.71f),.76f);
            g.Push(3,5,1+flicker*.23f,1-flicker);
            g.Shape("M -2 2 Q -4 -1 -1 -4 Q 1 -7 1 -9 Q 5 -5 4 -1 Q 3 3 -2 2 Z",
                Ivory,Alpha(Gold,.87f),.64f);
            g.Pop();
            g.Shape("M -6 11 L 14 11 L 11 16 L -2 16 Z",bronze,Ink,.92f);
            g.Stroke("M -4 12 L 11 12",Alpha(Gold,.76f),1.02f);
            g.Stroke("M 4 16 L 4 20 Q 2 22 2 25",Hex("9D6357"),1.24f);
            g.Shape("M 1 24 L 5 24 L 6 28 L 1 28 Z",Hex("A76859"),Alpha(Ink,.49f),.72f);
        }
    }
}
