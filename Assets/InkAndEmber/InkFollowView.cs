using System;
using System.Collections.Generic;
using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed class InkFollowCamera
    {
        internal const float Width=1440,Height=810,Near=.82f;
        internal const int StairTreads=3;
        const float Focal=750,CenterY=435,Distance=3.78f,EyeHeight=2.66f,Tilt=.37f;
        const float TrackingTime=.093f,TurnTime=.155f,TurnSpeed=220;
        const float WallHeight=.37f,TerraceRise=1.65f,CanalDepth=.13f;
        static readonly float Down=Mathf.Sin(Tilt),Forward=Mathf.Cos(Tilt);
        readonly InkLevel level;
        readonly InkProjection layout;
        Vector3 focus,focusVelocity,eye,right,up,axis;
        float yaw,yawVelocity;
        bool ready;

        internal InkFollowCamera(InkLevel level,InkProjection layout)
        {
            this.level=level;
            this.layout=layout;
            UpdatePose(Grid(level.Start),level.Start,1,true,0);
        }

        internal float HorizonY=>CenterY-Focal*Down/Forward;
        internal float Yaw=>yaw;
        internal float Pan=>Mathf.Sin(yaw*Mathf.Deg2Rad)*91;
        internal Vector2 Grid(int tile)=>new(tile%level.Width,tile/level.Width);
        float TerraceHeight(int tile)=>layout.IsUpperTerrace(tile)?TerraceRise:0;
        internal float HeightAt(int tile)=>TerraceHeight(tile)+layout.CourtRise(tile);
        internal float HeightAt(float column,int referenceTile)=>TerraceHeight(referenceTile)+layout.CourtRise(column);

        internal float StairEdge(int tile,int edge)=>Grid(tile).x-.5f+(float)edge/StairTreads;
        internal float StairTop(int tile,int tread)
            =>HeightAt((StairEdge(tile,tread)+StairEdge(tile,tread+1))*.5f,tile);
        internal float StairLow(int tile,int tread)
        {
            if(tread>0)return StairTop(tile,tread-1);
            if(tile%level.Width>0 && level.Floor[tile-1]=='^')return StairTop(tile-1,StairTreads-1);
            return HeightAt(StairEdge(tile,0),tile);
        }
        internal float SurfaceAt(int tile)
        {
            char terrain=level.Floor[tile];
            return HeightAt(tile)+(terrain=='#'?WallHeight:terrain=='~'?-CanalDepth:0);
        }

        internal void UpdatePose(Vector2 grid,int referenceTile,int bearing,bool snap,float dt)
            =>UpdatePose(grid,referenceTile,(bearing&3)*90f,snap,dt);

        internal void UpdatePose(Vector2 grid,int referenceTile,float heading,bool snap,float dt)
        {
            var destination=new Vector3(grid.x,HeightAt(grid.x,referenceTile),grid.y);
            bool cut=snap || !ready || (focus-destination).sqrMagnitude>20;
            if(cut)
            {
                ready=true;
                focus=destination;
                focusVelocity=Vector3.zero;
                yaw=Mathf.Repeat(heading,360);
                yawVelocity=0;
            }
            else if(dt>0)
            {
                focus=Vector3.SmoothDamp(focus,destination,ref focusVelocity,TrackingTime,Mathf.Infinity,dt);
                yaw=Mathf.Repeat(Mathf.SmoothDampAngle(yaw,heading,ref yawVelocity,TurnTime,TurnSpeed,dt),360);
            }
            float angle=yaw*Mathf.Deg2Rad;
            var planar=new Vector3(Mathf.Sin(angle),0,-Mathf.Cos(angle));
            right=new Vector3(-planar.z,0,planar.x);
            up=Vector3.up*Forward+planar*Down;
            axis=planar*Forward-Vector3.up*Down;
            eye=focus-planar*Distance+Vector3.up*EyeHeight;
        }

        internal Vector2 Point(int tile)
        {
            var grid=Grid(tile);
            return Project(new Vector3(grid.x,SurfaceAt(tile),grid.y));
        }

        internal Vector2 Point(Vector2 grid,int referenceTile,float lift=0)
            =>Project(new Vector3(grid.x,HeightAt(grid.x,referenceTile)+lift,grid.y));

        internal Vector2 PropPoint(int tile,float baseline)
            =>Point(tile)-new Vector2(0,UnitAt(tile)*baseline);

        internal float UnitAt(int tile)=>Mathf.Clamp(Focal*.89f/Mathf.Max(Near,Depth(tile)),15,237);

        internal bool Visible(int tile)
        {
            if((uint)tile>=(uint)level.Floor.Length)return false;
            float d=Depth(tile);
            if(d<Near || d>22)return false;
            var p=Point(tile);
            float margin=UnitAt(tile)*.84f;
            return p.x>=-margin && p.x<=Width+margin && p.y>=-margin && p.y<=Height+margin;
        }

        internal bool PropVisible(int tile)
        {
            if(!Visible(tile))return false;
            if(focus.y-layout.CourtRise(focus.x)>TerraceRise*.5f || !layout.IsUpperTerrace(tile))return true;

            // From the lower terrace, distant figures should sit in the garden beyond the
            // upper retaining wall. A flat sprite cannot draw its own masked base there.
            var grid=Grid(tile);
            var sight=new Vector3(grid.x,HeightAt(tile)+.09f,grid.y)-eye;
            for(int index=0;index<level.Floor.Length;index++)
            {
                if(level.Floor[index]!='#' || !layout.IsUpperTerrace(index))continue;
                var wall=Grid(index);
                float height=HeightAt(index);
                float entry=.001f,exit=.985f;
                if(ClipSight(eye.x,sight.x,wall.x-.495f,wall.x+.495f,ref entry,ref exit) &&
                   ClipSight(eye.z,sight.z,wall.y-.495f,wall.y+.495f,ref entry,ref exit) &&
                   ClipSight(eye.y,sight.y,height,height+WallHeight-.016f,ref entry,ref exit))return false;
            }
            return true;
        }

        static bool ClipSight(float origin,float span,float min,float max,ref float entry,ref float exit)
        {
            if(Mathf.Abs(span)<.00001f)return origin>=min && origin<=max;
            float a=(min-origin)/span,b=(max-origin)/span;
            entry=Mathf.Max(entry,Mathf.Min(a,b));
            exit=Mathf.Min(exit,Mathf.Max(a,b));
            return entry<=exit;
        }

        internal float Depth(int tile)
        {
            var grid=Grid(tile);
            return Depth(new Vector3(grid.x,SurfaceAt(tile),grid.y));
        }

        internal float Depth(Vector2 grid,int referenceTile)
            =>Depth(new Vector3(grid.x,HeightAt(grid.x,referenceTile),grid.y));

        internal float Depth(Vector3 world)=>Vector3.Dot(world-eye,axis);
        internal bool FacesCamera(Vector3 edge,Vector3 normal)=>Vector3.Dot(eye-edge,normal)>0;

        internal Vector2 Project(Vector3 world)
        {
            var delta=world-eye;
            float perspective=Focal/Mathf.Max(Near,Vector3.Dot(delta,axis));
            return new Vector2(Width*.5f+Vector3.Dot(delta,right)*perspective,
                CenterY-Vector3.Dot(delta,up)*perspective);
        }

        internal int Hit(Vector2 p)
        {
            var ray=axis+right*((p.x-Width*.5f)/Focal)+up*((CenterY-p.y)/Focal);
            if(ray.y>=-.0001f)return -1;

            int hit=-1;
            float nearest=22;
            for(int tile=0;tile<level.Floor.Length;tile++)
            {
                if(level.Floor[tile]=='_')continue;
                var grid=Grid(tile);
                float depth=level.Floor[tile]=='^'?HitStair(ray,tile,grid.y,nearest):
                    HitPaving(ray,grid.x-.5001f,grid.x+.5001f,grid.y,SurfaceAt(tile),nearest);
                if(depth<nearest){hit=tile;nearest=depth;}
            }
            return hit;
        }

        float HitPaving(Vector3 ray,float left,float right,float row,float height,float nearest)
        {
            float depth=(height-eye.y)/ray.y;
            if(depth<Near || depth>=nearest)return nearest;
            var world=eye+ray*depth;
            return world.x>=left && world.x<=right && Mathf.Abs(world.z-row)<=.5001f?depth:nearest;
        }

        float HitStair(Vector3 ray,int tile,float row,float nearest)
        {
            for(int tread=0;tread<StairTreads;tread++)
            {
                float left=StairEdge(tile,tread),height=StairTop(tile,tread);
                nearest=HitPaving(ray,left-.0001f,StairEdge(tile,tread+1)+.0001f,row,height,nearest);
                if(ray.x<=.0001f)continue;
                float depth=(left-eye.x)/ray.x;
                if(depth<Near || depth>=nearest)continue;
                var world=eye+ray*depth;
                if(world.y>=StairLow(tile,tread) && world.y<=height && Mathf.Abs(world.z-row)<=.5001f)
                    nearest=depth;
            }
            return nearest;
        }
    }

    internal sealed partial class InkArt
    {
        internal InkFollowCamera follow;
        readonly List<int> followTiles=new();
        readonly Vector3[] followClip=new Vector3[6];
        readonly Vector2[] followScreen=new Vector2[6];
        static readonly Vector2Int[] FollowEdges={Vector2Int.down,Vector2Int.right,Vector2Int.up,Vector2Int.left};
        static readonly Vector2[] FollowCorners={new(-.5f,-.5f),new(.5f,-.5f),new(.5f,.5f),new(-.5f,.5f)};

        void PaintFollowGround(ValleyIllustration g,VertexHelper mesh)
        {
            var rect=rectTransform.rect;
            var offset=new Vector2(rect.xMin,rect.yMax);
            Color stone=Hex(StoneTops[theme]), shade=Hex(StoneShade[theme]);
            Color fog=theme switch
            {
                1 or 3=>Hex("ADC8B4"),2 or 5=>Hex("C0A2B0"),
                6=>Hex("827EA4"),7=>Hex("9FB8BC"),_=>Hex("CF9A7F")
            };
            PaintFollowHorizon(g,mesh,offset,fog);
            followTiles.Clear();
            for(int tile=0;tile<state.Level.Floor.Length;tile++)
            {
                if(state.Level.Floor[tile]=='_')continue;
                float depth=follow.Depth(tile);
                if(depth>InkFollowCamera.Near-.9f && depth<23)followTiles.Add(tile);
            }
            followTiles.Sort((a,b)=>follow.Depth(b).CompareTo(follow.Depth(a)));
            foreach(int tile in followTiles)PaintFollowTile(g,mesh,offset,tile,stone,shade,fog);
        }

        void PaintFollowHorizon(ValleyIllustration g,VertexHelper mesh,Vector2 offset,Color haze)
        {
            float horizon=follow.HorizonY;
            Color ink=Hex(theme is 1 or 3 or 7?"203E4D":"302C48");
            Color sun=Hex(theme is 6 or 7?"D7E9E1":"F7D3A0");
            Color valley=Color.Lerp(ink,haze,.28f);
            FollowBand(mesh,offset,0,horizon+115,ink,haze);
            FollowBand(mesh,offset,horizon+115,InkFollowCamera.Height,haze,valley);
            float drift=still?0:Time.unscaledTime;
            g.Push(follow.Pan,horizon-150);
            g.Glow(1105,185,334,Alpha(sun,.52f));
            g.Glow(1105,185,152,Alpha(sun,.45f));
            g.Ellipse(1105,185,58,58,sun,54);
            g.Ellipse(1102,182,52,52,Alpha(Pale,.25f),51);
            g.Fill("M -205 329 L -35 277 L 41 254 L 142 175 Q 188 130 226 161 L 307 241 L 371 265 L 453 212 L 491 186 Q 524 168 548 203 L 607 223 L 712 158 L 780 115 Q 811 104 847 147 L 949 249 L 1006 256 L 1087 215 L 1162 172 Q 1197 155 1226 187 L 1346 242 L 1681 252 L 1700 430 L -205 425 Z",Color.Lerp(haze,ink,.28f));
            g.Fill("M 607 223 L 712 158 L 780 115 Q 801 104 815 118 L 780 148 L 760 179 L 715 207 L 692 240 Z",Alpha(sun,.15f));
            g.Fill("M 42 254 L 142 175 Q 186 132 211 153 L 179 178 L 159 212 Q 110 226 103 259 Z",Alpha(sun,.095f));
            g.Fill("M 1087 215 L 1162 172 Q 1185 158 1207 174 L 1161 202 L 1135 245 L 1043 252 Z",Alpha(sun,.12f));
            g.Fill("M -207 385 L -64 320 L 47 316 L 128 275 L 177 248 L 225 230 L 279 263 L 349 305 L 486 282 L 601 329 L 703 309 L 830 231 Q 868 206 898 232 L 960 276 L 1043 304 L 1135 288 L 1280 323 L 1437 262 L 1683 310 L 1700 575 L -207 575 Z",Color.Lerp(haze,ink,.46f));
            g.Fill("M 703 309 L 830 231 Q 853 216 868 220 L 830 248 L 808 277 L 763 306 L 799 344 Z",Alpha(haze,.26f));
            g.Fill("M -212 438 Q -12 361 103 374 Q 192 381 288 337 L 382 313 Q 421 309 475 345 Q 533 394 616 414 Q 737 439 883 383 Q 1011 319 1097 359 Q 1171 423 1269 395 Q 1395 351 1655 445 L 1690 730 L -212 730 Z",Color.Lerp(haze,ink,.66f));
            g.Fill("M -214 581 Q 10 501 164 531 Q 349 580 514 522 Q 642 477 755 498 Q 952 538 1067 507 Q 1266 460 1698 570 L 1698 924 L -214 924 Z",valley);
            for(int i=0;i<5;i++)
            {
                float x=(i*293+45)+Mathf.Sin(drift*.17f+i*1.6f)*38;
                g.Push(x,260+i*57,2.4f,.13f);
                g.Glow(0,0,126,Alpha(sun,.22f-i*.013f));
                g.Pop();
            }
            g.Pop();
            for(int i=0;i<30;i++)
            {
                float x=Mathf.Repeat(i*193.12f+drift*(2+i%4),InkFollowCamera.Width);
                float y=58+i*61%399+Mathf.Sin(drift*.63f+i*2.9f)*8;
                float sparkle=.17f+.13f*Mathf.Sin(drift*1.13f+i*.91f);
                g.Ellipse(x,y,i%6==0?1.72f:.88f,1.1f,Alpha(sun,sparkle),7);
            }
        }

        void PaintFollowTile(ValleyIllustration g,VertexHelper mesh,Vector2 offset,int tile,Color stone,Color shade,Color fog)
        {
            var grid=follow.Grid(tile);
            char mark=state.Level.Floor[tile];
            bool wall=mark=='#',water=mark is '~' or '=';
            float surface=follow.SurfaceAt(tile);
            if(mark=='=')surface-=.13f;
            float depth=follow.Depth(tile);
            float air=Mathf.Clamp01((depth-4)/16)*.69f;
            Color light=Color.Lerp(Pale,fog,air);
            Color mortar=Color.Lerp(Color.Lerp(shade,Blue,.31f),fog,air);
            Color cap=wall?Color.Lerp(shade,stone,.27f):stone;
            if(water)cap=Hex(theme==6?"437392":"568F8C");
            float tone=(tile*37+theme*11)%23/22f;
            cap=Color.Lerp(Color.Lerp(cap,tone<.47f?shade:light,Mathf.Abs(tone-.47f)*.24f),fog,air);

            if(mark=='^')
            {
                PaintFollowStair(mesh,offset,tile,grid,cap,light,mortar);
                return;
            }

            if(!water)
            {
                for(int edge=0;edge<4;edge++)
                {
                    int next=state.Level.Next(tile,FollowEdges[edge]);
                    float adjacent=follow.HeightAt(tile)-.65f;
                    if(next>=0 && state.Level.Floor[next]!='_')
                        adjacent=follow.SurfaceAt(next)-(state.Level.Floor[next]=='='?.13f:0);
                    if(next>=0 && state.Level.Floor[next]=='^' && edge is 1 or 3)
                        adjacent=follow.StairTop(next,edge==1?0:InkFollowCamera.StairTreads-1);
                    if(adjacent>=surface-.005f)continue;
                    var a=grid+FollowCorners[edge];
                    var b=grid+FollowCorners[(edge+1)%4];
                    Vector2Int e=FollowEdges[edge];
                    if(!follow.FacesCamera(World((a+b)*.5f,surface),new Vector3(e.x,0,e.y)))continue;
                    Color side=Color.Lerp(mortar,cap,edge is 0 or 3?.31f:.13f);
                    FollowQuad(mesh,offset,World(a,surface),World(b,surface),World(b,adjacent),World(a,adjacent),side);
                    float band=surface-.043f;
                    if(band-.026f>adjacent)
                        FollowQuad(mesh,offset,World(a,band),World(b,band),World(b,band-.026f),World(a,band-.026f),
                            Color.Lerp(side,light,.37f));
                    float lower=surface-.34f;
                    if(lower>adjacent)
                        FollowQuad(mesh,offset,World(a,lower),World(b,lower),World(b,lower-.014f),World(a,lower-.014f),mortar);
                }
            }

            FollowTileTop(mesh,offset,grid,surface,.50f,wall?mortar:Color.Lerp(cap,mortar,.27f));
            FollowTileTop(mesh,offset,grid,surface+.002f,water?.50f:.489f,cap);
            if(water)
            {
                PaintFollowWater(g,tile,grid,surface,light,air);
                if(mark=='=' && state.Active('B'))PaintFollowBridge(mesh,offset,tile,grid,follow.HeightAt(tile),mortar,air,fog);
                return;
            }

            if(wall)
            {
                FollowTileTop(mesh,offset,grid,surface+.004f,.432f,Color.Lerp(cap,light,.17f));
                FollowTileTop(mesh,offset,grid,surface+.006f,.412f,cap);
                PaintFollowWallDetail(g,tile,cap,light,air);
            }
            else if(air<.55f && follow.Visible(tile))
                PaintFollowPavingDetails(g,mesh,offset,tile,grid,surface,cap,light,mortar,air);
        }

        void PaintFollowStair(VertexHelper mesh,Vector2 offset,int tile,Vector2 grid,Color stone,Color light,Color mortar)
        {
            bool fromBelow=follow.FacesCamera(World(grid,follow.HeightAt(tile)),Vector3.left);
            float north=grid.y-.50f,south=grid.y+.50f;
            for(int index=0;index<InkFollowCamera.StairTreads;index++)
            {
                int tread=fromBelow?InkFollowCamera.StairTreads-1-index:index;
                float left=follow.StairEdge(tile,tread),right=follow.StairEdge(tile,tread+1);
                float top=follow.StairTop(tile,tread),low=follow.StairLow(tile,tread);
                if(fromBelow)
                {
                    Color riser=Color.Lerp(mortar,stone,.27f);
                    FollowQuad(mesh,offset,new Vector3(left,low,north),new Vector3(left,low,south),
                        new Vector3(left,top,south),new Vector3(left,top,north),riser);
                    FollowQuad(mesh,offset,new Vector3(left,top-.051f,north),new Vector3(left,top-.051f,south),
                        new Vector3(left,top-.027f,south),new Vector3(left,top-.027f,north),Color.Lerp(riser,light,.41f));
                }
                Color face=Color.Lerp(stone,light,(tread+tile)%3*.045f);
                FollowQuad(mesh,offset,new Vector3(left,top,north),new Vector3(right,top,north),
                    new Vector3(right,top,south),new Vector3(left,top,south),face);
                FollowQuad(mesh,offset,new Vector3(left+.012f,top+.002f,north+.020f),new Vector3(left+.043f,top+.002f,north+.020f),
                    new Vector3(left+.043f,top+.002f,south-.020f),new Vector3(left+.012f,top+.002f,south-.020f),
                    Color.Lerp(face,light,.56f));
            }
        }

        void PaintFollowPavingDetails(ValleyIllustration g,VertexHelper mesh,Vector2 offset,int tile,
            Vector2 grid,float surface,Color cap,Color light,Color mortar,float air)
        {
            surface+=.005f;
            float fade=1-air;
            bool near=follow.Depth(tile)<10;
            if(near)
            {
                // Narrow lit bevels and contact shadows lie on the stone plane at every bearing.
                FollowQuad(mesh,offset,World(grid+new Vector2(-.488f,-.488f),surface),
                    World(grid+new Vector2(.488f,-.488f),surface),World(grid+new Vector2(.467f,-.462f),surface),
                    World(grid+new Vector2(-.468f,-.462f),surface),Alpha(light,.34f*fade));
                FollowQuad(mesh,offset,World(grid+new Vector2(-.488f,-.488f),surface),
                    World(grid+new Vector2(-.467f,-.460f),surface),World(grid+new Vector2(-.467f,.464f),surface),
                    World(grid+new Vector2(-.488f,.488f),surface),Alpha(light,.23f*fade));
                for(int edge=0;edge<4;edge++)
                {
                    int next=state.Level.Next(tile,FollowEdges[edge]);
                    if(next<0 || state.Level.Floor[next]!='#')continue;
                    var a=FollowCorners[edge];
                    var b=FollowCorners[(edge+1)%4];
                    FollowQuad(mesh,offset,World(grid+a,surface),World(grid+b,surface),
                        World(grid+b*.73f,surface),World(grid+a*.73f,surface),Alpha(mortar,.14f*fade));
                }
            }

            if((tile+theme)%3==0 || state.Level.Floor[tile]!='.')return;
            float direction=tile%2==0?1:-1;
            float shift=((tile*11%9)-4)*.049f;
            var start=grid+new Vector2(-.38f*direction,shift-.10f);
            var bend=grid+new Vector2(-.11f*direction,shift+.21f);
            var middle=grid+new Vector2(.095f*direction,shift+.13f);
            var end=grid+new Vector2(.33f*direction,shift+.20f);
            float weight=Mathf.Max(.62f,follow.UnitAt(tile)*.0087f);
            g.Thread(follow.Project(World(start,surface)),follow.Project(World(bend,surface)),
                follow.Project(World(middle,surface)),Alpha(mortar,.24f*fade),weight,8);
            g.Thread(follow.Project(World(middle,surface)),follow.Project(World(middle+new Vector2(.16f*direction,-.025f),surface)),
                follow.Project(World(end,surface)),Alpha(mortar,.18f*fade),weight*.80f,6);
            var fleck=grid+new Vector2(.19f*direction,-.24f+shift*.5f);
            FollowQuad(mesh,offset,World(fleck+new Vector2(-.055f,0),surface),World(fleck+new Vector2(.017f,-.017f),surface),
                World(fleck+new Vector2(.074f,.019f),surface),World(fleck+new Vector2(-.016f,.038f),surface),
                Alpha(Color.Lerp(light,cap,.37f),.41f*fade));
        }

        void PaintFollowWater(ValleyIllustration g,int tile,Vector2 grid,float surface,Color light,float air)
        {
            if(!follow.Visible(tile) || tile%3==0)return;
            float time=still?0:Time.unscaledTime;
            float phase=Mathf.Repeat(time*.26f+tile*.267f,1);
            for(int i=0;i<2;i++)
            {
                float z=Mathf.Repeat(phase+i*.51f,1)-.5f;
                var a=follow.Project(World(grid+new Vector2(-.44f,z),surface+.004f));
                var b=follow.Project(World(grid+new Vector2(.01f,z+.08f),surface+.004f));
                var c=follow.Project(World(grid+new Vector2(.42f,z-.014f),surface+.004f));
                g.Thread(a,b,c,Alpha(light,Mathf.Sin((z+.5f)*Mathf.PI)*(.39f-air*.24f)),
                    Mathf.Max(.8f,follow.UnitAt(tile)*.019f),7);
            }
        }

        void PaintFollowBridge(VertexHelper mesh,Vector2 offset,int tile,Vector2 grid,float surface,
            Color mortar,float air,Color fog)
        {
            var timber=Color.Lerp(Hex("B48155"),fog,air);
            var trim=Color.Lerp(Hex("E8C486"),fog,air);
            float rise=RuleLight('B',.46f);
            if(rise<.005f)return;
            float split=.36f*rise;
            surface+=.012f;
            for(int plank=0;plank<5;plank++)
            {
                float start=-.5f+plank*.2f, end=start+.187f;
                var a=grid+new Vector2(start,-split);
                var b=grid+new Vector2(end,-split);
                var c=grid+new Vector2(end,split);
                var d=grid+new Vector2(start,split);
                Color wood=Color.Lerp(timber,trim,((tile+plank*7)%5)*.045f);
                FollowQuad(mesh,offset,World(a,surface),World(b,surface),World(c,surface),World(d,surface),wood);
                FollowQuad(mesh,offset,World(a,surface-.048f),World(b,surface-.048f),World(b,surface),World(a,surface),mortar);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float edge=side*(split-.018f);
                FollowQuad(mesh,offset,World(grid+new Vector2(-.5f,edge-.015f),surface+.008f),
                    World(grid+new Vector2(.5f,edge-.015f),surface+.008f),World(grid+new Vector2(.5f,edge+.015f),surface+.008f),
                    World(grid+new Vector2(-.5f,edge+.015f),surface+.008f),trim);
            }
        }

        void PaintFollowWallDetail(ValleyIllustration g,int tile,Color cap,Color light,float air)
        {
            if(!follow.Visible(tile))return;
            var grid=follow.Grid(tile);
            float depth=follow.Depth(tile);
            float scale=follow.UnitAt(tile)/68;
            var point=follow.Point(tile);
            bool boundary=grid.x==0 || grid.y==0 || grid.x==state.Level.Width-1 || grid.y==state.Level.Height-1;
            if(!boundary || depth<6.7f)return;
            int fixture=(tile+theme)%5;
            g.Opacity=1-air*.52f;
            g.Push(point.x,point.y,scale*.86f,scale*.86f);
            if(fixture==2)
            {
                if(theme is 1 or 3 or 7)Willow(g,cap);
                else Post(g,cap,light,false,theme);
            }
            else if(fixture==0)
            {
                g.Push(-10,-2,1.3f,1.3f);
                WallPlant(g,theme is 1 or 3 or 7);
                g.Pop();
            }
            g.Pop();
            g.Opacity=1;
        }

        static Vector3 World(Vector2 point,float elevation)=>new(point.x,elevation,point.y);

        void FollowTileTop(VertexHelper mesh,Vector2 offset,Vector2 center,float surface,float radius,Color color)
            =>FollowQuad(mesh,offset,World(center+new Vector2(-radius,-radius),surface),
                World(center+new Vector2(radius,-radius),surface),World(center+new Vector2(radius,radius),surface),
                World(center+new Vector2(-radius,radius),surface),color);

        void FollowQuad(VertexHelper mesh,Vector2 offset,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color)
        {
            // Clip each face on the near plane before dividing by depth. A close paving
            // edge can cross the camera without inverting into a giant on-screen triangle.
            int count=0;
            ClipFollowEdge(d,a,ref count);
            ClipFollowEdge(a,b,ref count);
            ClipFollowEdge(b,c,ref count);
            ClipFollowEdge(c,d,ref count);
            if(count<3)return;
            var min=new Vector2(float.PositiveInfinity,float.PositiveInfinity);
            var max=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
            for(int i=0;i<count;i++)
            {
                var p=follow.Project(followClip[i]);
                followScreen[i]=p;
                min=Vector2.Min(min,p);
                max=Vector2.Max(max,p);
            }
            if(max.x<0 || max.y<0 || min.x>InkFollowCamera.Width || min.y>InkFollowCamera.Height)return;
            int first=mesh.currentVertCount;
            for(int i=0;i<count;i++)FollowVertex(mesh,offset,followScreen[i],color);
            for(int i=1;i<count-1;i++)mesh.AddTriangle(first,first+i,first+i+1);
        }

        void ClipFollowEdge(Vector3 from,Vector3 to,ref int count)
        {
            float a=follow.Depth(from),b=follow.Depth(to);
            bool aVisible=a>=InkFollowCamera.Near,bVisible=b>=InkFollowCamera.Near;
            if(aVisible!=bVisible)
                followClip[count++]=Vector3.LerpUnclamped(from,to,(InkFollowCamera.Near-a)/(b-a));
            if(bVisible)followClip[count++]=to;
        }

        static void FollowBand(VertexHelper mesh,Vector2 offset,float y0,float y1,Color top,Color bottom)
        {
            int first=mesh.currentVertCount;
            FollowVertex(mesh,offset,new Vector2(0,y0),top);
            FollowVertex(mesh,offset,new Vector2(InkFollowCamera.Width,y0),top);
            FollowVertex(mesh,offset,new Vector2(InkFollowCamera.Width,y1),bottom);
            FollowVertex(mesh,offset,new Vector2(0,y1),bottom);
            mesh.AddTriangle(first,first+1,first+2);
            mesh.AddTriangle(first,first+2,first+3);
        }

        static void FollowVertex(VertexHelper mesh,Vector2 offset,Vector2 p,Color color)
            =>mesh.AddVert(new Vector3(offset.x+p.x,offset.y-p.y,0),(Color32)color,Vector2.zero);
    }
}
