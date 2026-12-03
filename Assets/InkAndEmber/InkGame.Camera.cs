using Jingyu;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        enum GardenView { Diorama, Overhead, Follow }

        static readonly Vector2Int[] Compass={
            new(0,-1),new(1,-1),new(1,0),new(1,1),
            new(0,1),new(-1,1),new(-1,0),new(-1,-1)
        };
        bool following,autoFollow=true;
        int followBearing=-1,followGestureBearing=-1,followHeldKeys;
        int lateralBearing=-1,lateralSteps,routeBearing=-1,routeHeadingSteps;
        float followFrame,followReleasedAt=-10,manualFollowUntil=-10;
        float manualFollowHeading=-1;
        bool manualFollowGesture;
        InkArt groundArt;
        InkFollowCamera followCamera;
        InkFollowTraveler followTraveler;
        Text followGuide;
        Vector2 lastCameraGrid;

        GardenView CurrentView=>following?GardenView.Follow:angled?GardenView.Diorama:GardenView.Overhead;

        static string CameraName(GardenView mode)=>mode switch
        {
            GardenView.Overhead=>"Overhead",
            GardenView.Follow=>"Follow",
            _=>"Diorama"
        };

        void CameraSettings()
        {
            var card=Modal("Camera",522,Settings);
            CameraChoice(card,GardenView.Diorama,109,"An angled view of the whole garden.");
            CameraChoice(card,GardenView.Overhead,209,"Look straight down to plan your path.");
            CameraChoice(card,GardenView.Follow,309,"Stay behind the traveler as you explore. Q and E turn the view.");
            Action(card,"back","Back to pause",39,439,230,48,Settings,false,true);
            Action(card,"auto_follow",autoFollow?"Turn with traveler  ·  On":"Turn with traveler  ·  Off",285,439,322,48,()=>{
                autoFollow=!autoFollow;
                Store("auto_follow",autoFollow?1:0);
                CameraSettings();
                dialog.Find("Paper/auto_follow")?.GetComponent<Button>().Select();
            },false,true);
        }

        void CameraChoice(RectTransform card,GardenView mode,int y,string summary)
        {
            bool active=mode==CurrentView;
            Color face=active?Hex("D7DBBE"):Hex("E6D7BC");
            var row=Panel(card,"camera_"+(int)mode,39,y,568,81,face,true);
            Panel(row,"Edge",1,14,2,53,active?Hex("56736A"):Hex("AC9475"));
            Type(row,CameraName(mode),19,8,400,38,28,Ink,TextAnchor.MiddleLeft,true);
            Type(row,summary,20,46,523,26,18,Hex("435955"));
            if(active)Type(row,"Current view",407,11,137,33,17,Hex("365950"),TextAnchor.MiddleRight);
            var choice=Click(row,()=>ChangeView(mode));
            if(active)choice.Select();
        }

        void ToggleView()=>ChangeView((GardenView)(((int)CurrentView+1)%3));

        void ChangeView(GardenView mode)
        {
            if(mode==CurrentView)
            {
                DismissDialog();
                ResetInput();
                return;
            }
            following=mode==GardenView.Follow;
            angled=mode!=GardenView.Overhead;
            PlayerPrefs.SetInt(Pref+"overhead",angled?0:1);
            Store("camera",(int)mode);
            chapterSince=Time.unscaledTime;
            DrawLevel();
        }

        void MountFollowCamera()
        {
            followCamera=new InkFollowCamera(state.Level,view);
            groundArt.follow=actors.follow=followCamera;
            manualFollowHeading=-1;
            ResetFollowGesture();
            if(followBearing<0)
            {
                followBearing=lastDirection==Vector2Int.zero?GoalHeading(2):CompassBearing(lastDirection);
            }
            followCamera.UpdatePose(actors.TravelerGrid,actors.TravelerTile,followBearing*45f,true,0);
            var pointer=Box(work,"Follow path",0,0,W,H);
            Fill(pointer,Color.clear).raycastTarget=true;
            pointer.gameObject.AddComponent<InkFollowPointer>().OnClick=WalkInFollowView;
        }

        void MountFollowTraveler()
        {
            var layer=Box(work,"Traveler",0,0,W,H);
            followTraveler=layer.gameObject.AddComponent<InkFollowTraveler>();
            followTraveler.Art=actors;
            followTraveler.raycastTarget=false;
        }

        void WalkInFollowView(Vector2 point)
        {
            int tile=followCamera.Hit(point);
            if(tile>=0)ChooseTile(tile);
        }

        static int CompassBearing(Vector2 direction)
            =>Mathf.RoundToInt(Mathf.Atan2(direction.x,-direction.y)*Mathf.Rad2Deg/45f)&7;

        static int VisibleFollowBearing(float degrees)=>Mathf.RoundToInt(degrees/45f)&7;

        static int BearingDistance(int from,int to)
        {
            int clockwise=(to-from)&7;
            return Mathf.Min(clockwise,8-clockwise);
        }

        int GoalHeading(int fallback)
        {
            int target=GuidedTile(),width=state.Level.Width;
            if(target<0 || target==state.Player)return fallback;
            return CompassBearing(new Vector2(target%width-state.Player%width,target/width-state.Player/width));
        }

        void RotateFollowCamera(int turn)
        {
            float now=Time.unscaledTime;
            float origin=now<manualFollowUntil && manualFollowHeading>=0?manualFollowHeading:followCamera.Yaw;
            manualFollowHeading=Mathf.Repeat(origin+turn*90,360);
            followBearing=VisibleFollowBearing(manualFollowHeading);
            manualFollowUntil=now+1.05f;
            manualFollowGesture=followHeldKeys!=0;
            lateralBearing=routeBearing=-1;
            lateralSteps=routeHeadingSteps=0;
            RefreshFollowCamera(still);
        }

        void ResetFollowGesture()
        {
            followGestureBearing=-1;
            followHeldKeys=0;
            followReleasedAt=-10;
            manualFollowGesture=false;
            lateralBearing=routeBearing=-1;
            lateralSteps=routeHeadingSteps=0;
        }

        void ReadFollowGesture(int held,int pressed,float now)
        {
            int keys=held|pressed;
            if(keys!=0 && followHeldKeys==0)
            {
                // Rapid corrections use the same camera-relative grid even while its image turns.
                bool continuation=followGestureBearing>=0 && now-followReleasedAt<.23f && now>=manualFollowUntil;
                if(!continuation)
                {
                    followGestureBearing=now<manualFollowUntil?followBearing:VisibleFollowBearing(followCamera.Yaw);
                    lateralBearing=-1;
                    lateralSteps=0;
                    manualFollowGesture=false;
                }
            }
            if(held==0 && (followHeldKeys!=0 || pressed!=0))followReleasedAt=now;
            followHeldKeys=held;
        }

        Vector2Int FollowIntent(int x,int y)
        {
            if(x==0 && y==0)return Vector2Int.zero;
            int reference=followGestureBearing<0?followBearing:followGestureBearing;
            return Compass[(reference+CompassBearing(new Vector2(x,y)))&7];
        }

        void TrackFollowStep(Vector2Int direction,int mirror,bool hop,bool route=false)
        {
            if(!following || !autoFollow || mirror>=0 || hop || Time.unscaledTime<manualFollowUntil)return;
            if(route)
            {
                TrackFollowRoute(direction);
                return;
            }
            routeBearing=-1;
            routeHeadingSteps=0;
            if(manualFollowGesture && followHeldKeys!=0)return;

            int target=CompassBearing(direction);
            int reference=followGestureBearing<0?followBearing:followGestureBearing;
            int change=BearingDistance(reference,target);
            if(change>=3)
            {
                lateralBearing=-1;
                lateralSteps=0;
                return;
            }
            if(change==2)
            {
                // One sidestep leaves the view in place. Continuing in that direction is a turn.
                lateralSteps=lateralBearing==target?lateralSteps+1:1;
                lateralBearing=target;
                if(lateralSteps<2)return;
            }
            else
            {
                lateralBearing=-1;
                lateralSteps=0;
            }
            AimFollowAt(target);
        }

        void TrackFollowRoute(Vector2Int step)
        {
            int width=state.Level.Width,previous=state.Player,count=0;
            Vector2 direction=((Vector2)step).normalized;
            Vector2 lookahead=direction;
            foreach(int tile in walk)
            {
                var ahead=new Vector2(tile%width-previous%width,tile/width-previous/width).normalized;
                if(Vector2.Dot(direction,ahead)<-.1f)break;
                lookahead+=ahead*(count==0?.62f:.36f);
                previous=tile;
                if(++count==2)break;
            }
            int target=CompassBearing(lookahead);
            routeHeadingSteps=routeBearing==target?routeHeadingSteps+1:1;
            routeBearing=target;
            int turn=BearingDistance(followBearing,target);
            // A one-tile detour should not turn the view through a right angle or more.
            if(turn<=1 || routeHeadingSteps>=2)AimFollowAt(target);
        }

        void AimFollowAt(int bearing)
        {
            followBearing=bearing;
            manualFollowHeading=-1;
        }

        void RefreshFollowCamera(bool snap=false)
        {
            float now=Time.unscaledTime;
            if(!snap && now-followFrame<.016f)return;
            Vector2 grid=actors.TravelerGrid;
            bool warp=(grid-lastCameraGrid).sqrMagnitude>4;
            if(warp && !snap && autoFollow && now>=manualFollowUntil)AimFollowAt(GoalHeading(followBearing));
            float heading=manualFollowHeading>=0?manualFollowHeading:followBearing*45f;
            followCamera.UpdatePose(grid,actors.TravelerTile,heading,snap || warp || still,
                Mathf.Min(.06f,now-followFrame));
            lastCameraGrid=grid;
            followFrame=now;
            groundArt.SetVerticesDirty();
            actors.SetVerticesDirty();
            followTraveler.SetVerticesDirty();
            for(int i=0;i<tags.Length;i++)
            {
                PositionWord(i);
                bool after=tags[i].GetSiblingIndex()>followTraveler.transform.GetSiblingIndex();
                if(actors.FollowWordInFront(i))
                {
                    if(!after)tags[i].SetAsLastSibling();
                }
                else if(after)tags[i].SetSiblingIndex(followTraveler.transform.GetSiblingIndex());
            }
            foreach(var (tile,face,glyph) in markers)
            {
                var rect=face.rectTransform;
                rect.gameObject.SetActive(followCamera.PropVisible(tile));
                if(!rect.gameObject.activeSelf)continue;
                Vector2 point=Center(tile);
                float size=followCamera.UnitAt(tile);
                rect.localScale=Vector3.one*Mathf.Max(.72f,size/unit);
                rect.anchoredPosition=new Vector2(point.x+size*.51f,-point.y+size*.61f);
            }
            RefreshFollowGuide();
        }

        void DrawFollowGuide()
        {
            const float width=353,height=42;
            var slip=Panel(page,"Follow shortcuts",1033,744,width,height,Alpha(Night,.72f),true);
            followGuide=Type(slip,"",8,0,width-16,height,17,Pale,TextAnchor.MiddleCenter);
        }

        void RefreshFollowGuide()
        {
            if(!followGuide)return;
            int target=actors.CueTile;
            bool offscreen=target>=0 && !followCamera.Visible(target);
            followGuide.text=offscreen?"Q / E  Turn toward the goal":"Q / E  Turn camera       J  Jump";
            followGuide.transform.parent.gameObject.SetActive(!state.Solved);
        }
    }

    internal sealed class InkFollowTraveler : MaskableGraphic
    {
        internal InkArt Art;

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(!Art)return;
            var bounds=rectTransform.rect;
            var drawing=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(bounds.xMin,bounds.yMax,0),
                Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            Art.PaintFollowTraveler(drawing);
        }
    }

    internal sealed class InkFollowHeader : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var bounds=rectTransform.rect;
            // Blend into the distant sky above the playing field.
            for(int i=0;i<5;i++)
            {
                float phase=i*.25f;
                float y=Mathf.Lerp(bounds.yMax,bounds.yMin,phase);
                float opacity=.64f*(1-Mathf.SmoothStep(0,1,phase));
                mesh.AddVert(new Vector3(bounds.xMin,y),Alpha(InkArt.Night,opacity),Vector2.zero);
                mesh.AddVert(new Vector3(bounds.xMax,y),Alpha(InkArt.Night,opacity*.24f),Vector2.zero);
                if(i==0)continue;
                int a=(i-1)*2;
                mesh.AddTriangle(a,a+2,a+1);
                mesh.AddTriangle(a+1,a+2,a+3);
            }
        }
    }

    internal sealed class InkFollowPointer : MonoBehaviour,IPointerClickHandler
    {
        internal System.Action<Vector2> OnClick;

        public void OnPointerClick(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left)return;
            var area=(RectTransform)transform;
            if(RectTransformUtility.ScreenPointToLocalPointInRectangle(area,data.position,data.pressEventCamera,out Vector2 p))
                OnClick?.Invoke(new Vector2(p.x-area.rect.xMin,area.rect.yMax-p.y));
        }
    }
}
