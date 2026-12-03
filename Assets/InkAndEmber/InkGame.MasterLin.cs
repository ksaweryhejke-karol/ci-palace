using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        sealed class MasterLinGuide
        {
            internal int Court,Tile,Wall;
            internal RectTransform Root;
            internal InkMasterLinArt Art;
            internal CanvasGroup Fade;
        }

        const float MasterLinArtSize=112,MasterLinFoot=105,MasterLinPromptWidth=171,MasterLinHintLength=7;
        MasterLinGuide[] masterLinGuides=Array.Empty<MasterLinGuide>();
        InkCourtyardPlan masterLinPlan;
        RectTransform masterLinPrompt;
        readonly Queue<int> masterLinRoute=new();
        int masterLinLitCourt=-1,masterLinHintStep=-1;
        float masterLinHintTime=-10;
        bool MasterLinHintActive=>masterLinLitCourt>=0 && masterLinHintStep==trail.Count &&
            Time.unscaledTime-masterLinHintTime<MasterLinHintLength &&
            masterLinPlan.At(state.Player)==masterLinLitCourt;

        void MountMasterLin()
        {
            if(trail==null)return;
            masterLinPlan=courtyardPlan??new InkCourtyardPlan(state.Level,moves);
            masterLinGuides=new MasterLinGuide[masterLinPlan.Count];
            ClearMasterLinHint();
            var landmarks=new HashSet<int>(trail.Chapter.Choices);
            landmarks.UnionWith(trail.Chapter.Slots);
            landmarks.Remove(-1);
            landmarks.Add(state.Level.Start);
            for(int tile=0;tile<state.Level.Floor.Length;tile++)
                if(state.Level.Floor[tile] is '*' or 'X' or 'O' ||
                    InkCourtyardPlan.Threshold(state.Level.Floor[tile]))
                    landmarks.Add(tile);

            for(int court=0;court<masterLinGuides.Length;court++)
            {
                var (tile,wall)=FindMasterLinSeat(court,landmarks);
                if(tile<0)continue;
                var host=Box(work,"Master Lin "+court,0,0,MasterLinArtSize,MasterLinArtSize);
                host.pivot=new Vector2(.5f,1-MasterLinFoot/MasterLinArtSize);
                var artHost=Box(host,"Keeper and lantern",0,0,MasterLinArtSize,MasterLinArtSize);
                masterLinGuides[court]=new MasterLinGuide {
                    Court=court,Tile=tile,Wall=wall,Root=host,Art=InkMasterLinArt.Mount(artHost),
                    Fade=host.gameObject.AddComponent<CanvasGroup>()
                };
            }

            masterLinPrompt=Panel(page,"Master Lin hint prompt",0,0,MasterLinPromptWidth,35,
                Alpha(Hex("292B28"),.96f),true);
            masterLinPrompt.pivot=new Vector2(.5f,1);
            Panel(masterLinPrompt,"Copper rim",8,1,MasterLinPromptWidth-16,1,Hex("BC985F"));
            Type(masterLinPrompt,"Master Lin",11,1,94,32,18,Hex("FFE9BF"),TextAnchor.MiddleLeft,true);
            var key=Panel(masterLinPrompt,"Space key",102,7,60,21,Hex("5F5040"),true);
            Type(key,"Space",0,0,60,20,13,Hex("F8E7C3"),TextAnchor.MiddleCenter);
            WalkButton(masterLinPrompt,()=>TryMasterLinHint());
            PositionMasterLin();
        }

        (int tile,int wall) FindMasterLinSeat(int court,HashSet<int> landmarks)
        {
            int bestTile=-1,bestWall=-1,bestScore=int.MinValue;
            var levelMap=state.Level;
            for(int tile=0;tile<levelMap.Floor.Length;tile++)
            {
                if(masterLinPlan.At(tile)!=court || levelMap.Floor[tile]!='.' || landmarks.Contains(tile))continue;
                int wall=-1,neighbors=0;
                foreach(var move in moves)
                {
                    int adjacent=levelMap.Next(tile,move);
                    if(adjacent<0)continue;
                    if(masterLinPlan.At(adjacent)==court)neighbors++;
                    if(levelMap.Floor[adjacent]=='#' && (wall<0 || adjacent<wall))wall=adjacent;
                }
                if(wall<0 || neighbors==0)continue;
                int clearance=4,activity=int.MaxValue;
                foreach(int feature in landmarks)
                {
                    int distance=GridDistance(tile,feature);
                    clearance=Mathf.Min(clearance,distance);
                    if(masterLinPlan.At(feature)==court)activity=Mathf.Min(activity,distance);
                }
                int score=clearance*10+neighbors*2+(wall<tile?1:0);
                if(activity!=int.MaxValue)score-=Mathf.Max(0,activity-5)*4;
                if(score<=bestScore)continue;
                bestTile=tile;bestWall=wall;bestScore=score;
            }
            return(bestTile,bestWall);
        }

        bool MasterLinUsesTile(int tile)
        {
            if(trail==null || masterLinPlan==null)return false;
            int court=masterLinPlan.At(tile);
            return court>=0 && masterLinGuides[court]?.Tile==tile;
        }

        MasterLinGuide NearbyMasterLin()
        {
            if(trail==null || masterLinPlan==null || !CanAct())return null;
            int court=masterLinPlan.At(state.Player);
            if(court<0)return null;
            var guide=masterLinGuides[court];
            if(guide==null || GridDistance(state.Player,guide.Tile)>1)return null;

            // Word actions keep Space when both interactions are in reach.
            if(trail.Held!=null && state.WithinReach(trail.Slot))return null;
            if(trail.Held==null)
                for(int choice=0;choice<trail.Options.Length;choice++)
                    if(state.WithinReach(trail.Tile(choice)))return null;
            return guide;
        }

        void PositionMasterLin()
        {
            if(trail==null || !masterLinPrompt || masterLinPrompt.parent!=page)return;
            if(masterLinLitCourt>=0 && !MasterLinHintActive)
            {
                ClearMasterLinHint();
                RefreshTrailLessonGuide();
            }
            var nearby=NearbyMasterLin();
            Vector2 promptPoint=BoardToPage(actors.TrailKeeperPoint)-new Vector2(0,78);
            float now=Time.unscaledTime;
            foreach(var guide in masterLinGuides)
            {
                if(guide==null)continue;
                int tile=guide.Tile;
                float alpha=CourtyardPropLight(tile);
                bool visible=alpha>.015f && (followCamera==null || followCamera.PropVisible(tile));
                if(guide.Root.gameObject.activeSelf!=visible)guide.Root.gameObject.SetActive(visible);
                if(!visible)continue;
                guide.Fade.alpha=alpha;
                var point=MasterLinGround(guide);
                float drawScale=followCamera==null?Mathf.Clamp(unit/(view.Angled?73:102),.38f,.76f):
                    Mathf.Clamp(followCamera.UnitAt(tile)/151,.13f,1.04f);
                if(DioramaTrailView)drawScale*=.87f;
                guide.Root.anchoredPosition=new Vector2(point.x,-point.y);
                guide.Root.localScale=Vector3.one*drawScale;
                OrderMasterLin(guide,point);
                float light=guide.Court==masterLinLitCourt?
                    Mathf.Clamp01((MasterLinHintLength-(now-masterLinHintTime))*1.6f):0;
                guide.Art.Set(still && light>0?1:light,still);
                if(guide==nearby)
                    promptPoint=BoardToPage(point-new Vector2(0,MasterLinFoot*drawScale*.92f+5));
            }

            masterLinPrompt.gameObject.SetActive(nearby!=null);
            if(nearby!=null)
                masterLinPrompt.anchoredPosition=new Vector2(
                    Mathf.Clamp(promptPoint.x,MasterLinPromptWidth*.5f+14,W-MasterLinPromptWidth*.5f-14),
                    -Mathf.Clamp(promptPoint.y-30,CourtyardTop+4,H-45));
        }

        Vector2 MasterLinGround(MasterLinGuide guide)
        {
            const float edge=.26f;
            if(followCamera==null)return Vector2.Lerp(Center(guide.Tile),Center(guide.Wall),edge);
            var spot=Vector2.Lerp(followCamera.Grid(guide.Tile),followCamera.Grid(guide.Wall),edge);
            return followCamera.Point(spot,guide.Tile);
        }

        void OrderMasterLin(MasterLinGuide guide,Vector2 point)
        {
            Transform traveler=following?followTraveler.transform:actors.transform;
            bool behind=following?followCamera.Depth(guide.Tile)>followCamera.Depth(state.Player):
                point.y<actors.TrailKeeperPoint.y;
            int current=guide.Root.GetSiblingIndex(),target=traveler.GetSiblingIndex();
            if(behind && current>target)guide.Root.SetSiblingIndex(target);
            else if(!behind && current<target)guide.Root.SetSiblingIndex(target);
        }

        bool TryMasterLinHint()
        {
            var guide=NearbyMasterLin();
            if(guide==null)return false;
            ResetInput();
            masterLinLitCourt=guide.Court;
            masterLinHintStep=trail.Count;
            masterLinHintTime=Time.unscaledTime;
            RefreshTrailLessonGuide();
            PositionMasterLin();
            return true;
        }

        void ClearMasterLinHint()
        {
            masterLinLitCourt=-1;
            masterLinHintStep=-1;
        }

        string TrailMentorHint()
        {
            if(state.Solved)return "You’ve carried this sentence all the way to the lantern stand.";
            bool choosing=!trail.Finished && trail.Held==null;
            int target=state.HasEmber?state.Level.Exit:trail.Finished?state.Level.Ember:
                choosing?trail.Tile(0):trail.Slot;
            int here=masterLinPlan?.At(state.Player)??-1;
            if(masterLinPlan!=null && here!=masterLinPlan.At(target))
            {
                bool reachable=choosing?state.FindApproach(target,walkMoves,masterLinRoute):
                    state.FindWalk(target,walkMoves,masterLinRoute);
                if(reachable)
                {
                    foreach(int step in masterLinRoute)
                    {
                        string passage=state.Level.Floor[step] switch {
                            '^'=> "Climb the stairs to the lantern court above.",
                            'O'=> "Step into the moon mirror to reach the upper garden.",
                            '='=> "Cross the lowered bridge to the next courtyard.",
                            '+'=> "Walk through the open round gate to the next courtyard.",
                            ':'=> "Walk through the open square gate to the next courtyard.",
                            _=>null
                        };
                        if(passage!=null)return passage;
                    }
                }
            }

            if(state.HasEmber)return "Bring the ember you’re carrying to the lantern stand.";
            if(trail.Finished)return "Follow the open passage and collect the ember where it glows.";
            return string.IsNullOrEmpty(trail.StoryNudge)?TrailRoleHint(trail.Role):trail.StoryNudge;
        }
    }
}
