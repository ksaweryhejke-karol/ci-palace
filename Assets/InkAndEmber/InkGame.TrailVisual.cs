using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const float TrailCardWidth=112,TrailCardHeight=89,TrailClueWidth=92,TrailClueHeight=124;
        const float TrailStoneBase=33f;
        const float DioramaStoneTileWidth=.69f,DioramaBannerTileWidth=.49f;
        static readonly Color TrailPaper=Hex("F9E8C9"),TrailInk=Hex("172928"),TrailBrass=Hex("D9B67F");
        static readonly Color[] TrailPigments={Hex("82AA81"),Hex("DCB36C"),Hex("AA91BE"),
            Hex("B88D9D"),Hex("79B2A7"),Hex("78A9CB"),Hex("C77C68")};
        static readonly Vector2[] SocketCorners={new(-.40f,-.40f),new(.40f,-.40f),new(.40f,.40f),new(-.40f,.40f)};
        static readonly string[] SocketShortRoles={"人","时","地","伴","态","动","物"};
        static readonly Vector2Int[] CluePavers={Vector2Int.down,Vector2Int.left,Vector2Int.right,Vector2Int.up,
            new(-1,-1),new(1,-1),new(-2,0),new(2,0),new(0,-2),new(-1,1),new(1,1),new(0,2)};

        sealed class TrailSocketView
        {
            internal InkTrailSocketArt Art;
            internal RectTransform Hit;
            internal Text Label,Reading;
            internal InkTrailSocketHit HitShape;
            internal Vector2 Position;
            internal Color Pigment;
        }

        sealed class TrailOptionView
        {
            internal RectTransform Root,Cloth,Foot;
            internal InkTrailStamp Stamp;
            internal InkTrailCloth ClothArt;
            internal InkTrailFooting FootArt;
            internal Text Word,Pinyin,Gloss,ClueWord,ClueGloss;
            internal CanvasGroup Fade;
            internal InkTrailWord Vocabulary;
            internal Color Pigment;
            internal Vector2 Rest,Ground;
            internal float Scale;
            internal int ClueTile;
            internal bool Visible;
        }

        RectTransform trailChoiceLayer,trailClueLayer,trailSocketLayer,trailTip,trailSocketGuide,trailGuideLeader;
        TrailSocketView[] trailSockets;
        TrailOptionView[] trailOptions;
        TrailOptionView trailCarry;
        Text trailTipText,trailGuideText;
        Image trailGuideFace,trailGuideAccent,trailGuideLine;
        string trailTipShown;
        InkTrailWord trailHeldShown;
        readonly Vector2[] socketProjection=new Vector2[4];
        int trailCountShown=-1,trailLandingSlot=-1;
        float trailLiftSince,trailDropSince,trailTipUntil;
        Vector2 trailLiftStart,trailDropStart;
        float trailLiftScale,trailDropScale;
        bool DioramaTrailView=>view.Angled && followCamera==null;

        void MountTrailVisuals()
        {
            if(trail==null)return;
            trailCountShown=-1;
            trailLandingSlot=-1;
            trailHeldShown=null;
            trailTipShown="";
            trailSocketLayer=Box(work,"Sentence inlays",0,0,work.rect.width,work.rect.height);
            trailSocketLayer.SetSiblingIndex(actors.transform.GetSiblingIndex());
            trailClueLayer=Box(work,"Vocabulary banners",0,0,work.rect.width,work.rect.height);
            trailChoiceLayer=Box(work,"Trail word stones",0,0,work.rect.width,work.rect.height);
            trailSockets=new TrailSocketView[trail.Length];
            for(int i=0;i<trailSockets.Length;i++)trailSockets[i]=MountTrailSocket(i);
            trailOptions=new TrailOptionView[3];
            for(int i=0;i<trailOptions.Length;i++)trailOptions[i]=MountTrailOption(i);
            trailCarry=MountTrailCard("Carried trail stone",TrailCardWidth,false);
            trailCarry.Fade.blocksRaycasts=false;
            trailCarry.Fade.interactable=false;
            trailCarry.Root.gameObject.SetActive(false);
            trailSocketGuide=null;
            if(followCamera!=null)MountTrailSocketGuide();
            trailTip=Panel(page,"Trail feedback",0,0,414,49,Alpha(Hex("162523"),.94f),true);
            trailTip.pivot=new Vector2(.5f,.5f);
            Panel(trailTip,"Brass lip",5,0,404,1,TrailBrass);
            trailTipText=Label(trailTip,"词",13,3,388,43,17,TrailPaper);
            trailTipText.resizeTextForBestFit=true;
            trailTipText.resizeTextMinSize=14;
            trailTipText.resizeTextMaxSize=17;
            trailTip.gameObject.SetActive(false);
            RefreshTrailVisuals();
        }

        void MountTrailSocketGuide()
        {
            trailGuideLeader=Panel(trailChoiceLayer,"Socket guide leader",0,0,1.3f,1,TrailBrass);
            trailGuideLeader.pivot=new Vector2(.5f,0);
            trailGuideLine=trailGuideLeader.GetComponent<Image>();
            trailSocketGuide=Panel(trailChoiceLayer,"Trail socket guide",0,0,106,38,TrailInk,true);
            trailSocketGuide.pivot=new Vector2(.5f,.5f);
            trailGuideFace=trailSocketGuide.GetComponent<Image>();
            trailGuideAccent=Panel(trailSocketGuide,"Socket guide rim",7,2,92,1.4f,TrailBrass).GetComponent<Image>();
            trailGuideText=Label(trailSocketGuide,"动作",5,1,96,36,23,TrailPaper);
            WalkButton(trailSocketGuide,TrailPlace);
        }

        TrailSocketView MountTrailSocket(int index)
        {
            var background=Box(trailSocketLayer,"Trail inlay "+index,0,0,work.rect.width,work.rect.height);
            var art=background.gameObject.AddComponent<InkTrailSocketArt>();
            art.raycastTarget=false;
            var label=Label(background,"词",0,0,100,26,19,TrailPaper);
            label.rectTransform.pivot=new Vector2(.5f,.5f);
            var reading=Label(background," ",0,0,90,17,12,TrailInk);
            reading.rectTransform.pivot=new Vector2(.5f,.5f);
            var hit=Box(trailChoiceLayer,"Trail slot "+index,0,0,24,24);
            WalkButton(hit,TrailPlace);
            return new TrailSocketView
            {
                Art=art,Hit=hit,HitShape=hit.gameObject.AddComponent<InkTrailSocketHit>(),Label=label,Reading=reading,
                Pigment=TrailPigments[(int)trail.Chapter.RoleAt(index)]
            };
        }

        TrailOptionView MountTrailCard(string name,float width,bool overhead)
        {
            var root=Box(trailChoiceLayer,name,0,0,width,TrailCardHeight);
            root.pivot=new Vector2(.5f,.5f);
            bool largerCaption=overhead || DioramaTrailView;
            var option=new TrailOptionView
            {
                Root=root,Stamp=InkTrailStamp.Mount(root,TrailBrass),Fade=root.gameObject.AddComponent<CanvasGroup>(),
                Word=Label(root,"词",5,10,width-10,37,37,TrailInk),
                Pinyin=Label(root," ",6,47,width-12,17,largerCaption?18:16,TrailInk),
                Gloss=Label(root," ",5,64,width-10,DioramaTrailView?15:13,largerCaption?15:13,TrailInk)
            };
            option.Pinyin.resizeTextForBestFit=true;
            option.Pinyin.resizeTextMinSize=12;
            option.Pinyin.resizeTextMaxSize=largerCaption?18:16;
            option.Gloss.resizeTextForBestFit=true;
            option.Gloss.resizeTextMinSize=10;
            option.Gloss.resizeTextMaxSize=largerCaption?15:13;
            return option;
        }

        TrailOptionView MountTrailOption(int index)
        {
            bool overhead=!view.Angled;
            float width=overhead?134:TrailCardWidth;
            var option=MountTrailCard("Trail candidate "+index,width,overhead);
            var hit=Box(option.Root,"Trail word "+index,3,7,width-6,TrailCardHeight-11);
            WalkButton(hit,()=>TrailPick(index));
            option.Foot=Box(trailSocketLayer,"Trail carving "+index,0,0,110,40);
            option.Foot.pivot=new Vector2(.5f,.5f);
            option.FootArt=option.Foot.gameObject.AddComponent<InkTrailFooting>();
            option.FootArt.raycastTarget=false;
            option.Cloth=Box(trailClueLayer,"Trail cloth clue "+index,0,0,TrailClueWidth,TrailClueHeight);
            option.Cloth.pivot=new Vector2(.5f,0);
            option.ClothArt=option.Cloth.gameObject.AddComponent<InkTrailCloth>();
            option.ClothArt.raycastTarget=false;
            option.ClueWord=Label(option.Cloth,"词",15,65,62,20,22,TrailInk);
            option.ClueGloss=Label(option.Cloth," ",14,81,64,18,12,TrailInk);
            option.ClueGloss.resizeTextForBestFit=true;
            option.ClueGloss.resizeTextMinSize=8;
            option.ClueGloss.resizeTextMaxSize=12;
            option.ClueGloss.verticalOverflow=VerticalWrapMode.Truncate;
            var clothHit=Box(option.Cloth,"Trail clue "+index,17,14,59,86);
            WalkButton(clothHit,()=>ListenToTrailClue(index));
            return option;
        }

        void BindTrailCard(TrailOptionView option,InkTrailWord word,Color tone)
        {
            bool newWord=option.Vocabulary!=word;
            option.Stamp.Pigment(tone);
            option.Word.text=word.Han;
            option.Pinyin.text=word.Pinyin;
            option.Gloss.text=word.English;
            int hanSize=word.Han.Length>3?24:word.Han.Length>2?31:37;
            if(DioramaTrailView)
            {
                if(newWord)
                {
                    FitDioramaCardLine(option.Word,hanSize);
                    FitDioramaCardLine(option.Pinyin,18);
                    FitDioramaCardLine(option.Gloss,15);
                }
            }
            else option.Word.fontSize=hanSize;
            option.Gloss.gameObject.SetActive(gloss);
            option.Vocabulary=word;
            option.Pigment=tone;
            if(!option.Cloth)return;
            option.ClothArt.Bind(word.Key,tone);
            option.ClueWord.text=word.Han;
            option.ClueWord.fontSize=word.Han.Length>3?15:word.Han.Length>2?19:22;
            option.ClueGloss.text=word.English;
            option.ClueGloss.gameObject.SetActive(gloss);
        }

        static void FitDioramaCardLine(Text line,int fontSize)
        {
            line.resizeTextForBestFit=false;
            line.horizontalOverflow=HorizontalWrapMode.Overflow;
            line.fontSize=fontSize;
            float width=line.preferredWidth;
            float available=line.rectTransform.rect.width-5;
            if(width>available)line.fontSize=Mathf.FloorToInt(fontSize*available/width);
        }

        void SetTrailClueTiles()
        {
            for(int i=0;i<trailOptions.Length;i++)
            {
                int stone=trail.Tile(i);
                int court=trailCourtyards.At(stone);
                trailOptions[i].ClueTile=stone;
                float best=float.PositiveInfinity;
                foreach(var shift in CluePavers)
                {
                    int tile=state.Level.Next(stone,shift);
                    if(tile<0 || trailCourtyards.At(tile)!=court || state.Level.Floor[tile]!='.' ||
                        tile==state.Level.Start || MasterLinUsesTile(tile) ||
                        System.Array.IndexOf(trail.Chapter.Slots,tile)>=0 || System.Array.IndexOf(trail.Chapter.Choices,tile)>=0)continue;
                    bool taken=false;
                    for(int prev=0;prev<i;prev++)
                        if(trailOptions[prev].ClueTile==tile)taken=true;
                    if(taken)continue;
                    if(DioramaTrailView)
                    {
                        float score=shift.sqrMagnitude*.16f+DioramaClueCrowding(tile,i);
                        if(score>=best)continue;
                        best=score;
                    }
                    trailOptions[i].ClueTile=tile;
                    if(!DioramaTrailView)break;
                }
            }
        }

        float DioramaClueCrowding(int tile,int option)
        {
            float scale=TrailClueScale(tile);
            var size=new Vector2(TrailClueWidth,TrailClueHeight)*scale;
            var center=Center(tile)-new Vector2(0,size.y*.50f);
            float penalty=0;
            for(int i=0;i<trailOptions.Length;i++)
            {
                int stone=trail.Tile(i);
                float blockScale=TrailStoneScale(stone);
                var blockSize=new Vector2(TrailCardWidth,TrailCardHeight)*blockScale;
                var blockCenter=Center(stone)-new Vector2(0,TrailStoneBase*blockScale);
                penalty+=TrailClueOverlap(center,size,blockCenter,blockSize)*3.8f;
            }
            for(int i=0;i<option;i++)
            {
                int otherTile=trailOptions[i].ClueTile;
                var otherSize=new Vector2(TrailClueWidth,TrailClueHeight)*TrailClueScale(otherTile);
                var otherCenter=Center(otherTile)-new Vector2(0,otherSize.y*.50f);
                penalty+=TrailClueOverlap(center,size,otherCenter,otherSize)*4.8f;
                penalty+=Mathf.Clamp01(1-Mathf.Abs(center.x-otherCenter.x)/size.x)*.58f;
            }
            return penalty;
        }

        static float TrailClueOverlap(Vector2 center,Vector2 size,Vector2 other,Vector2 otherSize)
        {
            Vector2 space=(size+otherSize)*.5f;
            float width=Mathf.Max(0,space.x+4-Mathf.Abs(center.x-other.x));
            float height=Mathf.Max(0,space.y+4-Mathf.Abs(center.y-other.y));
            return width*height/(size.x*size.y);
        }

        void RefreshTrailVisuals()
        {
            if(trail==null || !trailChoiceLayer || trailChoiceLayer.parent!=work)return;
            int count=trail.Count;
            bool picked=trail.Held!=null && trail.Held!=trailHeldShown;
            bool placed=trailHeldShown!=null && count>trailCountShown && !still;
            if(count<trailCountShown || picked)trailLandingSlot=-1;
            if(placed)
            {
                trailLandingSlot=count-1;
                trailDropSince=Time.unscaledTime;
                trailDropScale=trailCarry.Root.localScale.x;
                trailDropStart=new Vector2(trailCarry.Root.anchoredPosition.x,-trailCarry.Root.anchoredPosition.y);
            }
            if(picked)
            {
                var source=trailOptions[trail.HeldChoice];
                trailLiftSince=source.Visible?Time.unscaledTime:Time.unscaledTime-1;
                trailLiftStart=source.Rest;
                trailLiftScale=source.Scale;
                BindTrailCard(trailCarry,trail.Held,Color.Lerp(TrailPigments[(int)trail.Held.Role],TrailBrass,.27f));
            }
            if(count!=trailCountShown && !trail.Finished)SetTrailClueTiles();
            trailHeldShown=trail.Held;
            trailCountShown=count;
            if(!trail.Finished)
                for(int i=0;i<trailOptions.Length;i++)
                {
                    var word=trail.Options[i];
                    BindTrailCard(trailOptions[i],word,Color.Lerp(TrailPigments[(int)word.Role],
                        i==2?TrailPaper:TrailInk,i==0?0:.095f));
                }
            if(trailTipShown!=trailMessage)
            {
                trailTipShown=trailMessage;
                trailTipText.text=trailMessage;
                trailTipUntil=Time.unscaledTime+4f;
            }
            AnimateTrailVisuals();
        }

        void AnimateTrailVisuals()
        {
            if(trail==null || !trailChoiceLayer || trailChoiceLayer.parent!=work)return;
            PositionTrailSockets();
            PositionTrailOptions();
            PositionCarriedTrailStone();
            PositionTrailSocketGuide();
            bool showTip=!dialog && !string.IsNullOrEmpty(trailTipShown) && Time.unscaledTime<trailTipUntil;
            trailTip.gameObject.SetActive(showTip);
            if(showTip)
            {
                var position=BoardToPage(actors.TrailKeeperPoint);
                trailTip.anchoredPosition=new Vector2(Mathf.Clamp(position.x,231,W-231),-
                    Mathf.Clamp(position.y+63,152,H-32));
            }
        }

        void PositionTrailSocketGuide()
        {
            if(!trailSocketGuide)return;
            bool visible=trail.Held!=null && !dialog && followCamera.PropVisible(trail.Slot);
            trailSocketGuide.gameObject.SetActive(visible);
            trailGuideLeader.gameObject.SetActive(visible);
            if(!visible)return;

            int tile=trail.Slot;
            Vector2 anchor=Center(tile);
            Vector2 keeper=actors.TrailKeeperPoint;
            float direction=anchor.x<185 || anchor.x>keeper.x+64 && anchor.x<W-184?1:-1;
            float size=followCamera.UnitAt(tile);
            var tab=new Vector2(Mathf.Clamp(anchor.x+direction*Mathf.Clamp(size*.83f,69,123),70,W-70),
                Mathf.Clamp(anchor.y-Mathf.Clamp(size*.73f,51,106),152,H-38));
            trailSocketGuide.anchoredPosition=new Vector2(tab.x,-tab.y);
            Color tone=TrailPigments[(int)trail.Role];
            trailGuideFace.color=Color.Lerp(TrailInk,tone,.37f);
            trailGuideAccent.color=Color.Lerp(tone,TrailPaper,.31f);
            trailGuideLine.color=Alpha(TrailBrass,.82f);
            trailGuideText.text=trail.Role==InkTrailRole.Action?"动作":InkTrailBook.RoleHan(trail.Role);
            trailGuideText.fontSize=trailGuideText.text.Length>4?19:23;
            var foot=new Vector2(tab.x-direction*21,tab.y+17);
            Vector2 span=new(foot.x-anchor.x,anchor.y-foot.y);
            trailGuideLeader.anchoredPosition=new Vector2(anchor.x,-anchor.y);
            trailGuideLeader.sizeDelta=new Vector2(1.35f,span.magnitude);
            trailGuideLeader.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(-span.x,span.y)*Mathf.Rad2Deg);
        }

        Vector2 SocketCorner(int tile,Vector2 offset)
        {
            if(followCamera!=null)return followCamera.Point(followCamera.Grid(tile)+offset,tile,.014f);
            if(view.Angled)return Center(tile)+new Vector2((offset.x-offset.y)*view.HalfWidth,
                (offset.x+offset.y)*view.HalfHeight);
            return Center(tile)+offset*unit;
        }

        void PositionTrailSockets()
        {
            for(int i=0;i<trailSockets.Length;i++)
            {
                var socket=trailSockets[i];
                int tile=trail.Chapter.Slots[i];
                // A dim landing can be walked onto. Its inlays come into view on arrival.
                float reveal=CourtyardAt(tile)==courtyardRegion?.20f:.52f;
                bool visible=courtyardPlan!=null?CourtyardPropLight(tile)>reveal:
                    followCamera==null || followCamera.PropVisible(tile);
                bool active=!trail.Finished && i==trail.Count;
                bool full=i<trail.Count && i!=trailLandingSlot;
                socket.Position=Center(tile);
                socket.Art.gameObject.SetActive(visible);
                socket.Hit.gameObject.SetActive(visible && active &&
                    (courtyardPlan==null || CourtyardAt(tile)==courtyardRegion));
                if(!visible)continue;
                var min=new Vector2(float.PositiveInfinity,float.PositiveInfinity);
                var max=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
                for(int corner=0;corner<4;corner++)
                {
                    socketProjection[corner]=SocketCorner(tile,SocketCorners[corner]);
                    min=Vector2.Min(min,socketProjection[corner]);
                    max=Vector2.Max(max,socketProjection[corner]);
                }
                socket.Art.Set(socketProjection,socket.Pigment,active,full,active && trail.Held!=null,still);
                socket.Hit.anchoredPosition=new Vector2(min.x,-min.y);
                socket.Hit.sizeDelta=max-min;
                socket.HitShape.Set(socketProjection,min);

                float height=max.y-min.y;
                float width=max.x-min.x;
                InkTrailRole role=trail.Chapter.RoleAt(i);
                string inscription=full?trail.Selected[i].Han:
                    width<62 || height<30?SocketShortRoles[(int)role]:InkTrailBook.RoleHan(role);
                bool reading=full && !view.Angled && height>37;
                socket.Label.text=inscription;
                socket.Label.fontSize=Mathf.Clamp(Mathf.FloorToInt(Mathf.Min(height*(reading?.50f:.64f),
                    width*.80f/Mathf.Max(1,inscription.Length))),8,29);
                socket.Label.color=full?TrailInk:Color.Lerp(socket.Pigment,TrailPaper,active?.64f:.19f);
                socket.Label.rectTransform.sizeDelta=new Vector2(Mathf.Max(22,width*.89f),Mathf.Max(13,height));
                socket.Label.rectTransform.anchoredPosition=new Vector2(socket.Position.x,-socket.Position.y+(reading?5:0));
                socket.Reading.gameObject.SetActive(reading);
                if(reading)
                {
                    socket.Reading.text=trail.Selected[i].Pinyin;
                    socket.Reading.rectTransform.anchoredPosition=new Vector2(socket.Position.x,-socket.Position.y-height*.23f);
                    socket.Reading.rectTransform.sizeDelta=new Vector2(width*.91f,14);
                    socket.Reading.fontSize=Mathf.Clamp(Mathf.FloorToInt(width/Mathf.Max(1,socket.Reading.text.Length)*1.5f),9,13);
                }
            }
        }

        void PositionTrailOptions()
        {
            for(int i=0;i<trailOptions.Length;i++)
            {
                var option=trailOptions[i];
                int tile=trail.Tile(i);
                bool showFoot=!trail.Finished && (courtyardPlan!=null?
                    CourtyardAt(tile)==courtyardRegion && CourtyardPropLight(tile)>.20f:
                    followCamera==null || followCamera.PropVisible(tile));
                bool showStone=showFoot && i!=trail.HeldChoice;
                bool showClue=!trail.Finished && (courtyardPlan!=null?showFoot &&
                    CourtyardPropLight(option.ClueTile)>.20f:followCamera==null || followCamera.PropVisible(option.ClueTile));
                option.Visible=showStone;
                option.Root.gameObject.SetActive(showStone);
                option.Foot.gameObject.SetActive(showFoot);
                option.Cloth.gameObject.SetActive(showClue);
                if(showClue)PlaceTrailClue(option,tile);
                if(!showFoot)continue;
                option.Ground=Center(tile);
                option.Scale=TrailStoneScale(tile);
                option.Rest=option.Ground-new Vector2(0,TrailStoneBase*option.Scale);
                if(showStone)PlaceTrailCard(option,option.Rest,option.Scale);
                option.Foot.anchoredPosition=new Vector2(option.Ground.x,-option.Ground.y);
                option.Foot.localScale=Vector3.one*option.Scale;
                option.FootArt.Bind(option.Vocabulary?.Key,option.Pigment,!view.Angled,showStone);
            }
        }

        void PlaceTrailClue(TrailOptionView option,int stone)
        {
            int tile=option.ClueTile;
            Vector2 point=Center(tile);
            float scale=TrailClueScale(tile);
            if(tile==stone)point.x-=53*scale;
            option.Cloth.anchoredPosition=new Vector2(point.x,-point.y);
            option.Cloth.localScale=Vector3.one*scale;
        }

        float DioramaStoneScale=>2*view.HalfWidth*DioramaStoneTileWidth/TrailCardWidth;

        float TrailStoneScale(int tile)
        {
            if(followCamera!=null)return Mathf.Clamp(followCamera.UnitAt(tile)/121,.49f,1.22f);
            return DioramaTrailView?DioramaStoneScale:Mathf.Clamp(unit/125,.36f,.84f);
        }

        float TrailClueScale(int tile)
        {
            if(followCamera!=null)return Mathf.Clamp(followCamera.UnitAt(tile)/147,.39f,1.02f);
            return DioramaTrailView?2*view.HalfWidth*DioramaBannerTileWidth/TrailClueWidth:
                Mathf.Clamp(unit/94,.46f,.95f);
        }

        static void PlaceTrailCard(TrailOptionView option,Vector2 center,float size)
        {
            option.Root.anchoredPosition=new Vector2(center.x,-center.y);
            option.Root.localScale=Vector3.one*size;
        }

        void PositionCarriedTrailStone()
        {
            bool holding=trail.Held!=null;
            trailCarry.Root.gameObject.SetActive(holding || trailLandingSlot>=0);
            if(holding)
            {
                float size=actors.TrailKeeperUnit;
                float cardSize=DioramaTrailView?DioramaStoneScale*.81f:
                    Mathf.Clamp(size/(followCamera!=null?153:91),.54f,1.01f);
                var grip=DioramaTrailView?new Vector2(.60f,-.43f):new Vector2(.66f,-.58f);
                var target=actors.TrailKeeperPoint+grip*size;
                float t=still?1:Mathf.Clamp01((Time.unscaledTime-trailLiftSince)/.26f);
                float smooth=Mathf.SmoothStep(0,1,t);
                var at=Vector2.Lerp(trailLiftStart,target,smooth)-new Vector2(0,Mathf.Sin(t*Mathf.PI)*Mathf.Clamp(size*.17f,9,24));
                PlaceTrailCard(trailCarry,at,Mathf.Lerp(trailLiftScale,cardSize,smooth));
                trailCarry.Fade.alpha=1;
            }
            else if(trailLandingSlot>=0)
            {
                float t=Mathf.Clamp01((Time.unscaledTime-trailDropSince)/.32f);
                var socket=trailSockets[trailLandingSlot];
                var at=Vector2.Lerp(trailDropStart,socket.Position,Mathf.SmoothStep(0,1,t))-
                    new Vector2(0,Mathf.Sin(t*Mathf.PI)*17);
                PlaceTrailCard(trailCarry,at,Mathf.Lerp(trailDropScale,trailDropScale*.43f,Mathf.SmoothStep(0,1,t)));
                trailCarry.Fade.alpha=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.83f,1,t));
                if(t>=1)
                {
                    trailLandingSlot=-1;
                    trailCarry.Root.gameObject.SetActive(false);
                }
            }
        }
    }

    internal sealed class InkTrailSocketHit : MonoBehaviour,ICanvasRaycastFilter
    {
        readonly Vector2[] corners=new Vector2[4];

        internal void Set(Vector2[] outline,Vector2 origin)
        {
            for(int i=0;i<4;i++)corners[i]=outline[i]-origin;
        }

        public bool IsRaycastLocationValid(Vector2 screen,Camera camera)
        {
            var rect=(RectTransform)transform;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,screen,camera,out Vector2 local))return false;
            Vector2 point=new(local.x,-local.y);
            float winding=0;
            for(int i=0;i<4;i++)
            {
                Vector2 a=corners[i],edge=corners[(i+1)%4]-a,p=point-a;
                float side=edge.x*p.y-edge.y*p.x;
                if(Mathf.Abs(side)<.01f)continue;
                if(winding==0)winding=Mathf.Sign(side);
                else if(winding*side<0)return false;
            }
            return winding!=0;
        }
    }

    internal sealed class InkTrailSocketArt : MaskableGraphic
    {
        static readonly Color Ink=Hex("28382F"),Paper=Hex("FFF2D4"),Gold=Hex("E2BE78");
        readonly Vector2[] corners=new Vector2[4];
        Color pigment;
        bool current,filled,ready,still;
        float nextPulse;

        internal void Set(Vector2[] points,Color color,bool active,bool full,bool carrying,bool quiet)
        {
            bool changed=color!=pigment || active!=current || full!=filled || carrying!=ready || quiet!=still;
            pigment=color;
            current=active;
            filled=full;
            ready=carrying;
            still=quiet;
            for(int i=0;i<4;i++)
            {
                if((corners[i]-points[i]).sqrMagnitude>.0004f)changed=true;
                corners[i]=points[i];
            }
            if(active && !quiet && Time.unscaledTime>=nextPulse)
            {
                changed=true;
                nextPulse=Time.unscaledTime+.041f;
            }
            if(changed)SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            Vector2 offset=new(rect.xMin,rect.yMax);
            var art=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(offset.x,offset.y,0),
                Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            float pulse=still?.67f:.67f+Mathf.Sin(Time.unscaledTime*4.4f)*.18f;
            Color edge=filled?Color.Lerp(pigment,Paper,.44f):Color.Lerp(pigment,Ink,.29f);
            Color center=filled?Color.Lerp(pigment,Paper,.57f):Color.Lerp(pigment,Ink,.68f);
            if(current)Plate(mesh,offset,-.05f,Alpha(Gold,pulse*(ready?.42f:.20f)));
            Plate(mesh,offset,0,Alpha(Ink,.76f));
            Plate(mesh,offset,.047f,edge);
            Plate(mesh,offset,.104f,center);
            Plate(mesh,offset,.157f,Color.Lerp(center,pigment,filled?.18f:.25f));
            // High and low rim edges give the casting a visible recess in every view.
            Vector2 a=At(.108f,.13f),b=At(.90f,.13f),c=At(.90f,.87f),d=At(.108f,.87f);
            art.Thread(a,(a+b)*.5f,b,Alpha(Paper,current?.78f:.48f),1.25f,4);
            art.Thread(d,(d+c)*.5f,c,Alpha(Ink,.49f),1.22f,4);
            if(current)
            {
                art.Thread(a,(a+d)*.5f,d,Alpha(Gold,pulse),1.70f,4);
                art.Thread(b,(b+c)*.5f,c,Alpha(Gold,pulse),1.70f,4);
            }
            for(int i=0;i<4;i++)
            {
                Vector2 rivet=Vector2.Lerp(corners[i],At(.5f,.5f),.21f);
                art.Ellipse(rivet.x,rivet.y,current?1.65f:1.12f,1.02f,current?Gold:Alpha(Paper,.46f),8);
            }
        }

        Vector2 At(float x,float y)=>Vector2.LerpUnclamped(Vector2.LerpUnclamped(corners[0],corners[1],x),
            Vector2.LerpUnclamped(corners[3],corners[2],x),y);

        void Plate(VertexHelper mesh,Vector2 offset,float inset,Color color)
        {
            const float cut=.089f;
            float left=inset,right=1-inset,from=left+cut,to=right-cut;
            int first=mesh.currentVertCount;
            Vertex(mesh,offset,At(from,left),color);
            Vertex(mesh,offset,At(to,left),color);
            Vertex(mesh,offset,At(right,from),color);
            Vertex(mesh,offset,At(right,to),color);
            Vertex(mesh,offset,At(to,right),color);
            Vertex(mesh,offset,At(from,right),color);
            Vertex(mesh,offset,At(left,to),color);
            Vertex(mesh,offset,At(left,from),color);
            for(int i=1;i<7;i++)mesh.AddTriangle(first,first+i,first+i+1);
        }

        static void Vertex(VertexHelper mesh,Vector2 origin,Vector2 p,Color color)
            =>mesh.AddVert(new Vector3(origin.x+p.x,origin.y-p.y,0),(Color32)color,Vector2.zero);
    }

    internal sealed class InkTrailStamp : MaskableGraphic
    {
        static readonly Color Paper=Hex("F9E8CC"),Ink=Hex("172928"),Brass=Hex("D9B67F");
        Color pigment;

        internal static InkTrailStamp Mount(RectTransform host,Color tone)
        {
            var stamp=host.gameObject.AddComponent<InkTrailStamp>();
            stamp.pigment=tone;
            stamp.raycastTarget=false;
            return stamp;
        }

        internal void Pigment(Color value)
        {
            if(pigment==value)return;
            pigment=value;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var drawing=new ValleyIllustration(mesh,
                Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,new Vector3(1,-1,1)),
                Mathf.Abs(rectTransform.lossyScale.x));
            Stone(drawing,rect.width,rect.height);
        }
        void Stone(ValleyIllustration g,float width,float height)
        {
            g.Push(0,0,width/112,height/89);
            const string outline="M 13 6 L 94 6 L 104 15 L 104 74 L 95 81 L 12 81 L 3 74 L 3 16 Z";
            Color dark=Color.Lerp(pigment,Ink,.66f);
            g.Shape("M 94 6 L 108 13 L 111 19 L 111 77 L 103 85 L 96 87 L 13 87 L 3 79 L 3 72 L 91 73 Z",
                dark,Ink,1.12f);
            g.Fill("M 106 18 L 111 19 L 111 77 L 103 85 L 96 87 L 99 80 L 106 74 Z",Color.Lerp(dark,Ink,.29f));
            g.Stroke("M 7 79 L 14 84 L 94 84 L 103 81",Alpha(Paper,.31f),1.04f);
            g.Stroke("M 108 24 L 108 72",Alpha(Paper,.21f),1.15f);
            g.Shape(outline,pigment,dark,1.30f);
            g.Shape("M 16 12 L 91 12 L 99 20 L 99 70 L 92 76 L 16 76 L 8 70 L 8 20 Z",
                Color.Lerp(Paper,pigment,.21f),Alpha(dark,.72f),.93f);
            g.Fill("M 10 21 L 16 14 L 92 14 L 97 19 L 19 18 L 10 27 Z",Alpha(Paper,.55f));
            g.Stroke("M 12 70 L 18 75 L 92 75 L 97 70",Alpha(dark,.46f),1.03f);
            g.Shape("M 48 7 L 54 3.8 L 60 7 L 54 10.6 Z",Brass,dark,.72f);
            g.Ellipse(14,22,1.48f,1.48f,dark,9);
            g.Ellipse(93,22,1.48f,1.48f,dark,9);
            g.Stroke("M 12 63 L 16 66 L 20 65",Alpha(dark,.38f),.90f);
            g.Stroke("M 94 32 L 96 36 L 94 39",Alpha(dark,.35f),.86f);
            g.Stroke("M 21 51 L 91 51",Alpha(dark,.22f),.72f);
            g.Pop();
        }
    }
}
