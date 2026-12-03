using System;
using System.Collections.Generic;
using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt : MaskableGraphic
    {
        internal static readonly Color Night=Hex("131D27"), Ink=Hex("1B2B32"), Jade=Hex("3D7E78"),
            Pale=Hex("F9E8C4"), Gold=Hex("F4BE72"), Rust=Hex("B84B44"), Blue=Hex("243D51"), Slate=Hex("466575");
        internal const float MirrorDuration=.90f;
        internal const float RestorationDuration=1.18f;
        internal float CompletionDelay=>still?.05f:RestorationDuration+JumpContactDelay;
        float JumpContactDelay=>jumping && !still?stepDuration*.72f:0;
        internal int CueTile=-1;
        internal float[] CourtyardLight,CourtyardDusk;
        float RoomLight(int tile)=>CourtyardLight==null?1:CourtyardLight[tile];
        float RoomDusk(int tile)=>CourtyardDusk==null?0:CourtyardDusk[tile]*(1-RoomLight(tile));
        const float WalkDuration=.178f,CruiseDuration=.156f,PushDuration=.228f,BumpDuration=.14f,JumpDuration=.48f;
        InkState state;
        bool front,cover,still;
        int theme;
        float unit,redraw,transition,walkFacing=1,bump=-1,stepDuration=WalkDuration;
        Vector2 strideStart, previousKeeper;
        Vector2 strideEnd, heading=Vector2.right, blockedHeading;
        Vector2[] wordStart, previousWords;
        int previousPlayer, mirrorEntry=-1, stepCount;
        int[] previousBlocks;
        bool inMotion,pushing,jumping,walkingStride,joinedStride,streamingStride;
        Vector2Int strideDirection;
        float collected=-20,restored=-20;
        bool carrying;
        System.Collections.Generic.Queue<int> walkTrail;
        readonly System.Collections.Generic.Dictionary<char,float> changes=new();
        readonly System.Collections.Generic.Dictionary<char,bool> current=new();
        readonly List<(float depth,int kind,int index,Vector2 at)> foreground=new();
        static readonly Comparison<(float depth,int kind,int index,Vector2 at)> PaintOrder=(a,b)=>
        {
            int depth=a.depth.CompareTo(b.depth);
            if(depth!=0)return depth;
            int layer=a.kind.CompareTo(b.kind);
            return layer!=0?layer:a.index.CompareTo(b.index);
        };

        internal static InkArt Mount(RectTransform r,InkState state,float unit,int theme,bool front,bool cover,bool still)
        {
            var art=r.gameObject.AddComponent<InkArt>();
            art.state=state;art.unit=unit;art.theme=theme;art.front=front;art.cover=cover;art.still=still;art.raycastTarget=false;
            art.carrying=state?.HasEmber??false;
            if(state!=null)
                foreach(char mechanism in state.Mechanisms)art.current[mechanism]=state.Active(mechanism);
            return art;
        }

        internal void CaptureStep()
        {
            previousPlayer=state.Player;
            previousKeeper=KeeperPosition();
            if(previousWords==null)previousWords=new Vector2[state.Blocks.Length];
            for(int i=0;i<previousWords.Length;i++)previousWords[i]=WordCenter(i);
            previousBlocks=state.Blocks;
        }

        internal float Step(Vector2Int direction,bool moved,int mirror,bool hop=false,bool stream=false)
        {
            if(moved && direction!=Vector2Int.zero)AvatarFacing=direction;
            int approached=state.Level.Next(previousPlayer,direction);
            if(approached>=0 && approached!=previousPlayer)heading=(At(approached)-At(previousPlayer)).normalized;
            if(Mathf.Abs(heading.x)>.01f)walkFacing=Mathf.Sign(heading.x);
            jumping=hop && mirror<0;
            if(moved || jumping)
            {
                inMotion=true;strideStart=previousKeeper;mirrorEntry=mirror;
                strideEnd=At(mirror>=0?mirror:state.Player);
                bool stoneMoved=!ReferenceEquals(previousBlocks,state.Blocks);
                pushing=stoneMoved && previousPlayer!=state.Player;
                float now=Time.unscaledTime;
                bool walk=moved && previousPlayer!=state.Player && mirror<0 && !jumping && !stoneMoved;
                joinedStride=walk && walkingStride && now-transition-stepDuration<.065f &&
                    Vector2.Dot(strideDirection,direction)>0;
                streamingStride=walk && stream && !state.Solved;
                walkingStride=walk;
                strideDirection=direction;
                bool diagonal=direction.x!=0 && direction.y!=0;
                float pace=joinedStride?CruiseDuration:WalkDuration;
                stepDuration=mirror>=0?MirrorDuration:jumping?JumpDuration:stoneMoved?PushDuration:pace*(diagonal?1.31f:1);
                bump=-1;
                if(wordStart==null)wordStart=new Vector2[previousWords.Length];
                System.Array.Copy(previousWords,wordStart,previousWords.Length);
                transition=now;
                if(previousPlayer!=state.Player || jumping)stepCount++;
                if(!carrying && state.HasEmber)collected=transition+JumpContactDelay;
                if(state.Solved)restored=transition+JumpContactDelay;
                carrying=state.HasEmber;
                foreach(char mechanism in state.Mechanisms)
                {
                    bool active=state.Active(mechanism);
                    if(current[mechanism]!=active)changes[mechanism]=transition+(stoneMoved?stepDuration*.46f:0);
                    current[mechanism]=active;
                }
            }
            else
            {
                walkingStride=false;
                blockedHeading=heading;
                bump=Time.unscaledTime;
            }
            SetVerticesDirty();
            return moved || jumping?(still?.085f:stepDuration):BumpDuration;
        }

        internal void Snap()
        {
            wordStart=null;inMotion=false;pushing=false;jumping=false;walkingStride=false;mirrorEntry=-1;bump=-1;
            changes.Clear();
            carrying=state.HasEmber;collected=restored=-20;
            foreach(char mechanism in state.Mechanisms)current[mechanism]=state.Active(mechanism);
            SetVerticesDirty();
        }

        internal void AttachWalkTrail(System.Collections.Generic.Queue<int> trail)=>walkTrail=trail;
        internal void RefreshWalkTrail()=>SetVerticesDirty();

        void Update()
        {
            if(follow!=null || still || !front&&!cover)return;
            float interval=front && (Progress()<1 || BumpProgress()<1 || state.Solved && Time.unscaledTime-restored<RestorationDuration)
                ? .015f : .042f;
            if(Time.unscaledTime-redraw<interval)return;
            redraw=Time.unscaledTime;SetVerticesDirty();
        }

        float TravelerUnit
        {
            get
            {
                if(follow==null)return unit;
                float size=follow.UnitAt(TravelerTile);
                if(!inMotion || still || mirrorEntry>=0 || previousPlayer==state.Player)return size;
                float phase=Progress();
                float stride=jumping?JumpStride(phase):StrideEase(WalkPhase(phase));
                return Mathf.Lerp(follow.UnitAt(previousPlayer),size,stride);
            }
        }

        internal float WordUnit(int i)
        {
            if(follow==null)return unit;
            int tile=state.Blocks[i],old=previousBlocks==null?tile:previousBlocks[i];
            float size=tile<0?TravelerUnit*.81f:follow.UnitAt(tile);
            if(old==tile || still)return size;
            return Mathf.Lerp(old<0?TravelerUnit*.81f:follow.UnitAt(old),size,Ease(.11f,.86f,Progress()));
        }

        internal Vector2 WordCenter(int i)
        {
            int tile=state.Blocks[i];
            bool held=tile<0;
            float bob=still?0:Mathf.Sin(Time.unscaledTime*3.4f)*.027f;
            float wordUnit=WordUnit(i);
            Vector2 offset=follow==null?new Vector2(.78f,-.56f+bob):new Vector2(.81f,-.49f+bob);
            var now=held?KeeperPosition()+offset*wordUnit:
                follow==null?At(tile):follow.PropPoint(tile,.43f);
            if(held && jumping && !still)now.y-=JumpLift(Progress())*TravelerScale;
            if(wordStart==null || still || previousBlocks[i]==tile)return now;
            float p=Ease(.11f,.86f,Progress());
            var position=Vector2.Lerp(wordStart[i],now,p);
            float lift=held || previousBlocks[i]<0?.11f*wordUnit:2.1f;
            position.y-=Mathf.Sin(p*Mathf.PI)*lift;
            return position;
        }

        float Progress()=>still || !inMotion?1:Mathf.Clamp01((Time.unscaledTime-transition)/stepDuration);
        float BumpProgress()=>still || bump<0?1:Mathf.Clamp01((Time.unscaledTime-bump)/BumpDuration);
        Vector2 At(int n)=>follow==null?projection.Point(n):follow.Point(n);
        static float Ease(float start,float end,float value)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,value));
        internal int TravelerTile=>mirrorEntry>=0 && Progress()<.55f?mirrorEntry:state.Player;

        internal Vector2 TravelerGrid
        {
            get
            {
                Vector2 Grid(int at)=>new(at%state.Level.Width,at/state.Level.Width);
                float p=Progress();
                if(!inMotion || still || mirrorEntry>=0 && p>=.55f)return Grid(state.Player);
                int end=mirrorEntry>=0?mirrorEntry:state.Player;
                float stride=jumping?JumpStride(p):StrideEase(WalkPhase(p));
                return Vector2.Lerp(Grid(previousPlayer),Grid(end),stride);
            }
        }

        Vector2 KeeperPosition()
        {
            if(follow!=null)return follow.Point(TravelerGrid,TravelerTile);
            float p=Progress();
            var target=At(state.Player);
            if(!inMotion || still)return target;
            if(mirrorEntry>=0 && p>=.55f)return target;
            return Vector2.Lerp(strideStart,strideEnd,jumping?JumpStride(p):StrideEase(WalkPhase(p)));
        }

        float TravelerScale=>TravelerUnit*(follow==null?1:1.12f)/63;
        internal float TrailKeeperUnit=>TravelerUnit;
        internal Vector2 TrailKeeperPoint=>KeeperPosition()-new Vector2(0,
            jumping && !still?JumpLift(Progress())*TravelerScale:0);
        static float JumpStride(float phase)=>Ease(.17f,.68f,phase);
        static float JumpLift(float progress)
        {
            float flight=Mathf.InverseLerp(.17f,.71f,progress);
            return 104*flight*(1-flight);
        }
        float WalkPhase(float progress)=>mirrorEntry>=0?Mathf.Clamp01(progress/.27f):
            strideStart==strideEnd?1:progress;
        Vector2 StrideSpan()
        {
            if(follow==null)return strideEnd-strideStart;
            return At(mirrorEntry>=0?mirrorEntry:state.Player)-At(previousPlayer);
        }

        float StrideEase(float phase)
        {
            if(pushing)return Ease(.07f,.93f,phase);
            float entry=joinedStride?.94f:.23f,exit=streamingStride?.90f:.20f;
            float remaining=1-phase;
            // Keep planted steps precise while allowing adjacent strides to share speed.
            return phase*phase*(3-2*phase)+entry*phase*remaining*remaining-exit*phase*phase*remaining;
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r=rectTransform.rect;
            var g=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(r.xMin,r.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),
                Mathf.Abs(rectTransform.lossyScale.x));
            if(cover){PrintCover(g,r.width,r.height);return;}
            if(front){PaintForeground(g);return;}
            if(CourtyardDusk!=null)PaintCourtyardMist(g,mesh);
            if(follow!=null)PaintFollowGround(g,mesh);
            else if(projection.Angled)Diorama(g);
            else PaintOverheadGround(g,mesh);
        }

        void PaintForeground(ValleyIllustration g)
        {
            bool chase=follow!=null,angled=projection.Angled;
            float scale=angled?projection.HalfWidth/34:unit/68;
            float pavingHeight=angled?projection.HalfHeight/16:scale;
            float SortDepth(int tile,Vector2 point)=>chase?-follow.Depth(tile):point.y;
            foreground.Clear();
            for(int i=0;i<state.Level.Floor.Length;i++)
            {
                g.Opacity=RoomLight(i);
                if(g.Opacity<=0)continue;
                char tile=state.Level.Floor[i];
                bool plate=InkLevel.IsPlate(tile);
                bool gate=tile is '+' or ':';
                bool water=tile is '~' or '=';
                bool mechanism=plate || gate || tile is '!' or '*' or 'X' or 'O';
                bool ember=tile=='#' && i%(angled?17:12)==(angled?2:1);
                if(!mechanism && !water && !ember || chase && !follow.Visible(i))continue;
                var at=At(i);
                float featureScale=chase?follow.UnitAt(i)/68:scale;
                // A threshold or board is paving, even if it is animated. Paint it before any feet.
                if(plate || gate || water && !chase)
                {
                    g.Push(at.x,at.y,featureScale,chase?featureScale*.76f:pavingHeight);
                    if(plate)LandingSurface(g,tile,angled);
                    else if(gate)GateThreshold(g,RuleLight(tile=='+'?'D':'E',.32f),angled);
                    else
                    {
                        if(tile=='=')
                            RoutedBridge(g,i,angled);
                        if(CourtyardLight==null && (tile=='~' || !state.Active('B')))
                        {
                            if(angled)DioramaWaterline(g,i);
                            else Weather(g,tile,i);
                        }
                    }
                    g.Pop();
                }
                if((mechanism || ember) && (!chase || follow.PropVisible(i)))
                {
                    Vector2 origin=chase?follow.PropPoint(i,plate?.07f:.22f):at;
                    foreground.Add((SortDepth(i,at),0,i,origin));
                }
            }
            g.Opacity=1;
            DrawWalkTrail(g);
            RuleTraces(g);
            if(CueTile>=0 && CueTile<state.Level.Floor.Length && (!chase || follow.Visible(CueTile)))
            {
                g.Opacity=RoomLight(CueTile);
                var cue=At(CueTile);
                float cueScale=chase?follow.UnitAt(CueTile)/68:scale;
                g.Push(cue.x,cue.y,cueScale,chase?cueScale*.82f:pavingHeight*(angled?1:1.55f));
                DrawTileCue(g,still?0:Time.unscaledTime);
                g.Pop();
                g.Opacity=1;
            }
            var feet=KeeperPosition();
            float travelerDepth=chase?-follow.Depth(TravelerGrid,TravelerTile):feet.y;
            float travelerUnit=TravelerUnit;
            float wordClearance=0;
            for(int i=0;i<state.Blocks.Length;i++)
            {
                var at=WordCenter(i);
                int tile=state.Blocks[i];
                if(chase && (FollowWordInFront(i) || !follow.PropVisible(tile)))continue;
                float depth=tile<0?travelerDepth+.03f:tile==state.Player?travelerDepth+.01f:SortDepth(tile,at)+.01f;
                foreground.Add((depth,1,i,at));
                if(tile>=0)
                    wordClearance=Mathf.Max(wordClearance,1-Mathf.InverseLerp(.02f,.84f,Vector2.Distance(at,feet)/travelerUnit));
            }
            if(!chase)foreground.Add((travelerDepth+.02f,2,state.Player,feet));
            foreground.Sort(PaintOrder);
            foreach(var feature in foreground)
            {
                if(feature.kind==2)
                {
                    // Keep the stone centered on its paving, especially after placement.
                    g.Push(-.73f*travelerUnit*wordClearance,.09f*travelerUnit*wordClearance);
                    DrawTraveler(g);
                    g.Pop();
                    continue;
                }
                if(feature.kind==1)
                {
                    PaintWord(g,feature.index,feature.at);
                    continue;
                }
                float size=chase?follow.UnitAt(feature.index)/68:scale;
                g.Opacity=RoomLight(feature.index);
                g.Push(feature.at.x,feature.at.y,size,size);
                char tile=state.Level.Floor[feature.index];
                if(angled)DioramaObject(g,tile,feature.index);
                else
                {
                    Object(g,tile);
                    Weather(g,tile,feature.index);
                }
                g.Pop();
                g.Opacity=1;
            }
            if(state.Solved && !still && (!chase || follow.Visible(state.Level.Exit)))
                DrawRestoration(g,At(state.Level.Exit),Time.unscaledTime-restored);
        }

        void PaintWord(ValleyIllustration g,int index,Vector2 at)
        {
            int position=state.Blocks[index];
            bool held=position<0;
            char tile=held?' ':state.Level.Floor[position];
            char word=state.Level.Initial[index].verb;
            bool plate=InkLevel.IsPlate(tile);
            bool match=InkLevel.Expected(tile)==word;
            float size=WordUnit(index)/68;
            g.Push(at.x,at.y,size,size);
            Tag(g,word,plate&&match,plate&&!match,held,still?0:Time.unscaledTime);
            g.Pop();
        }

        internal bool FollowWordInFront(int i)
        {
            int tile=state.Blocks[i];
            if(tile<0 || previousBlocks!=null && previousBlocks[i]<0 && Progress()<.47f)return true;
            return tile!=state.Player && follow.Depth(tile)<follow.Depth(TravelerGrid,TravelerTile)-.08f;
        }

        internal void PaintFollowTraveler(ValleyIllustration g)
        {
            Vector2 feet=KeeperPosition();
            float size=TravelerUnit,clearance=0;
            for(int i=0;i<state.Blocks.Length;i++)
                if(state.Blocks[i]>=0)
                    clearance=Mathf.Max(clearance,1-Mathf.InverseLerp(.02f,.84f,Vector2.Distance(WordCenter(i),feet)/size));
            g.Push(-.73f*size*clearance,.09f*size*clearance);
            DrawTraveler(g);
            g.Pop();
            for(int i=0;i<state.Blocks.Length;i++)
            {
                int tile=state.Blocks[i];
                if(FollowWordInFront(i) && (tile<0 || follow.PropVisible(tile)))PaintWord(g,i,WordCenter(i));
            }
        }

        static Color ColorFor(char t)=>t switch {
            'o' or 'D' or 'E'=>Hex("BF6555"),'l' or 'L'=>Hex("E9AF63"),'b' or 'B'=>Hex("81BBB0"),_=>Hex("ACABC9")};

        void Object(ValleyIllustration g,char tile)
        {
            float t=still?0:Time.unscaledTime;
            if(InkLevel.IsPlate(tile))
            {
                WordLanding(g,tile,false,t);
                return;
            }
            if(tile=='+' || tile==':')
            {
                char seal=tile=='+'?'D':'E';
                float slide=RuleLight(seal,.32f);
                Gate(g,slide,tile==':');
            }
            if(tile=='!')
            {
                float calm=RuleLight('W',.45f);
                float a=Mathf.Lerp(.91f,.17f,calm);
                for(int i=0;i<4;i++)
                {
                    float d=Mathf.Sin(t*4.8f+i*.8f)*Mathf.Lerp(7,1.3f,calm);
                    g.Push(d,i*9-16);
                    g.Stroke("M -29 3 Q -5 -10 19 0 Q 36 7 25 11",Alpha(Ink,a*.28f),3.7f);
                    g.Stroke("M -29 3 Q -5 -10 19 0 Q 36 7 25 11",Alpha(Pale,a),1.8f);
                    g.Pop();
                }
            }
            if(tile=='O')MoonMirror(g,t,mirrorEntry>=0?1-Progress():0);
            if(tile=='*')
            {
                EmberCradle(g,t);
                if(state.HasEmber && !still)EmberBurst(g,t-collected);
            }
            if(tile=='X')LanternStand(g,t);
        }

        static void Gate(ValleyIllustration g,float open,bool square)
        {
            if(open>0)
            {
                g.Push(8,19,1.44f,.56f);
                g.Glow(0,0,29,Alpha(Gold,.49f*open));
                g.Pop();
            }
            Color paint=Color.Lerp(Hex("A94138"),Hex("BD754A"),open);
            var shadow=Hex("643E50");
            g.Shape("M -29 25 L -24 -15 L -13 -15 L -16 25 Z",paint,Ink,1.25f);
            g.Shape("M 16 25 L 13 -15 L 24 -15 L 29 25 Z",shadow,Ink,1.25f);
            g.Stroke("M -23 -13 L -26 22",Alpha(Gold,.85f),1.2f);
            g.Stroke("M 17 -13 L 21 22",Alpha(Gold,.64f),1.2f);
            g.Fill("M -31 23 L -15 23 L -14 28 L -32 28 Z",shadow);
            g.Fill("M 15 23 L 30 23 L 32 28 L 14 28 Z",shadow);
            if(open<1)
            {
                float panel=Mathf.Max(.3f,14*(1-open));
                g.Quad(-14,-8,panel,31,Hex("8B4144"));
                g.Quad(14-panel,-8,panel,31,Hex("783F49"));
                g.Quad(-14,2,panel,1,Alpha(Pale,.36f));
                g.Quad(14-panel,2,panel,1,Alpha(Pale,.36f));
                g.Quad(-14,16,panel,1,Alpha(Night,.42f));
                g.Quad(14-panel,16,panel,1,Alpha(Night,.42f));
                if(open<.15f)
                {
                    if(square)g.Shape("M 0 3 L 6 10 L 0 17 L -6 10 Z",Gold,Ink,1.1f);
                    else g.Ellipse(0,10,5,4,Gold,14);
                }
            }
            if(open>0)
            {
                g.Quad(-11,-5,2,25,Alpha(Gold,open));
                g.Quad(9,-5,2,25,Alpha(Gold,open));
            }
            g.Fill("M -25 -15 Q 0 -8 25 -15 L 19 -8 Q 0 -3 -20 -8 Z",shadow);
            g.Shape("M -38 -19 Q -22 -21 -16 -32 Q 0 -27 15 -34 Q 22 -23 38 -21 L 34 -15 Q 1 -8 -34 -14 Z",
                paint,Ink,1.35f);
            g.Fill("M 9 -29 Q 13 -31 15 -34 Q 22 -23 38 -21 L 34 -15 Q 22 -14 12 -12 Q 17 -23 9 -29 Z",shadow);
            g.Stroke("M -35 -18 Q -7 -12 7 -14 Q 23 -15 35 -20",Gold,1.42f);
            g.Stroke("M -29 -20 Q -16 -23 -11 -28",Alpha(Pale,.65f),1f);
            g.Stroke("M -4 -16 Q 0 -21 -1 -26",Alpha(Pale,.51f),1f);
        }

        static void Tag(ValleyIllustration g,char word,bool active,bool wrong,bool held,float time)
        {
            Color pigment=ColorFor(word);
            string rim=word switch
            {
                'o'=>"M -30 -19 L -24 -24 L -24 -31 L 24 -31 L 24 -24 L 30 -19 L 30 22 L 23 30 L -23 30 L -30 22 Z",
                'l'=>"M -30 -14 Q -28 -28 -16 -32 Q 0 -37 16 -32 Q 28 -28 30 -14 L 30 20 L 22 30 L -22 30 L -30 20 Z",
                'b'=>"M -30 -12 L -26 -12 L -24 -25 L -15 -32 L 15 -32 L 24 -25 L 26 -12 L 30 -12 L 30 22 L 26 30 L -26 30 L -30 22 Z",
                _=>"M -30 -23 Q -30 -32 -22 -32 L 22 -32 Q 30 -32 30 -23 L 27 -12 L 27 16 L 30 22 Q 30 30 22 30 L -22 30 Q -30 30 -30 22 L -27 16 L -27 -12 Z"
            };
            Color edge=wrong?Rust:Color.Lerp(pigment,Ink,.56f);
            Color face=active?Color.Lerp(Pale,pigment,.38f):Color.Lerp(Hex("F9EDD3"),pigment,.15f);
            if(held)
            {
                float phase=1+Mathf.Sin(time*4)*.11f;
                g.Glow(0,0,49*phase,Alpha(Gold,.44f));
                g.Ellipse(0,38,19,3.8f,Alpha(Gold,.32f),21);
            }
            else g.Ellipse(4,29,34,8,Alpha(Night,.26f),25);
            if(active)g.Glow(0,8,48,Alpha(pigment,.46f));

            g.Push(0,4);
            g.Shape(rim,Color.Lerp(pigment,Ink,.49f),edge,1.3f);
            g.Pop();
            g.Shape(rim,pigment,held?Gold:edge,1.42f);
            g.Shape("M -24 -16 L -17 -26 L 17 -26 L 24 -16 L 24 20 L 19 26 L -19 26 L -24 20 Z",
                face,Alpha(edge,.52f),.82f);
            g.Fill("M 17 -26 L 24 -16 L 24 20 L 19 26 L 16 24 L 21 18 L 21 -15 Z",Alpha(pigment,.23f));
            g.Stroke("M -23 15 L -23 -16 L -17 -25 L 17 -25",Alpha(Hex("FFF7DA"),.94f),1.18f);
            g.Stroke("M -19 25 L 19 25 L 23 20",Alpha(Ink,.34f),.95f);
            g.Stroke("M -17 11 L 17 11",Alpha(Ink,.30f),.72f);
            g.Ellipse(-21,-16,1.25f,1.25f,edge,9);
            g.Ellipse(21,-16,1.25f,1.25f,edge,9);
            g.Shape("M -4 -28 L 0 -31 L 4 -28 L 0 -26 Z",active||held?Gold:Alpha(Pale,.63f),edge,.63f);
            g.Stroke("M -15 29 L -4 29",Alpha(Pale,.48f),.9f);
            g.Stroke("M 4 29 L 15 29",Alpha(Pale,.48f),.9f);
        }

        static void Ember(ValleyIllustration g,float x,float y,bool lit,float t,float size)
        {
            float flicker=Mathf.Sin(t*7)*1.5f+Mathf.Sin(t*13)*.75f;
            g.Push(x,y,size,size);
            if(lit)
            {
                g.Glow(0,-3,39+flicker,Alpha(Hex("E08C5F"),.29f));
                g.Glow(0,-3,25+flicker,Alpha(Gold,.59f));
                for(int i=0;i<5;i++)
                {
                    float phase=Mathf.Repeat(i*.23f+t*.68f,1);
                    float dx=Mathf.Sin(i*2.7f+phase*2.1f)*phase*12;
                    g.Ellipse(dx,-9-phase*23,1.1f,2,Alpha(Gold,.71f*(1-phase)),8);
                }
            }
            g.Push(0,0,1-.045f*flicker,1+.085f*flicker,flicker*2.7f);
            g.Shape("M -10 4 Q -14 -5 -6 -11 Q -2 -12 0 -20 Q 7 -14 10 -6 Q 14 2 7 8 Q -2 15 -10 4 Z",
                lit?Hex("D36F58"):Slate,Ink,1.3f);
            if(lit)
            {
                g.Push(.48f*flicker,1,1,1+.10f*flicker);
                g.Shape("M -6 4 Q -8 -2 -1 -6 Q 1 -8 2 -12 Q 9 -3 6 4 Q -1 9 -6 4 Z",Gold,Pale,.8f);
                g.Pop();
            }
            g.Pop();
            g.Pop();
        }

        void PrintCover(ValleyIllustration g,float width,float height)
        {
            var horizon=Hex("1A2B37");
            var sunlight=Hex("E2A56C");
            float time=still?0:Time.unscaledTime;
            g.Quad(0,0,width,height,Night);
            g.Push((width-1440)*.5f,(height-810)*.5f);
            g.Push(1135,261,1.3f,.93f);
            g.Glow(0,0,510,Alpha(Hex("A28377"),.79f));
            g.Glow(26,-29,263,Alpha(sunlight,.63f));
            g.Pop();
            g.Ellipse(1160,231,102,102,Hex("DFAD78"),74);
            g.Glow(1135,212,162,Alpha(Pale,.42f));
            g.Fill("M 474 448 L 551 397 L 629 379 L 714 295 L 752 288 L 806 310 L 853 270 L 909 288 L 952 339 L 1006 345 Q 1032 327 1089 344 Q 1154 372 1227 339 L 1280 307 L 1354 275 L 1380 287 L 1464 368 L 1719 449 L 1719 570 L 474 570 Z",Hex("6B666D"));
            g.Fill("M 629 379 L 714 295 L 752 288 L 718 343 L 696 349 L 670 384 L 596 412 Z",Alpha(sunlight,.34f));
            g.Fill("M 1196 362 L 1280 307 L 1354 275 L 1329 311 L 1304 317 L 1248 363 Z",Alpha(Pale,.23f));
            g.Fill("M 337 517 Q 477 448 558 438 L 637 406 L 705 417 Q 749 422 817 448 Q 886 468 956 457 Q 1108 413 1208 448 Q 1259 474 1331 446 Q 1455 421 1704 472 L 1704 630 L 337 630 Z",Hex("4C565C"));
            g.Fill("M 383 592 Q 520 520 624 532 Q 735 540 831 582 Q 924 617 968 595 Q 1035 565 1090 570 Q 1185 605 1300 568 Q 1400 527 1694 570 L 1694 737 L 383 737 Z",Hex("344C53"));
            for(int i=0;i<5;i++)
            {
                float drift=Mathf.Sin(time*.17f+i*1.6f)*27;
                g.Push(702+i*181+drift,378+i*58,1.9f,.12f);
                g.Glow(0,0,128,Alpha(Pale,.31f-i*.033f));
                g.Pop();
            }
            g.Fill("M -360 659 Q -68 563 96 591 Q 241 627 391 620 Q 555 605 681 640 Q 855 697 1043 656 Q 1171 637 1246 660 Q 1366 676 1553 604 L 1800 563 L 1800 1250 L -360 1250 Z",horizon);
            g.Fill("M -360 725 Q 111 664 345 716 Q 519 772 723 738 Q 920 689 1137 732 Q 1197 743 1315 711 Q 1547 632 1800 717 L 1800 1250 L -360 1250 Z",Night);
            for(int i=0;i<5;i++)
            {
                float x=865+i*38,y=635-6*i+Mathf.Sin(i)*14;
                g.Thread(new Vector2(x,y),new Vector2(x+45,y-1),new Vector2(x+96,y+2),
                    Alpha(sunlight,.17f+i*.022f),1.2f,9);
            }
            g.Push(1140,603,1.25f,1.13f);
            g.Ellipse(8,51,202,22,Alpha(Night,.43f),42);
            g.Fill("M -183 21 L -64 -20 L 130 -49 L 192 -30 L 100 8 L -81 49 Z",Hex("857063"));
            g.Fill("M -183 21 L -81 49 L 100 8 L 192 -30 L 175 6 L 115 34 L -60 80 L -161 55 Z",Hex("3E4D57"));
            g.Fill("M -81 49 L 100 8 L 192 -30 L 175 6 L 115 34 L -60 80 Z",Hex("575450"));
            g.Fill("M -66 66 L -43 73 L -39 89 L -53 98 L -73 89 Z",Hex("30414A"));
            g.Fill("M 103 29 L 121 32 L 124 48 L 110 56 L 99 48 Z",Hex("30414A"));
            g.Stroke("M -179 22 L -81 49 L 99 8 L 188 -29",Alpha(Pale,.64f),1.2f);
            g.Stroke("M -151 46 L -65 70 L 114 28 L 170 6",Alpha(sunlight,.44f),1.1f);
            g.Stroke("M -126 38 L -19 2 L 53 -11 L 121 -30",Alpha(Pale,.46f),1.18f);
            g.Push(134,-38,1.62f,1.62f);
            Post(g,Hex("8A6059"),Hex("C0A395"),true,0);
            g.Pop();
            g.Push(-133,15,.74f,.74f);
            WallPlant(g,false);
            g.Pop();
            g.Push(28,-2,2.4f,2.4f);
            DrawKeeper(g,default,true,time);
            g.Pop();
            g.Pop();
            for(int i=0;i<25;i++)
            {
                float x=705+Mathf.Repeat(i*.618f+time*.011f,1)*660;
                float y=242+Mathf.Repeat(i*.413f,1)*442;
                float opacity=.29f+Mathf.Sin(time*1.4f+i)*.15f;
                g.Ellipse(x,y,i%4==0?1.8f:1,1,Alpha(Pale,opacity),9);
            }
            g.Pop();
        }
    }
}
