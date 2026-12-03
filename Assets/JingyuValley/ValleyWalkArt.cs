using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace Jingyu
{
    public sealed partial class ValleyTheatre
    {
        internal static void DrawTrailFigure(ValleyIllustration brush,int character,float sway)
        {
            if(character==0)Child(brush,sway,0);
            else if(character==1)Keeper(brush,sway,0);
            else Person(brush,character==2?Resident.Mei:character==3?Resident.An:Resident.Yue,sway,0);
        }
    }

    internal sealed class ValleyWalkerArt : MaskableGraphic
    {
        int character;
        float direction=1, stride;
        bool moving,still;
        float redraw;

        internal static ValleyWalkerArt Mount(RectTransform host,int figure)
        {
            var r=Box(host,"Traveler",0,0,96,145);
            var view=r.gameObject.AddComponent<ValleyWalkerArt>();
            view.character=figure;
            view.raycastTarget=false;
            return view;
        }

        internal void Pose(Vector2 ground,float facing,float phase,bool walking,bool reducedMotion)
        {
            rectTransform.anchoredPosition=new Vector2(ground.x-48,146-ground.y);
            bool changed=direction!=facing || (moving||walking)&&stride!=phase || still!=reducedMotion;
            direction=facing;stride=phase;moving=walking;still=reducedMotion;
            if(changed)SetVerticesDirty();
        }

        void Update()
        {
            if(still || Time.unscaledTime-redraw<.06f)return;
            redraw=Time.unscaledTime;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            var brush=ValleyWalkFloor.Brush(mesh,r,Mathf.Abs(rectTransform.lossyScale.x));
            float phase=still?0:moving?Mathf.Sin(stride):.28f*Mathf.Sin(Time.unscaledTime*2.15f);
            float lift=moving&&!still?Mathf.Abs(phase)*5:0;
            brush.Ellipse(49,141,29,6,Hex("322B24").WithAlpha(.34f),24);
            if(character==0)brush.Ellipse(48,142,24,7,Hex("FFDC91").WithAlpha(.40f),24);
            brush.Push(48,140-lift,1.31f*direction,1.31f,moving?phase*5:0);
            ValleyTheatre.DrawTrailFigure(brush,character,phase);
            brush.Pop();
        }
    }

    internal static class ValleyWalkPigment
    {
        internal static Color WithAlpha(this Color color,float alpha)
        {
            color.a=alpha;
            return color;
        }
    }

    internal sealed class ValleyWalkFloor : MaskableGraphic
    {
        int district;
        bool isCrystal, lit;

        internal static void Mount(RectTransform root,int district)
        {
            var g=root.gameObject.AddComponent<ValleyWalkFloor>();
            g.district=district;
            g.raycastTarget=false;
        }

        internal static void Crystal(RectTransform root,bool lit)
        {
            var face=Box(root,"Drawn crystal",36,-9,88,81);
            var g=face.gameObject.AddComponent<ValleyWalkFloor>();
            g.isCrystal=true;
            g.lit=lit;
            g.raycastTarget=false;
        }

        internal static ValleyIllustration Brush(VertexHelper mesh,Rect rect,float scale)
        {
            return new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),scale);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect r=rectTransform.rect;
            var g=Brush(mesh,r,Mathf.Abs(rectTransform.lossyScale.x));
            if(isCrystal)
            {
                var shade=Hex("15403C");
                var jewel=lit?Hex("F3B674"):Hex("72B6A3");
                g.Glow(44,40,37,jewel.WithAlpha(.53f));
                g.Ellipse(44,67,37,8,shade.WithAlpha(.8f),20);
                g.Shape("M 26 61 L 23 38 L 44 8 L 64 36 L 58 61 Z",jewel,shade,2);
                g.Shape("M 44 9 L 39 40 L 60 59 L 64 36 Z",Hex("DBEBB7").WithAlpha(.56f),shade.WithAlpha(.49f),1);
                g.Stroke("M 25 38 L 39 40 L 26 60",White.WithAlpha(.66f),1.2f);
                return;
            }

            var baseColor=Hex(district==2?"6E5655":district==3?"4A5744":district==4?"4C4D61":"806C53");
            var warm=Hex(district==3?"9D9068":"CAB28B");
            var random=new System.Random(1470+district*16);
            g.Quad(0,0,r.width,r.height,baseColor);
            for(int i=0;i<80;i++)
            {
                float x=(float)random.NextDouble()*r.width;
                float y=(float)random.NextDouble()*r.height;
                g.Glow(x,y,45+(float)random.NextDouble()*102,(i%3==0?Hex("142A32"):warm).WithAlpha(.13f));
            }

            // Paving joints fan toward the painted backdrop.
            for(int row=0;row<7;row++)
            {
                float y=9+row*17+row*row*6.8f;
                if(y>r.height)break;
                g.Thread(new Vector2(0,y),new Vector2(710,y-3),new Vector2(r.width,y+3),Hex("231F22").WithAlpha(.54f),2,18);
                g.Thread(new Vector2(0,y+2),new Vector2(710,y),new Vector2(r.width,y+6),warm.WithAlpha(.26f),1.3f,18);
                for(int column=0;column<16;column++)
                {
                    float d=(column-7.5f)*113+(row%2==0?43:0);
                    var a=new Vector2(720+d*(.63f+y*.00105f),y);
                    float reach=18+row*12;
                    var b=a+new Vector2(d*.043f,reach);
                    if(row==6)b.y=Mathf.Min(b.y,r.height-1);
                    g.Thread(a,(a+b)*.5f,b,Hex("282329").WithAlpha(.43f),1.45f,4);
                }
            }

            for(int i=0;i<570;i++)
            {
                float x=(float)random.NextDouble()*r.width,y=(float)random.NextDouble()*r.height;
                g.Ellipse(x,y,.8f+(float)random.NextDouble()*3.1f,.45f+(float)random.NextDouble()*.75f,
                    (i%2==0?warm:Hex("241C26")).WithAlpha(.16f),6);
            }

            for(int i=0;i<22;i++)
            {
                float x=17+i*68+(float)random.NextDouble()*22;
                float y=9+(float)random.NextDouble()*19;
                g.Push(x,y);
                g.Shape("M -15 5 Q -8 -9 0 -7 Q 10 -11 18 2 L 14 7 Z",
                    Hex("9C8C77").WithAlpha(.66f),Hex("3B3D36").WithAlpha(.53f),1);
                g.Stroke("M -11 2 L -3 -4 L 4 -3",warm.WithAlpha(.65f),1);
                g.Pop();
            }
        }
    }
}
