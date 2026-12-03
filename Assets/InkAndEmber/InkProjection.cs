using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace InkEmber
{
    internal sealed class InkProjection
    {
        internal readonly bool Angled;
        internal readonly float Width, Height, Unit, HalfWidth, HalfHeight;
        readonly int columns,rows;
        readonly float left,top;
        readonly int firstStair,lastStair;
        readonly bool[] upperTerrace;
        readonly bool terraces;

        internal InkProjection(InkLevel level,bool angled)
        {
            Angled=angled;columns=level.Width;rows=level.Height;
            firstStair=Array.FindIndex(level.Floor,mark=>mark=='^');
            lastStair=Array.FindLastIndex(level.Floor,mark=>mark=='^');
            terraces=level.Mirrors.Length==2;
            upperTerrace=terraces?TraceUpperTerrace(level):Array.Empty<bool>();
            if(angled)
            {
                Width=1384;Height=626;
                var min=new Vector2(float.PositiveInfinity,float.PositiveInfinity);
                var max=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
                for(int index=0;index<level.Floor.Length;index++)
                {
                    if(level.Floor[index]=='_')continue;
                    var point=AngledCell(index);
                    min=Vector2.Min(min,point);
                    max=Vector2.Max(max,point);
                }
                HalfWidth=Mathf.Min(65,1268f/(max.x-min.x+2));
                HalfHeight=Mathf.Min(HalfWidth*.453f,476f/(max.y-min.y+2));
                Unit=HalfWidth*1.24f;
                left=(Width-(min.x+max.x)*HalfWidth)*.5f;
                top=(Height-(min.y+max.y)*HalfHeight)*.5f+14;
            }
            else
            {
                Unit=Mathf.Min(1260f/columns,610f/rows);
                Width=Unit*columns;Height=Unit*rows;
                HalfWidth=HalfHeight=Unit*.5f;
            }
        }

        internal Vector2 Point(int index)
        {
            int x=index%columns,y=index/columns;
            if(!Angled)return new Vector2((x+.5f)*Unit,(y+.5f)*Unit);
            var point=AngledCell(index);
            return new Vector2(left+point.x*HalfWidth,top+point.y*HalfHeight);
        }

        internal bool IsUpperTerrace(int index)=>terraces && upperTerrace[index];

        internal float CourtRise(int tile)=>CourtRise((float)(tile%columns));
        internal float CourtRise(float column)=>firstStair<0?0:
            Mathf.InverseLerp(firstStair%columns-.5f,lastStair%columns+.5f,column)*1.44f;

        internal float WallRise(int index)=>index%columns==0 || index/columns==0?14:11;

        internal Vector2 PointerPoint(int index,char tile)
        {
            var point=Point(index);
            if(Angled && tile=='#')point.y-=WallRise(index)*HalfHeight/16;
            return point;
        }

        Vector2 AngledCell(int index)
        {
            int x=index%columns,y=index/columns;
            bool upper=IsUpperTerrace(index);
            float rise=(terraces?(upper?5.7f:-1.07f):0)+CourtRise(index)*1.95f;
            float drift=terraces?(upper?.43f:-.43f):0;
            return new Vector2(x-y+drift,x+y-rise);
        }

        static bool[] TraceUpperTerrace(InkLevel level)
        {
            int first=level.Mirrors[0], second=level.Mirrors[1];
            int upper=first%level.Width>second%level.Width?first:second;
            var marks=new bool[level.Floor.Length];
            var frontier=new Queue<int>();
            Vector2Int[] directions={Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
            marks[upper]=true;
            frontier.Enqueue(upper);
            while(frontier.TryDequeue(out int from))
            {
                foreach(var direction in directions)
                {
                    int next=level.Next(from,direction);
                    if(next<0 || marks[next] || level.Floor[next]=='_')continue;
                    marks[next]=true;
                    frontier.Enqueue(next);
                }
            }
            return marks;
        }
    }

    internal sealed class InkDiamondHit : MonoBehaviour, ICanvasRaycastFilter
    {
        public bool IsRaycastLocationValid(Vector2 screen,Camera camera)
        {
            var r=(RectTransform)transform;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(r,screen,camera,out Vector2 p))return false;
            Rect bounds=r.rect;
            p-=bounds.center;
            return Mathf.Abs(p.x)/(bounds.width*.5f)+Mathf.Abs(p.y)/(bounds.height*.5f)<=1.0001f;
        }
    }
}
