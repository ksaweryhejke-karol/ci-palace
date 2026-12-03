using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed class InkTrailCloth : MaskableGraphic
    {
        static readonly Color Ink=Hex("203330"),Gold=Hex("D7B579"),Cloth=Hex("F4E3BD"),Wood=Hex("735649");
        string wordKey;
        Color pigment;

        internal void Bind(string key,Color tone)
        {
            if(wordKey==key && pigment==tone)return;
            wordKey=key;
            pigment=tone;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            g.Push(0,0,rect.width/92,rect.height/124);
            var silk=Color.Lerp(Cloth,pigment,.14f);
            var hem=Color.Lerp(pigment,Ink,.39f);

            g.Ellipse(51,120,39,5.4f,Alpha(Ink,.29f),24);
            g.Shape("M 6 114 L 18 112 L 25 116 L 25 121 L 7 122 L 4 120 Z",Wood,Ink,1.05f);
            g.Shape("M 72 114 L 84 112 L 88 117 L 88 121 L 73 123 L 70 120 Z",Wood,Ink,1.05f);
            g.Shape("M 12 118 L 12 9 L 17 7 L 19 118 Z",Wood,Ink,1.08f);
            g.Shape("M 75 119 L 74 9 L 80 7 L 81 118 Z",Wood,Ink,1.08f);
            g.Stroke("M 15 11 L 15 113",Alpha(Gold,.65f),1.2f);
            g.Stroke("M 77 10 L 78 114",Alpha(Gold,.57f),1.2f);

            const string fabric="M 17 14 Q 29 11 47 13 Q 64 14 76 12 L 75 96 Q 69 102 59 100 Q 48 104 38 101 Q 27 103 18 98 Z";
            g.Push(1.7f,3);
            g.Fill(fabric,Alpha(Ink,.23f));
            g.Pop();
            g.Shape(fabric,silk,hem,1.1f);
            g.Fill("M 19 15 Q 26 15 28 17 Q 22 45 26 69 L 24 96 L 18 98 Z",Alpha(hem,.16f));
            g.Fill("M 69 13 L 76 12 L 75 96 Q 72 98 68 99 Q 72 70 68 49 Z",Alpha(hem,.14f));
            g.Stroke("M 24 19 Q 47 17 70 18",Alpha(hem,.61f),1.08f);
            g.Stroke("M 23 95 Q 34 99 45 97 Q 57 99 70 95",Alpha(hem,.75f),1.3f);
            g.Stroke("M 25 22 L 24 92",Alpha(Cloth,.79f),.86f);
            g.Stroke("M 69 22 L 69 92",Alpha(Cloth,.71f),.85f);
            g.Push(46,41,.80f,.80f);
            if(!string.IsNullOrEmpty(wordKey))InkTrailPictures.Draw(g,wordKey,Ink,pigment);
            g.Pop();

            g.Stroke("M 7 10 Q 45 5 86 9",Ink,4.2f);
            g.Stroke("M 7 9 Q 45 4 86 8",Gold,1.55f);
            g.Ellipse(8,9,3.8f,3.5f,Gold,11);
            g.Ellipse(85,8,3.6f,3.5f,Gold,11);
            g.Stroke("M 32 99 L 32 104",hem,1.0f);
            g.Stroke("M 46 100 L 46 106",hem,1.0f);
            g.Stroke("M 61 98 L 61 104",hem,1.0f);
            g.Pop();
        }
    }

    internal sealed class InkTrailFooting : MaskableGraphic
    {
        static readonly Color Shadow=Hex("1D3030"),Cut=Hex("5F6557"),Light=Hex("F8DBAD");
        string wordKey;
        Color pigment;
        bool occupied,overhead;

        internal void Bind(string key,Color tone,bool flat,bool grounded)
        {
            if(wordKey==key && pigment==tone && occupied==grounded && overhead==flat)return;
            wordKey=key;
            pigment=tone;
            overhead=flat;
            occupied=grounded;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            g.Push(55,20);
            if(occupied)
            {
                g.Ellipse(5,7,50,overhead?12:9,Alpha(Shadow,.29f),25);
                g.Ellipse(1,6,43,overhead?7.2f:5.65f,Alpha(Shadow,.63f),24);
            }
            float top=occupied?(overhead?23:17):9;
            g.Push(0,top,.64f,overhead?.59f:.34f);
            g.Shape("M -30 0 Q -26 -20 0 -21 Q 25 -20 30 0 Q 24 21 0 23 Q -24 22 -30 0 Z",
                Alpha(pigment,.19f),Alpha(Cut,.45f),1.55f);
            g.Stroke("M -24 3 Q -15 20 0 20 Q 15 17 23 10",Alpha(Light,.67f),1.15f);
            g.Push(0,-.8f,.77f,.77f);
            if(!string.IsNullOrEmpty(wordKey))InkTrailPictures.Draw(g,wordKey,Alpha(Color.Lerp(Cut,pigment,.22f),.87f),pigment,true);
            g.Pop();
            g.Pop();
            g.Pop();
        }
    }
}
