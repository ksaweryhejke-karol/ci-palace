using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const float FirstRepeat=.183f,Repeat=.105f;
        enum HandAction { None, PickUp, Place, Return, Use }
        readonly Vector2Int[] walkMoves={
            new(0,-1),new(1,0),new(0,1),new(-1,0),
            new(-1,-1),new(1,-1),new(1,1),new(-1,1)
        };
        readonly Queue<int> walk=new();
        readonly Queue<(Vector2Int intent,bool slide)> queuedSteps=new(2);
        Vector2Int heldIntent,blockedIntent,lastDirection;
        Vector2Int? jumpIntent;
        int suppressedDirections,handTarget,placeAfterPickup=-1;
        bool heldSlide,blockedSlide;
        HandAction handAction;
        float repeatAt;
        CanvasGroup notice;
        Text noticeText;
        float noticeUntil;

        static (KeyControl arrow,KeyControl letter) DirectionKeys(Keyboard keyboard,int direction)
            =>direction switch {
                0=>(keyboard.upArrowKey,keyboard.wKey),1=>(keyboard.rightArrowKey,keyboard.dKey),
                2=>(keyboard.downArrowKey,keyboard.sKey),_=>(keyboard.leftArrowKey,keyboard.aKey)};

        static int HeldDirections(Keyboard keyboard)
        {
            if(keyboard==null)return 0;
            int held=0;
            for(int i=0;i<4;i++)
            {
                var (arrow,letter)=DirectionKeys(keyboard,i);
                if(arrow.isPressed || letter.isPressed)held|=1<<i;
            }
            return held;
        }

        void OnApplicationFocus(bool focused)=>ResetInput();

        void ResetInput()
        {
            CancelWalk();
            queuedSteps.Clear();
            jumpIntent=null;
            ResetFollowGesture();
            heldIntent=blockedIntent=Vector2Int.zero;
            suppressedDirections=HeldDirections(Keyboard.current);
        }

        void CancelWalk()
        {
            handAction=HandAction.None;
            trailChoice=-1;
            trailDropAfterPickup=false;
            placeAfterPickup=-1;
            if(walk.Count==0)return;
            walk.Clear();
            if(actors)actors.RefreshWalkTrail();
        }

        void UpdateControls()
        {
            float now=Time.unscaledTime;
            if(notice)notice.alpha=Mathf.Clamp01((noticeUntil-now)*3.2f);
            var keyboard=Keyboard.current;
            if(keyboard!=null)
            {
                if(keyboard.f11Key.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame)
                {
                    ResetInput();
                    ToggleFullScreen();
                    return;
                }
                if(HandleAvatarChoiceKeys(keyboard))return;
                if(keyboard.tabKey.wasPressedThisFrame)Focus(WantsSlide(keyboard));
                if(keyboard.escapeKey.wasPressedThisFrame)
                {
                    if(dialog)CloseDialog();
                    else if(playing && !finished)Settings();
                    return;
                }
                if(playing && (!dialog || finished) && keyboard.zKey.wasPressedThisFrame){Undo();return;}
                if(!playing || dialog || finished)
                {
                    if(keyboard.upArrowKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)Focus(true);
                    if(keyboard.downArrowKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)Focus(false);
                    return;
                }
                if(keyboard.rKey.wasPressedThisFrame){RestartGarden();return;}
                if(keyboard.hKey.wasPressedThisFrame){ResetInput();ToggleHint();return;}
                if(keyboard.vKey.wasPressedThisFrame){ToggleView();return;}
                if(following)
                {
                    int orbit=(keyboard.eKey.wasPressedThisFrame?1:0)-(keyboard.qKey.wasPressedThisFrame?1:0);
                    if(orbit!=0)RotateFollowCamera(orbit);
                }
                if(keyboard.spaceKey.wasPressedThisFrame)QueueHand(HandAction.Use);
                else if(keyboard.backspaceKey.wasPressedThisFrame)QueueHand(HandAction.Return);
                else
                {
                    ReadDirectionKeys(keyboard,now);
                    if(keyboard.jKey.wasPressedThisFrame)
                    {
                        CancelWalk();
                        queuedSteps.Clear();
                        jumpIntent=heldIntent;
                    }
                }
            }
            if(!playing || dialog || finished || state.Solved || now<nextMove)return;
            if(jumpIntent.HasValue)
            {
                var direction=state.ResolveWalk(jumpIntent.Value,lastDirection);
                jumpIntent=null;
                Move(direction,false,true);
                return;
            }
            if(queuedSteps.TryDequeue(out var explicitStep))
            {
                StepIntent(explicitStep.intent,explicitStep.slide);
                return;
            }
            if(walk.TryDequeue(out int target))
            {
                if(!TryDirection(target,out var direction) || !Move(direction,stream:walk.Count>0,route:true))CancelWalk();
                actors.RefreshWalkTrail();
                return;
            }
            if(CompleteQueuedTrailAction())return;
            if(handAction!=HandAction.None)
            {
                RunHandAction();
                return;
            }
            if(heldIntent!=Vector2Int.zero && (heldIntent!=blockedIntent || heldSlide!=blockedSlide) && now>=repeatAt)
            {
                repeatAt=now+Repeat;
                StepIntent(heldIntent,heldSlide);
            }
        }

        void ReadDirectionKeys(Keyboard keyboard,float now)
        {
            int held=HeldDirections(keyboard);
            suppressedDirections&=held;
            int pressed=0;
            for(int i=0;i<4;i++)
            {
                var (arrow,letter)=DirectionKeys(keyboard,i);
                if(arrow.wasPressedThisFrame || letter.wasPressedThisFrame)pressed|=1<<i;
            }
            pressed&=~suppressedDirections;
            held&=~suppressedDirections;
            if(following)ReadFollowGesture(held,pressed,now);
            bool slide=WantsSlide(keyboard);
            var intent=DirectionIntent(held,slide);
            var tapped=DirectionIntent(held|pressed,slide);
            if(pressed!=0 && tapped!=Vector2Int.zero && (tapped!=heldIntent || slide!=heldSlide))
            {
                CancelWalk();
                if(queuedSteps.Count==2)queuedSteps.Dequeue();
                queuedSteps.Enqueue((tapped,slide));
                blockedIntent=Vector2Int.zero;
                repeatAt=now+FirstRepeat;
            }
            else if(intent!=heldIntent || slide!=heldSlide)
            {
                blockedIntent=Vector2Int.zero;
                repeatAt=now+Repeat;
            }
            heldIntent=intent;
            heldSlide=slide;
        }

        Vector2Int DirectionIntent(int keys,bool slide)
        {
            int x=((keys>>1)&1)-((keys>>3)&1),y=((keys>>2)&1)-(keys&1);
            if(following)return FollowIntent(x,y);
            // Equal x and y contributions follow the vertical axis of the isometric projection.
            return angled && !slide?new Vector2Int(Math.Sign(x+y),Math.Sign(y-x)):new Vector2Int(x,y);
        }

        void StepIntent(Vector2Int intent,bool slide)
        {
            var direction=state.ResolveWalk(intent,lastDirection);
            bool stream=heldIntent==intent || queuedSteps.Count>0;
            blockedIntent=Move(direction,slide,stream:stream)?Vector2Int.zero:intent;
            blockedSlide=slide;
        }

        static bool WantsSlide(Keyboard keyboard) =>
            keyboard!=null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);

        static void WalkButton(RectTransform area,System.Action step)
        {
            var button=Click(area,step);
            var navigation=button.navigation;
            navigation.mode=Navigation.Mode.None;
            button.navigation=navigation;
        }

        bool TryDirection(int tile,out Vector2Int direction)
        {
            int position=state.Player,width=state.Level.Width;
            direction=new Vector2Int(tile%width-position%width,tile/width-position/width);
            return direction!=Vector2Int.zero && Mathf.Abs(direction.x)<=1 && Mathf.Abs(direction.y)<=1;
        }

        bool CanAct()=>playing && !finished && !dialog && !state.Solved;

        void ChooseTile(int tile)
        {
            if(!CanAct())return;
            if(trail!=null)
            {
                if(tile==trail.Slot && trail.Held!=null)
                {
                    TrailPlace();
                    return;
                }
                int resting=trail.RestingChoiceAt(tile);
                if(resting>=0)
                {
                    TrailPick(resting);
                    return;
                }
            }
            bool pickingUp=handAction==HandAction.PickUp;
            // The structure and the plaque both lead to the same marker.
            if(state.HeldStone>=0 || pickingUp)
            {
                char target=state.Level.Floor[tile] switch {'+'=>'D',':'=>'E','='=>'B','!'=>'W',_=>' '};
                if(target!=' ' && !state.Active(target))
                    foreach(var (plate,pos) in state.Level.Plates)
                        if(plate==target){tile=pos;break;}
            }
            char marker=state.Level.Floor[tile];
            if(pickingUp && InkLevel.IsPlate(marker))
            {
                if(InkLevel.Expected(marker)==state.Level.Initial[handTarget].verb && !state.Active(marker))
                    placeAfterPickup=tile;
                else ShowControlNotice("Choose the matching marker for this word.");
                return;
            }
            ResetInput();
            if(state.HeldStone>=0 && InkLevel.IsPlate(marker))
            {
                string reason=state.PlacementObstacle(tile);
                if(reason!=null){ShowControlNotice(reason);return;}
                if(!state.WithinReach(tile) && !state.FindWalk(tile,walkMoves,walk))
                {
                    ShowControlNotice("There’s no clear path to this marker.");
                    return;
                }
                handAction=HandAction.Place;
                handTarget=tile;
            }
            else if(WantsSlide(Keyboard.current) && TryDirection(tile,out var direction))
            {
                queuedSteps.Enqueue((direction,true));
            }
            else if(!state.FindWalk(tile,walkMoves,walk))
            {
                ShowControlNotice(state.Obstacle(tile)??"There’s no clear path to that tile.");
                return;
            }
            ClearControlNotice();
            actors.RefreshWalkTrail();
        }

        void ChooseStone(int stone)
        {
            if(!CanAct())return;
            ResetInput();
            if(state.HeldStone>=0)
            {
                int tile=state.Blocks[stone];
                if(tile>=0 && InkLevel.IsPlate(state.Level.Floor[tile]) && state.PlacementObstacle(tile)==null)
                    ChooseTile(tile);
                else ShowControlNotice("Click the matching marker to place this word. Backspace returns it.");
                return;
            }
            if(!state.FindStoneApproach(state.Blocks[stone],walkMoves,walk))
            {
                ShowControlNotice("There’s no clear path to this word stone.");
                return;
            }
            handAction=HandAction.PickUp;
            handTarget=stone;
            ClearControlNotice();
            actors.RefreshWalkTrail();
        }

        void QueueHand(HandAction action)
        {
            CancelWalk();
            jumpIntent=null;
            queuedSteps.Clear();
            handAction=action;
        }

        void RunHandAction()
        {
            HandAction action=handAction;
            handAction=HandAction.None;
            if(trail!=null)
            {
                if(action==HandAction.Use)UseTrailHands();
                else if(action==HandAction.Return)ReturnTrailStone();
                return;
            }
            int target=handTarget,placement=placeAfterPickup;
            placeAfterPickup=-1;
            string reason=null;
            if(action==HandAction.Use)
            {
                if(state.HeldStone<0)
                {
                    target=NearbyStone();
                    if(target<0)reason="Walk up to a word stone and press Space.";
                    action=HandAction.PickUp;
                }
                else
                {
                    target=NearbyMarker();
                    if(target<0)reason="Walk up to the matching marker and press Space.";
                    action=HandAction.Place;
                }
            }

            actors.CaptureStep();
            bool changed=reason==null && (action switch
            {
                HandAction.PickUp=>state.PickUp(target,out reason),
                HandAction.Place=>state.Place(target,out reason),
                HandAction.Return=>state.ReturnStone(),
                _=>false
            });
            if(!changed)
            {
                ShowControlNotice(reason);
                return;
            }
            nextMove=Time.unscaledTime+actors.Step(Vector2Int.zero,true,-1);
            blockedIntent=Vector2Int.zero;
            ClearControlNotice();
            DrawWorldFeedback();
            if(action==HandAction.PickUp && placement>=0)ChooseTile(placement);
        }

        int NearbyStone()
        {
            int stone=state.AtStone(state.Player);
            if(stone>=0)return stone;
            stone=state.AtStone(state.Level.Next(state.Player,lastDirection));
            if(stone>=0 && state.WithinReach(state.Blocks[stone]))return stone;
            foreach(var direction in moves)
            {
                stone=state.AtStone(state.Level.Next(state.Player,direction));
                if(stone>=0)return stone;
            }
            return -1;
        }

        int NearbyMarker()
        {
            if(state.PlacementObstacle(state.Player)==null)return state.Player;
            foreach(var (plate,pos) in state.Level.Plates)
                if(state.WithinReach(pos) && state.PlacementObstacle(pos)==null)return pos;
            return -1;
        }

        void ShowControlNotice(string message)
        {
            if(string.IsNullOrEmpty(message))return;
            if(trail!=null)
            {
                SetTrailMessage(message);
                return;
            }
            if(!notice)
            {
                var slip=Panel(page,"Movement guidance",50,738,786,52,Alpha(Night,.92f));
                Panel(slip,"Ink edge",0,0,2,49,Gold);
                notice=slip.gameObject.AddComponent<CanvasGroup>();
                notice.blocksRaycasts=false;
                noticeText=Type(slip,"",15,0,757,52,21,Pale);
            }
            noticeText.text=message;
            notice.alpha=1;
            noticeUntil=Time.unscaledTime+2.35f;
        }

        void ClearControlNotice()
        {
            if(!notice)return;
            noticeUntil=0;
            notice.alpha=0;
        }
    }
}
