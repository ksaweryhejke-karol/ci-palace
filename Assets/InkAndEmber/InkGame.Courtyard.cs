using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const float CourtyardTop=134, CourtyardBottom=766;
        static readonly Vector2 CourtyardStageCenter=new(W*.5f,(CourtyardTop+CourtyardBottom)*.5f);
        InkCourtyardPlan trailCourtyards,courtyardPlan;
        InkState courtyardState;
        Rect[] courtyardFrames;
        float[] courtyardLight,courtyardDusk;
        bool[] courtyardLanding;
        readonly Queue<int> courtyardPassage=new();
        int passageRegion,passageWordCount;
        int courtyardRegion,lastCourtyardRegion;
        float courtyardScale, courtyardZoomVelocity;
        Vector2 courtyardFocus,courtyardFocusVelocity,courtyardOrigin;

        void MountCourtyardViewport(float width,float height)
        {
            courtyardPlan=null;
            if(trail!=null)
            {
                if(courtyardState!=state)
                {
                    courtyardState=state;
                    trailCourtyards=new InkCourtyardPlan(state.Level,moves);
                    lastCourtyardRegion=trailCourtyards.At(state.Level.Start);
                }
                RememberTrailCourtyard(state.Player);
            }
            if(trail==null || following)
            {
                var origin=BoardOrigin();
                work=Box(page,"Garden board",origin.x,origin.y,width,height);
                return;
            }

            var viewport=Box(page,"Courtyard viewport",0,CourtyardTop,W,H-CourtyardTop);
            viewport.gameObject.AddComponent<RectMask2D>();
            work=Box(viewport,"Garden board",0,0,width,height);
            courtyardPlan=trailCourtyards;
            courtyardFrames=new Rect[courtyardPlan.Count];
            courtyardLight=new float[state.Level.Floor.Length];
            courtyardDusk=new float[courtyardLight.Length];
            courtyardLanding=new bool[courtyardLight.Length];
            passageRegion=passageWordCount=-1;
            courtyardRegion=lastCourtyardRegion;
            for(int room=0;room<courtyardFrames.Length;room++)
                courtyardFrames[room]=CourtyardFrame(room);
        }

        Rect CourtyardFrame(int room)
        {
            var min=new Vector2(float.PositiveInfinity,float.PositiveInfinity);
            var max=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
            for(int tile=0;tile<state.Level.Floor.Length;tile++)
            {
                if(!courtyardPlan.Surrounds(room,tile))continue;
                var point=view.Point(tile);
                min=Vector2.Min(min,point);
                max=Vector2.Max(max,point);
            }
            float flank=view.HalfWidth*(angled?1.26f:1.04f);
            float above=angled?view.Unit*1.14f:view.HalfHeight*1.24f;
            float below=angled?view.HalfHeight*2.85f:view.HalfHeight*1.27f;
            return Rect.MinMaxRect(min.x-flank,min.y-above,max.x+flank,max.y+below);
        }

        void RefreshCourtyardCamera(bool immediate=false)
        {
            if(courtyardPlan==null)return;
            int tile=AnimatedCourtyardTile();
            RememberTrailCourtyard(tile);
            if(lastCourtyardRegion!=courtyardRegion)
            {
                immediate|=state.MirrorEntry>=0 && tile==state.Player;
                courtyardRegion=lastCourtyardRegion;
                actors.CueTile=GuidedTile();
            }

            Rect frame=courtyardFrames[courtyardRegion];
            float viewportHeight=CourtyardBottom-CourtyardTop;
            float zoom=Mathf.Min((W-136)/frame.width,(viewportHeight-31)/frame.height,
                (angled?104:93)/view.Unit);
            var stride=actors.TrailKeeperPoint-frame.center;
            var focus=frame.center+new Vector2(Mathf.Clamp(stride.x*.14f,-41/zoom,41/zoom),
                Mathf.Clamp(stride.y*.10f,-12/zoom,12/zoom));
            float dt=Mathf.Clamp(Time.unscaledDeltaTime,0,.06f);
            bool snap=immediate || still;
            if(snap)
            {
                courtyardFocus=focus;
                courtyardScale=zoom;
                courtyardFocusVelocity=Vector2.zero;
                courtyardZoomVelocity=0;
            }
            else if(dt>0)
            {
                courtyardFocus=Vector2.SmoothDamp(courtyardFocus,focus,ref courtyardFocusVelocity,.25f,Mathf.Infinity,dt);
                courtyardScale=Mathf.SmoothDamp(courtyardScale,zoom,ref courtyardZoomVelocity,.23f,Mathf.Infinity,dt);
            }
            courtyardOrigin=CourtyardStageCenter-courtyardFocus*courtyardScale;
            work.localScale=Vector3.one*courtyardScale;
            work.anchoredPosition=new Vector2(courtyardOrigin.x,CourtyardTop-courtyardOrigin.y);
            RefreshCourtyardLight(snap,dt);
        }

        int AnimatedCourtyardTile()
        {
            var grid=actors.TravelerGrid;
            return Mathf.RoundToInt(grid.y)*state.Level.Width+Mathf.RoundToInt(grid.x);
        }

        void RememberTrailCourtyard(int tile)
        {
            int room=trailCourtyards.At(tile);
            if(room>=0)lastCourtyardRegion=room;
        }

        void RefreshCourtyardLight(bool snap,float dt)
        {
            RefreshCourtyardPassage();
            bool changed=false;
            for(int tile=0;tile<courtyardLight.Length;tile++)
            {
                float target=courtyardPlan.Surrounds(courtyardRegion,tile)?1:
                    courtyardLanding[tile]?.29f:0;
                float old=courtyardLight[tile];
                float next=snap?target:Mathf.MoveTowards(old,target,dt*(target>old?4.8f:3.3f));
                changed|=old!=next;
                courtyardLight[tile]=next;
                float dusk=courtyardPlan.Dusk(courtyardRegion,tile);
                float oldDusk=courtyardDusk[tile];
                courtyardDusk[tile]=snap?dusk:Mathf.MoveTowards(oldDusk,dusk,dt*1.9f);
                changed|=oldDusk!=courtyardDusk[tile];
            }
            if(!changed)return;
            groundArt.SetVerticesDirty();
            actors.SetVerticesDirty();
        }

        void RefreshCourtyardPassage()
        {
            if(passageRegion==courtyardRegion && passageWordCount==trail.Count)return;
            passageRegion=courtyardRegion;
            passageWordCount=trail.Count;
            Array.Clear(courtyardLanding,0,courtyardLanding.Length);
            for(int tile=0;tile<courtyardLanding.Length;tile++)
            {
                if(courtyardPlan.At(tile)!=courtyardRegion)continue;
                foreach(var move in moves)
                {
                    int next=state.Level.Next(tile,move);
                    if(next<0 || courtyardLanding[next] || !InkCourtyardPlan.Threshold(state.Level.Floor[next]) ||
                        state.Obstacle(next)!=null)continue;
                    courtyardLanding[next]=true;
                    courtyardPassage.Enqueue(next);
                }
            }
            while(courtyardPassage.TryDequeue(out int from))
                foreach(var move in moves)
                {
                    int tile=state.Level.Next(from,move);
                    if(tile<0 || courtyardLanding[tile] || courtyardPlan.At(tile)==courtyardRegion)continue;
                    if(InkCourtyardPlan.Threshold(state.Level.Floor[tile]))
                    {
                        if(state.Obstacle(tile)!=null)continue;
                        courtyardPassage.Enqueue(tile);
                    }
                    else if(courtyardPlan.At(tile)<0)continue;
                    courtyardLanding[tile]=true;
                }
        }

        internal int CourtyardAt(int tile)=>courtyardPlan?.At(tile)??-1;

        internal bool CourtyardTileVisible(int tile)=>courtyardPlan==null ||
            courtyardPlan.Surrounds(courtyardRegion,tile) ||
            tile>=0 && tile<courtyardLanding.Length && courtyardLanding[tile];

        float CourtyardPropLight(int tile)=>courtyardPlan==null?1:
            tile>=0?courtyardLight[tile]:0;

        Vector2 BoardToPage(Vector2 position)=>courtyardPlan==null?
            BoardOrigin()+position:courtyardOrigin+position*courtyardScale;

        int VisibleTrailGuide(int desired)
        {
            if(courtyardPlan==null || desired<0 || CourtyardTileVisible(desired))return desired;
            if(!state.FindWalk(desired,walkMoves,courtyardGuidePath) &&
                !state.FindApproach(desired,walkMoves,courtyardGuidePath))return -1;
            foreach(int step in courtyardGuidePath)
                if(InkCourtyardPlan.Threshold(state.Level.Floor[step]) && CourtyardTileVisible(step))
                    return step;
            return -1;
        }

        readonly Queue<int> courtyardGuidePath=new();
    }

    internal sealed class InkCourtyardPlan
    {
        readonly int[] rooms;
        readonly bool[][] edges;
        readonly float[][] dusk;
        internal int Count=>edges.Length;

        internal InkCourtyardPlan(InkLevel level,Vector2Int[] directions)
        {
            int tiles=level.Floor.Length;
            rooms=new int[tiles];
            Array.Fill(rooms,-1);
            var queue=new Queue<int>();
            int count=0;
            for(int start=0;start<tiles;start++)
            {
                if(rooms[start]>=0 || !WalkSurface(level.Floor[start]))continue;
                rooms[start]=count;
                queue.Enqueue(start);
                while(queue.TryDequeue(out int from))
                    foreach(var direction in directions)
                    {
                        int next=level.Next(from,direction);
                        if(next<0 || rooms[next]>=0 || !WalkSurface(level.Floor[next]))continue;
                        rooms[next]=count;
                        queue.Enqueue(next);
                    }
                count++;
            }

            edges=new bool[count][];
            dusk=new float[count][];
            for(int room=0;room<count;room++)
            {
                var visible=edges[room]=new bool[tiles];
                for(int tile=0;tile<tiles;tile++)
                {
                    if(rooms[tile]!=room)continue;
                    visible[tile]=true;
                    for(int y=-1;y<=1;y++)
                    for(int x=-1;x<=1;x++)
                    {
                        int edge=level.Next(tile,new Vector2Int(x,y));
                        if(edge<0 || rooms[edge]>=0 || level.Floor[edge]=='_')continue;
                        if(Threshold(level.Floor[edge]))
                        {
                            if(x!=0 && y!=0)continue;
                            if(!visible[edge])queue.Enqueue(edge);
                        }
                        visible[edge]=true;
                    }
                }
                while(queue.TryDequeue(out int threshold))
                    foreach(var direction in directions)
                    {
                        int next=level.Next(threshold,direction);
                        if(next<0 || visible[next])continue;
                        char terrain=level.Floor[next];
                        if(terrain=='~')visible[next]=true;
                        if(!Threshold(terrain))continue;
                        visible[next]=true;
                        queue.Enqueue(next);
                    }
                dusk[room]=TraceDusk(level,visible,directions);
            }
        }

        static float[] TraceDusk(InkLevel level,bool[] visible,Vector2Int[] directions)
        {
            const int fadeDistance=6;
            var distance=new int[visible.Length];
            Array.Fill(distance,-1);
            var tones=new float[visible.Length];
            var boundary=new Queue<int>();
            for(int tile=0;tile<visible.Length;tile++)
            {
                if(!visible[tile])continue;
                distance[tile]=0;
                boundary.Enqueue(tile);
            }
            while(boundary.TryDequeue(out int tile))
            {
                int depth=distance[tile]+1;
                if(depth>fadeDistance)continue;
                foreach(var direction in directions)
                {
                    int next=level.Next(tile,direction);
                    if(next<0 || distance[next]>=0 || level.Floor[next]=='_')continue;
                    distance[next]=depth;
                    float fade=(fadeDistance+1-depth)/(float)fadeDistance;
                    tones[next]=Mathf.SmoothStep(0,.69f,fade);
                    boundary.Enqueue(next);
                }
            }
            return tones;
        }

        internal static bool Threshold(char tile)=>tile is '+' or ':' or '=' or '!' or '^';
        static bool WalkSurface(char tile)=>tile is not ('_' or '#' or '~') && !Threshold(tile);
        internal int At(int tile)=>tile>=0 && tile<rooms.Length?rooms[tile]:-1;
        internal bool Surrounds(int room,int tile)=>room>=0 && tile>=0 && tile<rooms.Length && edges[room][tile];
        internal float Dusk(int room,int tile)=>dusk[room][tile];
    }

    internal sealed class InkCourtyardHit : MonoBehaviour, ICanvasRaycastFilter
    {
        internal InkGame Game;
        internal int Tile;
        public bool IsRaycastLocationValid(Vector2 screen,Camera camera)=>Game.CourtyardTileVisible(Tile);
    }
}
