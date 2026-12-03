using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        void MountCourtyardScenery(int theme)
        {
            var scenery=Box(page,"Garden beyond the courtyard",0,208,W,H-208)
                .gameObject.AddComponent<InkCourtyardScenery>();
            scenery.Theme=theme;
            scenery.raycastTarget=false;
        }
    }

    internal sealed class InkCourtyardScenery : MaskableGraphic
    {
        internal int Theme;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            var atmosphere=Theme switch
            {
                1 or 3=>Hex("4A7975"),
                2 or 5=>Hex("82617C"),
                6=>Hex("777099"),
                7=>Hex("527D84"),
                _=>Hex("927264")
            };
            var stone=Color.Lerp(atmosphere,InkArt.Night,.35f);
            var cool=Color.Lerp(atmosphere,Hex("88A2A0"),.47f);
            var warm=Color.Lerp(atmosphere,Hex("D3B991"),.38f);
            float rise=Theme is 1 or 3 or 7?10:0;
            g.Push(0,0,rect.width/1440,rect.height/602);

            // Far islands are irregular silhouettes, clear of the playable tile grid.
            g.Fill("M 0 165 Q 54 143 96 151 Q 159 175 208 156 Q 270 138 340 177 Q 271 183 211 187 Q 107 203 0 194 Z",Alpha(atmosphere,.22f));
            g.Fill("M 1440 83 Q 1380 70 1341 83 Q 1320 90 1276 87 Q 1214 85 1174 118 Q 1278 116 1331 122 Q 1409 124 1440 111 Z",Alpha(cool,.12f));
            g.Stroke("M 7 172 Q 48 160 91 166 Q 127 180 153 179",Alpha(cool,.21f),1.1f);
            g.Stroke("M 172 187 Q 217 183 258 181",Alpha(cool,.21f),1.1f);
            g.Stroke("M 1226 118 Q 1293 109 1345 116 Q 1397 118 1439 106",Alpha(cool,.14f),1.1f);

            g.Push(242,198+rise,.85f,.85f);
            RockShelf(g,stone,cool);
            Pine(g,-61,14,.62f,cool,stone);
            Pavilion(g,stone,warm);
            Pine(g,58,18,.53f,cool,stone);
            g.Pop();

            g.Push(1297,291-rise,.74f,.74f,-7);
            RockShelf(g,stone,cool);
            Pine(g,-55,12,.72f,cool,stone);
            Pine(g,-13,13,1.05f,cool,stone);
            Pine(g,39,19,.51f,cool,stone);
            g.Shape("M 12 23 L 42 21 L 43 29 L 11 31 Z",Alpha(stone,.60f),Alpha(cool,.23f),1.2f);
            g.Pop();

            // A half-submerged stone and long reflections suggest a stream outside the path.
            g.Push(121,368,1.07f,.85f,6);
            g.Shape("M -42 8 L -31 -13 L -4 -18 L 17 -16 L 36 -8 L 42 7 L 25 15 L -21 16 Z",
                Alpha(stone,.70f),Alpha(cool,.26f),1.3f);
            g.Fill("M -32 -11 L -5 -17 L 17 -15 L 35 -7 L 24 1 L -4 -4 L -28 6 Z",Alpha(cool,.16f));
            g.Stroke("M -58 17 Q 1 36 61 14",Alpha(cool,.22f),1.1f);
            g.Stroke("M -42 30 Q -3 43 40 29",Alpha(cool,.22f),1.1f);
            g.Pop();

            g.Stroke("M 23 466 Q 94 491 148 478 Q 215 467 263 489",Alpha(cool,.15f),1.15f);
            g.Stroke("M 68 493 Q 130 513 185 502",Alpha(cool,.15f),1.15f);
            g.Stroke("M 1069 428 Q 1134 410 1201 434 Q 1267 455 1344 440",Alpha(cool,.18f),1.15f);
            g.Stroke("M 1167 453 Q 1224 476 1285 466",Alpha(cool,.18f),1.15f);
            g.Pop();
        }

        static void RockShelf(ValleyIllustration g,Color stone,Color mist)
        {
            g.Ellipse(3,34,123,24,Alpha(InkArt.Night,.22f),28);
            g.Shape("M -111 22 L -94 1 L -62 -7 L -24 -20 L 22 -21 L 50 -11 L 78 -9 L 106 9 L 112 22 L 87 36 L 48 31 L 15 42 L -27 36 L -74 40 L -101 32 Z",
                Alpha(stone,.71f),Alpha(mist,.22f),1.35f);
            g.Fill("M -109 22 L -76 24 L -54 30 L -21 25 L 0 33 L 23 28 L 49 25 L 87 27 L 111 22 L 87 36 L 48 31 L 15 42 L -27 36 L -74 40 L -101 32 Z",Alpha(InkArt.Night,.29f));
            g.Stroke("M -97 6 L -60 -3 L -23 -16 L 21 -17 L 48 -8 L 75 -5 L 96 9",Alpha(mist,.26f),1.4f);
            g.Stroke("M -77 28 Q -46 37 -23 30",Alpha(mist,.16f),1.0f);
            g.Stroke("M 26 34 L 48 27 L 78 32",Alpha(mist,.16f),1.0f);
        }

        static void Pine(ValleyIllustration g,float x,float y,float scale,Color mist,Color stone)
        {
            g.Push(x,y,scale,scale);
            g.Stroke("M -3 4 Q 10 -16 1 -42 Q -1 -48 3 -55 M 2 -25 Q -7 -35 -20 -35 M 3 -32 Q 16 -45 31 -44",Alpha(InkArt.Night,.64f),3.1f);
            g.Shape("M -43 -33 Q -31 -43 -21 -41 Q -17 -50 -3 -48 Q 3 -58 17 -51 Q 31 -57 39 -48 Q 47 -46 50 -39 Q 37 -36 32 -39 Q 22 -34 12 -36 Q -1 -31 -12 -36 Q -31 -31 -43 -33 Z",
                Alpha(stone,.83f),Alpha(mist,.20f),1.1f);
            g.Fill("M -29 -40 Q -19 -45 -11 -43 Q -2 -51 14 -47 Q 25 -52 35 -46 Q 24 -43 10 -43 Q -10 -38 -29 -40 Z",Alpha(mist,.22f));
            g.Shape("M -31 -22 Q -26 -29 -19 -28 Q -15 -33 -4 -30 Q 7 -32 13 -25 Q 8 -21 -4 -23 Q -17 -17 -31 -22 Z",Alpha(stone,.68f),Alpha(mist,.19f),1.2f);
            g.Pop();
        }

        static void Pavilion(ValleyIllustration g,Color stone,Color ochre)
        {
            var roof=Color.Lerp(stone,ochre,.32f);
            var ink=Alpha(InkArt.Night,.68f);
            g.Shape("M -37 18 L 23 16 L 47 23 L 39 29 L -33 32 L -52 25 Z",Alpha(stone,.77f),Alpha(ochre,.29f),1.3f);
            g.Shape("M -32 -49 L 31 -51 L 28 16 L -32 19 Z",Alpha(stone,.74f),ink,1.3f);
            g.Fill("M 31 -51 L 44 -42 L 41 13 L 28 16 Z",Alpha(InkArt.Night,.44f));
            g.Stroke("M -5 -40 L -5 16",Alpha(ochre,.29f),2.1f);
            g.Stroke("M 13 -40 L 13 16",Alpha(ochre,.29f),2.1f);
            g.Stroke("M -25 -11 L 29 -15",Alpha(ochre,.29f),2.1f);
            g.Stroke("M -24 -33 L -24 17",Alpha(ochre,.29f),2.1f);
            g.Shape("M -58 -45 Q -38 -48 -30 -68 L 31 -70 Q 38 -53 56 -48 Q 41 -38 19 -38 L -42 -39 Z",Alpha(roof,.87f),ink,1.55f);
            g.Shape("M -45 -65 Q -25 -68 -16 -86 Q -7 -83 18 -86 Q 26 -68 45 -68 Q 27 -61 14 -61 L -27 -59 Z",Alpha(roof,.90f),ink,1.5f);
            g.Stroke("M -45 -65 Q -23 -63 -15 -69 Q 16 -69 27 -66 L 44 -68",Alpha(ochre,.48f),1.2f);
            g.Stroke("M -56 -45 Q -28 -42 -13 -50 Q 22 -52 55 -48",Alpha(ochre,.39f),1.45f);
            for(int rib=0;rib<5;rib++)
            {
                float x=-28+rib*13.4f;
                g.Quad(x,-61,1.2f,11,Alpha(InkArt.Night,.29f));
            }
            g.Ellipse(4,4,7,9,Alpha(InkArt.Night,.34f),13);
        }
    }
}
