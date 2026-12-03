using Jingyu;
using UnityEngine;
using UnityEngine.UI;

namespace InkEmber
{
    internal sealed class InkMarks : MaskableGraphic
    {
        int symbol;
        internal static void Mount(RectTransform r,int symbol,Color color)
        {
            var art=r.gameObject.AddComponent<InkMarks>();
            art.symbol=symbol;
            art.color=color;
            art.raycastTarget=false;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(r.xMin,r.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),
                Mathf.Abs(rectTransform.lossyScale.x));
            g.Push(r.width*.5f,r.height*.5f,r.width/24,r.height/24);
            if(symbol<4)
            {
                g.Push(0,0,1,1,(symbol-1)*90);
                g.Stroke("M -7 0 L 7 0 L 1 -6",color,1.8f);
                g.Stroke("M 7 0 L 1 6",color,1.8f);
                g.Pop();
            }
            else if(symbol==4)
            {
                g.Ellipse(0,0,8,7.5f,color,24);
                g.Ellipse(0,0,5,4.7f,InkArt.Ink,22);
            }
            else if(symbol==5)
                g.Shape("M 0 -9 L 8 0 L 0 9 L -8 0 Z",InkArt.Ink,color,1.7f);
            else if(symbol==6)
            {
                g.Glow(0,1,11,ValleyIllustration.Alpha(color,.62f));
                g.Shape("M -5 5 Q -8 0 -3 -4 Q 0 -6 0 -9 Q 6 -5 6 1 Q 6 6 1 7 Q -3 8 -5 5 Z",
                    InkArt.Rust,color,1.05f);
                g.Fill("M -2 5 Q -4 2 0 -1 Q 2 1 2 4 Q 1 6 -2 5 Z",InkArt.Pale);
            }
            else 
                g.Shape("M -7 -7 L 7 -7 L 7 7 L -7 7 Z",InkArt.Night,color,1.25f);
            g.Pop();
        }
    }
}

namespace InkEmber
{
    internal sealed class InkLeader : MaskableGraphic
    {
        Vector2 start,end;
        internal static void Mount(RectTransform rect,Vector2 start,Vector2 end,Color color)
        {
            var leader=rect.gameObject.AddComponent<InkLeader>();
            leader.start=start;leader.end=end;
            leader.color=color;leader.raycastTarget=false;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            var brush=new Jingyu.ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(r.xMin,r.yMax,0),
                Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            brush.Thread(start,(start+end)*.5f,end,color,1.35f,6);
            brush.Ellipse(start.x,start.y,2.4f,2.4f,color,10);
        }
    }
}
