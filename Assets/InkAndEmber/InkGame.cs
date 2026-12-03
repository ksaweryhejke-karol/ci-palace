using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame : MonoBehaviour
    {
        const float W=1440,H=810;
        const string Pref="InkAndEmber.";
        const string PalaceTitle="Ci Palace 词宫";
        readonly Vector2Int[] moves={new(0,-1),new(1,0),new(0,1),new(-1,0)};
        static readonly Color Ink=InkArt.Ink,Night=InkArt.Night,Pale=InkArt.Pale,Gold=InkArt.Gold;
        static readonly Color Muted=Hex("B7C7B8"),Cream=Hex("EFE1C5"),Vermilion=Hex("A54840");
        RectTransform root,page,work,feedback,dialog;
        CanvasGroup results;
        Text objective,moveGuide;
        Button menu;
        float chapterSince;
        InkArt actors;
        InkState state;
        RectTransform[] tags;
        (int tile,Image face,Text glyph)[] markers;
        float unit,scale,nextMove,solvedAt,mirrorUntil;
        int level,progress;
        bool playing,still,gloss,showHint,finished,angled;
        InkProjection view;
        const float StageTop=106,StageHeight=624;

        void Awake()
        {
            Load();
            var arguments=System.Environment.GetCommandLineArgs();
            if(!Application.isEditor && !arguments.Contains("-screen-fullscreen") && PlayerPrefs.GetInt(Pref+"windowed")==0)
                Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
            var cameraMode=(GardenView)Mathf.Clamp(PlayerPrefs.GetInt(Pref+"camera",PlayerPrefs.GetInt(Pref+"overhead")),0,2);
            following=cameraMode==GardenView.Follow;
            autoFollow=PlayerPrefs.GetInt(Pref+"auto_follow",1)!=0;
            angled=cameraMode!=GardenView.Overhead;
            progress=Mathf.Clamp(PlayerPrefs.GetInt(Pref+"unlocked"),0,InkBook.All.Length-1);
            trailProgress=Mathf.Clamp(PlayerPrefs.GetInt(Pref+"trailUnlocked"),0,InkTrailMaps.All.Length-1);
            trailVoice=PlayerPrefs.GetInt(Pref+"trailVoice",1)!=0;
            // The new room opens for anyone who already restored the final ember in 1.1.
            if((PlayerPrefs.GetInt(Pref+"solved")&(1<<6))!=0)progress=Mathf.Max(progress,7);
            still=PlayerPrefs.GetInt(Pref+"motion")==1;
            gloss=PlayerPrefs.GetInt(Pref+"gloss",1)!=0;
            LoadAvatarSelection();
            var canvas=new GameObject(PalaceTitle,typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform,false);
            canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var backing=Box(canvas.transform,"Paper surround",0,0,1,1);
            Stretch(backing);Fill(backing,Night);
            root=Box(canvas.transform,"Print",0,0,W,H);
            root.anchorMin=root.anchorMax=root.pivot=new Vector2(.5f,.5f);
            root.anchoredPosition=Vector2.zero;
            if(!FindAnyObjectByType<EventSystem>())
            {
                var events=new GameObject("Garden input",typeof(EventSystem),typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform,false);
                var input=events.GetComponent<InputSystemUIInputModule>();
                input.AssignDefaultActions();
                input.move=null;
            }
            Fit();
            Cover();
        }

        void Fit()
        {
            var next=Mathf.Min(Screen.width/W,Screen.height/H);
            if(Mathf.Approximately(scale,next))return;
            root.localScale=Vector3.one*next;
            scale=next;
        }

        void Update()
        {
            Fit();
            if(playing)
            {
                UpdateTrailSpeech();
                if(following)
                {
                    RefreshFollowCamera();
                    if(trail!=null)RememberTrailCourtyard(AnimatedCourtyardTile());
                }
                else
                {
                    RefreshCourtyardCamera();
                    for(int i=0;i<tags.Length;i++)PositionWord(i);
                }
                if(trail!=null)
                {
                    AnimateTrailVisuals();
                    PositionMasterLin();
                }
                if(!still && work && work.TryGetComponent<CanvasGroup>(out var reveal))
                    reveal.alpha=Mathf.Lerp(.48f,1,Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-chapterSince)/.43f)));
                if(mirrorUntil>0 && Time.unscaledTime>=mirrorUntil)
                {
                    mirrorUntil=0;
                    DrawWorldFeedback();
                }
                if(state.Solved && !finished && !dialog && Time.unscaledTime>=solvedAt)Complete();
                if(results)results.alpha=still?1:Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.unscaledTime-solvedAt)/.32f));
            }
            UpdateControls();
        }

        void Focus(bool backward)
        {
            var target=dialog?dialog:page;
            var options=target.GetComponentsInChildren<Button>()
                .Where(b=>b.IsInteractable() && b.navigation.mode!=Navigation.Mode.None).ToArray();
            if(options.Length==0)return;
            GameObject current=EventSystem.current?.currentSelectedGameObject;
            int index=System.Array.FindIndex(options,b=>b.gameObject==current);
            if(index<0)index=backward?0:-1;
            options[(index+(backward?options.Length-1:1))%options.Length].Select();
        }

        void SwapPage(string name)
        {
            ResetInput();
            dialog=null;
            dialogBack=null;
            results=null;
            objective=moveGuide=null;
            notice=null;
            Clear(root);
            page=Panel(root,name,0,0,W,H,Night);
        }

        void Cover()
        {
            StopTrailSpeech();
            trail=null;
            playing=false;
            SwapPage("Ci Palace cover");
            DrawPalaceCover();
            string start=trailProgress==0?"Start the sentence trail":"Continue the sentence trail";
            Action(page,"play",start,86,556,322,62,
                ()=>ChooseAvatar(()=>StartTrail(trailProgress),Cover),true).Select();
            Action(page,"trail_lessons","Lessons",428,556,140,62,TrailLessons);
            Action(page,"classic","Classic garden",86,657,183,43,()=>ChooseAvatar(()=>StartLevel(progress),Cover));
        }

        void StartLevel(int index)
        {
            StopTrailSpeech();
            trail=null;
            level=index;state=new InkState(InkBook.All[index]);finished=false;playing=true;showHint=false;
            lastDirection=Vector2Int.zero;
            followBearing=-1;
            manualFollowUntil=-10;
            LearningReset();
            chapterSince=Time.unscaledTime;
            DrawLevel();
        }

        void DrawLevel()
        {
            nextMove=mirrorUntil=0;
            SwapPage("The garden");
            var map=state.Level;
            int theme=trail?.Chapter.Theme??level;
            if(angled && !following)InkHorizon.Mount(Box(page,"Mountain light",-360,-360,W+720,H+720),theme,still);
            else if(!following)InkOverheadHorizon.Mount(Box(page,"Overhead garden light",0,0,W,H),theme,still);
            if(trail!=null && !angled && !following)MountCourtyardScenery(theme);
            view=new InkProjection(map,angled || following);
            unit=view.Unit;
            float width=following?W:view.Width,height=following?H:view.Height;
            MountCourtyardViewport(width,height);
            if(!still)work.gameObject.AddComponent<CanvasGroup>();
            groundArt=InkArt.Mount(Box(work,"Stone and water",0,0,width,height),state,unit,theme,false,false,still);
            groundArt.projection=view;
            actors=InkArt.Mount(Box(work,"Living garden",0,0,width,height),state,unit,theme,true,false,still);
            actors.projection=view;
            actors.Avatar=avatarIndex;
            actors.AvatarFacing=lastDirection;
            actors.AttachWalkTrail(walk);
            if(courtyardPlan!=null)
            {
                groundArt.CourtyardLight=courtyardLight;
                groundArt.CourtyardDusk=courtyardDusk;
                actors.CourtyardLight=courtyardLight;
                RefreshCourtyardCamera(true);
            }
            followCamera=null;
            followGuide=null;
            if(following)
            {
                work.gameObject.AddComponent<RectMask2D>();
                MountFollowCamera();
            }
            tags=new RectTransform[state.Blocks.Length];
            for(int i=0;i<tags.Length;i++)
            {
                char word=map.Initial[i].verb;
                var tag=Box(work,"Word "+word,0,0,unit,unit);
                tags[i]=tag;
                Label(tag,InkLevel.Han(word),2,unit*.05f,unit-4,unit*.64f,Mathf.Max(21,(int)(unit*.55f)),Night);
                if(gloss)Label(tag,InkLevel.Pin(word),2,unit*.665f,unit-4,unit*.23f,Mathf.Max(13,(int)(unit*.19f)),Night);
                PositionWord(i);
            }
            if(!following)foreach(int i in Enumerable.Range(0,map.Floor.Length)
                .Where(index=>map.Floor[index]!='_').OrderBy(index=>Center(index).y))
            {
                int spot=i;
                var p=view.PointerPoint(spot,map.Floor[spot]);
                var link=Box(work,"Move to tile "+i,p.x-view.HalfWidth,p.y-view.HalfHeight,view.HalfWidth*2,view.HalfHeight*2);
                if(angled)link.gameObject.AddComponent<InkDiamondHit>();
                if(courtyardPlan!=null)
                {
                    var hit=link.gameObject.AddComponent<InkCourtyardHit>();
                    hit.Game=this;
                    hit.Tile=spot;
                }
                WalkButton(link,()=>ChooseTile(spot));
            }
            markers=new (int,Image,Text)[map.Plates.Length];
            for(int i=0;i<markers.Length;i++)
            {
                var (plate,pos)=map.Plates[i];
                var point=Center(pos);
                var plaque=Panel(work,"Marker "+InkLevel.Han(plate),point.x+unit*.51f,point.y-unit*.60f,
                    unit*.40f,unit*.40f,Ink,true);
                var glyph=Label(plaque,InkLevel.Han(plate),0,0,unit*.40f,unit*.40f,
                    Mathf.Max(16,(int)(unit*.30f)),Gold);
                WalkButton(plaque,()=>ChooseTile(pos));
                markers[i]=(pos,plaque.GetComponent<Image>(),glyph);
            }
            for(int i=0;i<tags.Length;i++)
            {
                int word=i;
                var tag=tags[i];
                tag.SetAsLastSibling();
                WalkButton(Box(tag,"Word face "+i,unit*.055f,unit*.025f,unit*.89f,unit*.91f),()=>ChooseStone(word));
            }
            if(following)
            {
                MountFollowTraveler();
                RefreshFollowCamera(true);
            }
            DrawWorldFeedback();
            if(trail==null)
            {
                DrawChapter();
                DrawLearningChip();
            }
            else
            {
                MountMasterLin();
                MountTrailVisuals();
                MountTrailLessonGuide();
            }
            DrawMenu();
        }

        void DrawMenu()
        {
            if(trail==null)
            {
                var button=Box(page,"settings",1338,24,71,57);
                Icon(button,"gear",Pale,22,10,27);
                Type(button,"Menu",7,36,55,18,14,Pale,TextAnchor.MiddleCenter);
                menu=Click(button,Settings);
                return;
            }
            const float width=108,height=45;
            var menuFrame=Panel(page,"settings",1308,741,width,height,Alpha(Hex("BE9A67"),.60f),true);
            Panel(menuFrame,"Ink face",1.3f,1.3f,width-2.6f,height-2.6f,Hex("222829"),true);
            Panel(menuFrame,"Lacquer light",11,3,width-22,1,Alpha(Gold,.24f));
            Icon(menuFrame,"gear",Gold,14,13,19);
            Type(menuFrame,"Menu",42,0,55,height,17,Pale);
            menu=Click(menuFrame,Settings);
        }

        Vector2 Center(int spot)=>followCamera==null?view.Point(spot):followCamera.Point(spot);
        void PositionWord(int i)
        {
            var tag=tags[i];
            int tile=state.Blocks[i];
            if(following && tile>=0 && !followCamera.PropVisible(tile))
            {
                tag.gameObject.SetActive(false);
                return;
            }
            tag.gameObject.SetActive(true);
            var c=actors.WordCenter(i);
            float size=actors.WordUnit(i);
            tag.localScale=Vector3.one*(size/unit);
            tag.anchoredPosition=new Vector2(c.x-size*.5f,size*.5f-c.y);
        }

        bool Move(Vector2Int change,bool pull=false,bool hop=false,bool stream=false,bool route=false)
        {
            if(finished || dialog || state.Solved)return false;
            actors.CaptureStep();
            string obstacle;
            bool moved=pull?state.Move(change,true,out obstacle):state.WalkStep(change,out obstacle);
            if(hop && !moved)change=Vector2Int.zero;
            int mirror=moved?state.MirrorEntry:-1;
            nextMove=Time.unscaledTime+actors.Step(change,moved,mirror,hop,stream);
            if(!moved && !hop)
            {
                CancelWalk();
                ShowControlNotice(obstacle);
                return false;
            }
            if(moved)
            {
                lastDirection=change;
                TrackFollowStep(change,mirror,hop,route);
            }
            ClearControlNotice();
            if(mirror>=0 && !still)mirrorUntil=nextMove;
            if(state.Solved)solvedAt=Time.unscaledTime+actors.CompletionDelay;
            DrawWorldFeedback();
            return true;
        }

        void Undo()
        {
            if(!state.CanUndo)return;
            ResetInput();
            if(finished)
            {
                finished=false;
                DismissDialog();
                menu.gameObject.SetActive(true);
            }
            ClearControlNotice();
            if(trail!=null)
            {
                StopTrailSpeech();
                trailMessage="";
                ClearMasterLinHint();
                ClearTrailLessonAttempt();
            }
            nextMove=mirrorUntil=0;
            state.Undo();
            actors.Snap();
            if(following)
            {
                RefreshFollowCamera(true);
                if(trail!=null)RememberTrailCourtyard(state.Player);
            }
            else RefreshCourtyardCamera(true);
            DrawWorldFeedback();
        }

        void DrawChapter()
        {
            if(following)
            {
                var shade=Box(page,"Camera title shade",0,0,W,206).gameObject.AddComponent<InkFollowHeader>();
                shade.raycastTarget=false;
            }
            var slate=Box(page,"Room and current goal",50,22,1010,118);
            Icon(slate,"spark",Gold,0,12,23);
            Type(slate,state.Level.Name,34,0,910,52,47,Pale,TextAnchor.MiddleLeft,true);
            objective=Type(slate,"开",34,51,965,39,25,Pale);
            moveGuide=Type(slate,"",34,88,965,28,18,Hex("F4D6A9"));
            if(following)DrawFollowGuide();
            RefreshObjective();
        }

        void RefreshObjective()
        {
            if(objective)objective.text=CurrentGoal();
            if(moveGuide)moveGuide.text=state.Solved?"":state.HeldStone>=0?
                "Click the matching marker or press Space nearby  ·  Backspace to return the word":
                level==0 && !state.Active('D')?
                "Click the stone or press Space nearby  ·  Arrows / WASD move  ·  J jump":"";
            RefreshFollowGuide();
        }

        char NextMechanism()
        {
            if(level==4)
            {
                if(!state.HasEmber)return state.Active('E')?' ':'E';
                int squareGate=System.Array.IndexOf(state.Level.Floor,':');
                if(state.Player/state.Level.Width<=squareGate/state.Level.Width)return ' ';
                return state.Active('D')?' ':'D';
            }
            if(state.HasEmber)return level==5 && !state.Active('D')?'D':' ';
            if(level==7 && !view.IsUpperTerrace(state.Player))return state.Active('D')?' ':'D';
            string order=level switch {0=>"D",1=>"B",2=>"LW",3=>"BL",5=>"LW",6=>"LWDB",7=>"L",_=>""};
            foreach(char mechanism in order)
                if(!state.Active(mechanism))return mechanism;
            return ' ';
        }

        string CurrentGoal()
        {
            if(state.Solved)return "The ember has reached the lantern stand.";
            char target=NextMechanism();
            if(target!=' ')
            {
                char word=InkLevel.Expected(target);
                string verb=InkLevel.Han(word)+" ("+InkLevel.Meaning(word)+")";
                string noun=InkLevel.Han(target)+" ("+InkLevel.Meaning(target)+")";
                string fixture=InkLevel.TargetName(target).ToLowerInvariant();
                if(state.HeldVerb==word)
                    return target is 'D' or 'E'?$"Place {verb} on {noun} beside the {fixture}.":
                        $"Place {verb} on the {fixture} marker {noun}.";
                if(state.HeldStone>=0)return $"The {fixture} needs {verb}. Use Backspace to return the word you have.";
                return $"Pick up {verb} to {InkLevel.Effect(target).ToLowerInvariant()}.";
            }
            if(level==4)
            {
                if(!state.HasEmber)return "Go through the square gate and collect the ember.";
                int gate=System.Array.IndexOf(state.Level.Floor,':');
                if(state.Player/state.Level.Width<=gate/state.Level.Width)
                    return "Take the ember back through the square gate. Keep 开 for the second gate.";
            }
            if(level==7 && !view.IsUpperTerrace(state.Player))
                return "Walk through the lower gate and step into the moon mirror.";
            return state.HasEmber?"Carry the ember to the lantern stand.":
                "Follow the open path and collect the glowing ember.";
        }

        int GuidedTile()
        {
            if(trail!=null)return VisibleTrailGuide(TrailGuide());
            if(state.Solved)return -1;
            char target=NextMechanism();
            if(target!=' ')
            {
                char word=InkLevel.Expected(target);
                if(state.HeldVerb==word)
                    foreach(var (plate,pos) in state.Level.Plates)
                        if(plate==target)return pos;
                if(state.HeldStone<0)
                    for(int i=0;i<state.Blocks.Length;i++)
                        if(state.Level.Initial[i].verb==word)return state.Blocks[i];
                return -1;
            }
            if(level==4 && state.HasEmber)
            {
                int gate=System.Array.IndexOf(state.Level.Floor,':');
                if(state.Player/state.Level.Width<=gate/state.Level.Width)
                    return gate+state.Level.Width;
            }
            if(level==7 && !view.IsUpperTerrace(state.Player))
                return state.Level.Mirrors.First(mirror=>!view.IsUpperTerrace(mirror));
            return state.HasEmber?state.Level.Exit:state.Level.Ember;
        }

        Vector2 BoardOrigin()
        {
            if(following)return Vector2.zero;
            return new Vector2((W-view.Width)*.5f,angled?StageTop+(StageHeight-view.Height)*.55f:
                136+(610-view.Height)*.51f);
        }

        void ToggleHint()
        {
            showHint=!showHint;
            DrawWorldFeedback();
        }

        void DrawWorldFeedback()
        {
            RefreshObjective();
            if(trail==null)RefreshLearning();
            else
            {
                RefreshTrailVisuals();
                RefreshTrailLessonGuide();
            }
            actors.CueTile=GuidedTile();
            foreach(var (tile,face,glyph) in markers)
            {
                bool destination=state.HeldStone>=0 && tile==actors.CueTile;
                face.color=destination?Gold:Ink;
                glyph.color=destination?Ink:Gold;
            }
            actors.RefreshWalkTrail();
            if(feedback && feedback.parent==page)
            {
                feedback.gameObject.SetActive(false);
                Destroy(feedback.gameObject);
            }
            feedback=Box(page,"In-world guidance",0,0,W,H);
            if(dialog)feedback.SetSiblingIndex(dialog.GetSiblingIndex());
            if(showHint && trail==null)
            {
                var hint=Panel(feedback,"On-request hint",978,93,412,140,Alpha(Night,.94f));
                Panel(hint,"Copper lip",0,0,412,2,Gold);
                Type(hint,"HINT",17,8,355,29,17,Gold);
                Type(hint,state.Level.Hint,17,36,353,87,20,Pale);
            }
            if(mirrorUntil>0 && !still || state.Solved || following)return;
            ShowNearbyWord();
            if(state.Level.Mirrors.Length==2 && !showHint)
            {
                foreach(int mirror in state.Level.Mirrors)
                {
                    if(GridDistance(mirror,state.Player)>1)continue;
                    var sign=PinLabel("Moon mirror",OnScreen(mirror),176,40,Hex("BDE7E9"));
                    Label(sign,"Moon mirror",5,0,166,40,19,Pale);
                    break;
                }
            }
        }

        int GridDistance(int a,int b)
        {
            int w=state.Level.Width;
            return Mathf.Abs(a%w-b%w)+Mathf.Abs(a/w-b/w);
        }

        Vector2 OnScreen(int index)=>BoardToPage(Center(index));

        Rect LabelPosition(Vector2 pin,float width,float height)
        {
            var choices=new[]{
                new Vector2(pin.x+unit*.40f,pin.y-unit*1.10f-height*.25f),
                new Vector2(pin.x-unit*.38f-width,pin.y-unit*1.10f-height*.25f),
                new Vector2(pin.x-width*.5f,pin.y-unit*1.14f-height),
                new Vector2(pin.x+unit*.40f,pin.y+unit*.40f),
                new Vector2(pin.x-unit*.38f-width,pin.y+unit*.40f)
            };
            var avoid=new System.Collections.Generic.List<Rect>();
            for(int i=0;i<state.Level.Floor.Length;i++)
                if(state.Level.Floor[i] is '+' or ':' or 'X' or '*' or '=' or 'O' or '!' ||
                    InkLevel.IsPlate(state.Level.Floor[i]))
                    avoid.Add(Footprint(OnScreen(i)));
            foreach(int verb in state.Blocks)
                if(verb>=0)avoid.Add(Footprint(OnScreen(verb)));
            avoid.Add(Footprint(OnScreen(state.Player)));
            var best=new Rect();
            float bestScore=float.PositiveInfinity;
            foreach(var p in choices)
            {
                var place=new Rect(Mathf.Clamp(p.x,38,W-width-35),Mathf.Clamp(p.y,151,733-height),width,height);
                Vector2 exit=Vector2.Max(place.min,Vector2.Min(place.max,pin));
                float score=Vector2.Distance(exit,pin)+Vector2.Distance(place.position,p)*2;
                foreach(var exclusion in avoid)
                    if(exclusion.Overlaps(place))score+=270;
                if(score>=bestScore)continue;
                best=place;bestScore=score;
            }
            return best;
        }

        Rect Footprint(Vector2 point)=>new Rect(point.x-unit*.42f,point.y-unit*.66f,unit*.84f,unit*.95f);

        RectTransform PinLabel(string name,Vector2 pin,float w,float h,Color tint)
        {
            Rect place=LabelPosition(pin,w,h);
            var toward=Vector2.Max(place.min,Vector2.Min(place.max,pin));
            var lead=Box(feedback,"Sign thread",0,0,W,H);
            var gap=toward-pin;
            var start=pin+Vector2.ClampMagnitude(gap,unit*.60f);
            InkLeader.Mount(lead,start,toward,Alpha(tint,.81f));
            var tag=Panel(feedback,name,place.x,place.y,place.width,place.height,Alpha(Night,.94f));
            Panel(tag,"Seal rim",0,0,place.width,2,tint);
            return tag;
        }

        void ShowNearbyWord()
        {
            var map=state.Level;
            int player=state.Player;
            int range=3;
            char plate=' ';
            int at=-1;
            foreach(var seal in map.Plates)
            {
                int dist=GridDistance(seal.pos,player);
                if(dist>=range)continue;
                range=dist;plate=seal.plate;at=seal.pos;
            }
            if(at>=0)
            {
                bool active=state.Active(plate);
                char word=state.AtPlate(at);
                var pin=OnScreen(at);
                var tag=PinLabel("Rule by its seal",pin,221,gloss?66:43,active?Gold:Muted);
                char shown=active?InkLevel.Expected(plate):word;
                string phrase=(shown==' '?"":InkLevel.Han(shown))+InkLevel.Han(plate);
                Type(tag,phrase,13,3,111,41,26,active?Gold:Pale);
                if(active)Type(tag,plate switch {'L'=>"Lit",'B'=>"Crossable",'W'=>"Calm",_=>"Open"},127,4,89,38,17,Gold);
                else Type(tag,"Needs "+InkLevel.Han(InkLevel.Expected(plate)),126,4,91,37,17,Muted);
                if(gloss)Type(tag,active?InkLevel.Effect(plate):InkLevel.TargetName(plate),13,38,204,24,17,Pale);
                return;
            }
            if(!gloss)return;
            for(int i=0;i<state.Blocks.Length;i++)
            {
                if(state.Blocks[i]<0 || GridDistance(state.Blocks[i],player)>1)continue;
                char word=map.Initial[i].verb;
                var card=PinLabel("Nearby word gloss",OnScreen(state.Blocks[i]),142,38,Muted);
                Label(card,InkLevel.Pin(word)+"  ·  "+InkLevel.Meaning(word),5,0,132,37,19,Pale);
                return;
            }
        }

        void Complete()
        {
            if(trail!=null){CompleteTrail();return;}
            finished=true;
            int next=Mathf.Min(InkBook.All.Length-1,level+1);
            progress=Mathf.Max(progress,next);
            Store("unlocked",progress);
            Store("solved",PlayerPrefs.GetInt(Pref+"solved")|1<<level);
            ShowResult();
        }

        void ShowResult()
        {
            ResetInput();
            menu.gameObject.SetActive(false);
            bool moreRooms=level<InkBook.All.Length-1;
            dialog=Box(page,"Restored garden",0,0,W,H);
            results=dialog.gameObject.AddComponent<CanvasGroup>();
            InkMarks.Mount(Box(dialog,"Ember insignia",55,683,56,56),6,Gold);
            Type(dialog,moreRooms?"Ember restored":"The garden is lit",130,657,566,63,48,Pale,TextAnchor.MiddleLeft,true);
            Type(dialog,moreRooms?InkBook.All[level+1].Name+" awaits.":"You carried the last ember through the garden.",
                132,722,558,47,24,Pale);
            var sentence=RecentSentence();
            if(sentence!=null)
                Action(dialog,"again_sentence","Tell what happened",875,643,285,45,
                    ()=>ShowGardenSentence(sentence,ShowResult));
            Action(dialog,"takeback","Undo  ·  Z",875,706,121,51,Undo);
            Action(dialog,"replay","Play again",1020,706,140,51,()=>StartLevel(level));
            Action(dialog,"next",moreRooms?"Next room   →":"Back to title",1184,700,221,61,
                ()=>{if(moreRooms)StartLevel(level+1);else Cover();},true).Select();
        }

        RectTransform Modal(string title,int height,System.Action back=null)
        {
            ResetInput();
            DismissDialog();
            dialogBack=back;
            dialog=Box(page,"Garden sheet",0,0,W,H);
            var shade=Panel(dialog,"Shade",-360,-360,W+720,H+720,Alpha(Night,.79f));
            shade.GetComponent<Image>().raycastTarget=true;
            var card=Panel(dialog,"Paper",397,(H-height)*.5f,646,height,Cream);
            Panel(card,"Red margin",0,0,646,4,Vermilion);
            Type(card,title,38,22,520,70,47,Ink,TextAnchor.MiddleLeft,true);
            Action(card,"close","×",573,23,45,45,CloseDialog,false,true);
            return card;
        }

        System.Action dialogBack;

        void DismissDialog()
        {
            if(!dialog)return;
            dialog.gameObject.SetActive(false);
            Destroy(dialog.gameObject);
            dialog=null;
            dialogBack=null;
            results=null;
        }

        void CloseDialog()
        {
            if(!dialog)return;
            var back=dialogBack;
            DismissDialog();
            ResetInput();
            if(back!=null)back();
            else if(finished && playing)Cover();
            else if(!playing)page.Find("play")?.GetComponent<Button>().Select();
        }

        void Rooms()
        {
            var card=Modal("The garden path",667,playing?(System.Action)Settings:null);
            int marks=PlayerPrefs.GetInt(Pref+"solved");
            for(int i=0;i<InkBook.All.Length;i++)
            {
                int index=i;
                int y=93+i*66;
                string status=(marks&(1<<i))!=0?" •":"";
                string label=(i+1).ToString("00")+"    "+InkBook.All[i].Name+status;
                var room=Action(card,"room_"+i,label,37,y,568,53,()=>ChooseAvatar(()=>StartLevel(index),Rooms),false,true);
                room.interactable=i<=progress;
                if(i==progress)room.Select();
            }
        }

        void Settings()
        {
            var card=Modal("Pause",660);
            Type(card,state.Level.Name,41,90,536,47,24,Ink,TextAnchor.MiddleLeft,true);
            Action(card,"resume","Resume",39,145,566,58,CloseDialog,true,true).Select();
            Action(card,"undo","Undo  ·  Z",39,225,171,47,()=>{CloseDialog();Undo();},false,true).interactable=state.CanUndo;
            Action(card,"restart","Restart  ·  R",233,225,171,47,RestartGarden,false,true);
            Action(card,"hint",showHint?"Hide hint":"Hint  ·  H",428,225,177,47,()=>{CloseDialog();ToggleHint();},false,true);
            Action(card,"rooms",trail==null?"Rooms":"Lessons",39,281,263,47,()=>{
                if(trail==null)Rooms();else TrailLessons();},false,true);
            Action(card,"home","Title screen",324,281,281,47,Cover,false,true);
            Action(card,"view","Camera  ·  "+CameraName(CurrentView),39,351,263,49,CameraSettings,false,true);
            Action(card,"gloss",gloss?"Word help  ·  On":"Word help  ·  Off",324,351,281,49,()=>{
                gloss=!gloss;Store("gloss",gloss?1:0);DrawLevel();Settings();},false,true);
            Action(card,"motion",still?"Reduced motion  ·  On":"Reduced motion  ·  Off",39,408,263,49,()=>{
                still=!still;Store("motion",still?1:0);DrawLevel();Settings();},false,true);
            Action(card,"fullScreen",Screen.fullScreen?"Play in a window  ·  F":"Play fullscreen  ·  F",324,408,281,49,()=>{
                ToggleFullScreen();
                CloseDialog();
            },false,true);
            Action(card,"controls","Controls",39,476,263,44,Controls,false,true);
            Action(card,"avatar_settings","Avatar  ·  "+InkAvatars.Name(avatarIndex),324,476,281,44,
                ()=>ChooseAvatar(ApplyAvatarInGarden,Settings,true),false,true);
            if(trail==null)
            {
                Action(card,"learning","Mandarin practice",39,529,566,44,Learning,false,true);
                Type(card,"Click stones and their markers. Press J to jump.",42,583,557,52,21,Ink);
            }
            else
            {
                Action(card,"trail_voice",trailVoice?"Pronunciation  ·  On":"Pronunciation  ·  Off",
                    39,529,566,44,ToggleTrailVoice,false,true);
                Type(card,"Carry each word to its matching socket. Backspace returns the word.",42,583,557,52,21,Ink);
            }
        }

        void ApplyAvatarInGarden()
        {
            actors.Avatar=avatarIndex;
            actors.SetVerticesDirty();
            if(followTraveler)followTraveler.SetVerticesDirty();
            Settings();
        }

        void Controls()
        {
            var sheet=Modal("Controls",604,Settings);
            Type(sheet,"Click the path, or move with arrows or WASD. Hold two directions to walk diagonally.",39,99,566,71,23,Ink);
            Type(sheet,trail!=null?"Click a word to pick it up, then click the glowing socket to place it. Space works nearby. Backspace returns the word.":
                "Click a stone to pick it up, then click its matching marker. Space works within reach. Backspace returns the word.",39,177,566,81,23,Ink);
            Type(sheet,"Press J to jump. Hold a direction to hop one tile along the path.",39,265,566,69,23,Ink);
            Type(sheet,"Follow turns as you walk. Q and E turn it by hand. V changes views.",39,343,566,60,22,Ink);
            Type(sheet,"Z Undo  ·  R Restart  ·  H Hint  ·  F Fullscreen  ·  Esc Pause",39,419,566,55,20,Ink);
            Action(sheet,"back","Back to pause",39,502,284,54,Settings,true,true).Select();
        }

        static void ToggleFullScreen()
        {
            bool window=Screen.fullScreen;
            Store("windowed",window?1:0);
            if(window)Screen.SetResolution(1280,720,FullScreenMode.Windowed);
            else Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
        }

        static void Store(string key,int value){PlayerPrefs.SetInt(Pref+key,value);PlayerPrefs.Save();}

        static Text Label(Transform p,string text,float x,float y,float w,float h,int size,Color color)
            =>Type(p,text,x,y,w,h,size,color,TextAnchor.MiddleCenter);
        static Button Action(RectTransform p,string id,string text,float x,float y,float w,float h,System.Action action,
                             bool solid=false,bool paper=false)
        {
            var r=Box(p,id,x,y,w,h);
            var color=paper?Ink:Pale;
            if(solid){Fill(r,Vermilion);Panel(r,"Lacquer lip",1,1,w-2,1.3f,Gold);color=Pale;}
            else Panel(r,"Rule",0,h-4,w,1,paper?Hex("A7967D"):Hex("556D67"));
            Label(r,text,3,0,w-6,h,solid?25:22,color);
            return Click(r,action);
        }
    }
}
