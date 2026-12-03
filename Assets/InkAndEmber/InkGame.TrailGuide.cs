using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const float LessonGuideWidth=1368, LessonGuideHeight=68;
        static readonly Color LintelParchment=Hex("FAECD1"),LintelFaded=Hex("D2C6B3"),
            LintelGold=Hex("F0C884"),LintelJade=Hex("C5DFC0"),LintelRetry=Hex("F0C48C");

        sealed class TrailRoleInlay
        {
            public Text Role,Word;
            public Image Stone,Rule,Progress;
            public RectTransform Placed;
        }

        RectTransform trailLessonGuide,trailLessonFeedback,trailLessonBadge,trailLessonReturn;
        TrailRoleInlay[] trailLessonRoles;
        Text trailLessonProgress,trailLessonClue,trailLessonInstruction,trailLessonStatus,trailLessonGuess;
        Image trailLessonFeedbackPaper,trailLessonBadgeFace,trailLessonStatusRule;
        Font trailLessonLatin,trailLessonChinese;
        string trailLessonAttempt;
        InkTrailWord trailLessonAttemptStone;
        int trailLessonAttemptCount;
        bool trailLessonAttemptAccepted,trailLessonReturned;

        void MountTrailLessonGuide()
        {
            if(trail==null)return;
            ClearTrailLessonAttempt();
            trailLessonGuide=Box(page,"Sentence lintel",36,20,LessonGuideWidth,LessonGuideHeight);
            var art=trailLessonGuide.gameObject.AddComponent<InkTrailLessonLintel>();
            art.raycastTarget=false;

            trailLessonProgress=GuideText(trailLessonGuide,"Sentence progress","0 / 2",13,7,82,27,23,
                LintelParchment,TextAnchor.MiddleCenter);
            GuideText(trailLessonGuide,"Sentence progress label","pieces placed",9,34,90,17,14,
                LintelFaded,TextAnchor.MiddleCenter);
            Panel(trailLessonGuide,"Progress pillar",108,12,1,44,Alpha(LintelGold,.33f));

            const float first=122,gap=5;
            float span=Mathf.Min(126,Mathf.Floor(650f/trail.Length));
            float pip=70f/trail.Length;
            trailLessonRoles=new TrailRoleInlay[trail.Length];
            for(int i=0;i<trail.Length;i++)
            {
                var role=trail.Chapter.RoleAt(i);
                var position=Panel(trailLessonGuide,"Trail role inlay "+i,first+i*span,8,span-gap,52,
                    Alpha(Hex("504036"),.44f),true);
                var rule=Panel(position,"Carved baseline",5,47,span-gap-10,1.5f,Alpha(LintelGold,.42f));
                var roleLabel=GuideText(position,"Trail role label "+i,TrailRoleLabel(role),4,3,span-gap-8,20,16,
                    LintelFaded,TextAnchor.MiddleCenter);
                var wordLabel=GuideText(position,"Trail role value "+i,InkTrailBook.RoleHan(role),4,23,span-gap-8,23,20,
                    LintelParchment,TextAnchor.MiddleCenter);
                var placed=Box(position,"Placed check",span-gap-15,4,12,12);
                Icon(placed,"check",LintelJade,0,0,11);
                var progress=Panel(trailLessonGuide,"Sentence progress mark "+i,19+i*pip,55,pip-2,2,Alpha(LintelGold,.23f));
                trailLessonRoles[i]=new TrailRoleInlay {
                    Role=roleLabel,Word=wordLabel,Stone=position.GetComponent<Image>(),
                    Rule=rule.GetComponent<Image>(),Placed=placed,Progress=progress.GetComponent<Image>()
                };
            }

            float divider=first+trail.Length*span+11;
            Panel(trailLessonGuide,"Scene pillar",divider,11,1,46,Alpha(LintelGold,.34f));
            float x=divider+17,w=LessonGuideWidth-x-17;
            trailLessonClue=GuideText(trailLessonGuide,"Sentence scene clue","Read the scene.",x,7,w,54,19,
                LintelParchment,TextAnchor.MiddleLeft);
            trailLessonLatin=trailLessonClue.font;
            trailLessonChinese=trailLessonRoles[0].Word.font;
            trailLessonClue.lineSpacing=.89f;
            trailLessonClue.verticalOverflow=VerticalWrapMode.Overflow;
            MountTrailLessonFeedback();
            RefreshTrailLessonGuide();
        }

        void MountTrailLessonFeedback()
        {
            const float height=34;
            trailLessonFeedback=Panel(trailLessonGuide,"Sentence feedback strip",0,72,LessonGuideWidth,height,
                Hex("2D2A27"),true);
            trailLessonFeedbackPaper=trailLessonFeedback.GetComponent<Image>();
            trailLessonStatusRule=Panel(trailLessonFeedback,"Feedback accent",0,8,2,18,LintelGold).GetComponent<Image>();
            trailLessonBadge=Panel(trailLessonFeedback,"Sentence feedback badge",12,5,129,24,Hex("524439"),true);
            trailLessonBadgeFace=trailLessonBadge.GetComponent<Image>();
            trailLessonStatus=GuideText(trailLessonBadge,"Sentence feedback label","Look again",4,0,121,24,16,
                LintelRetry,TextAnchor.MiddleCenter);
            trailLessonGuess=GuideText(trailLessonFeedback,"Sentence attempted word","词",157,0,228,height,16,
                LintelParchment,TextAnchor.MiddleLeft);
            trailLessonInstruction=GuideText(trailLessonFeedback,"Sentence next instruction","Scene",157,0,
                1194,height,18,LintelParchment,TextAnchor.MiddleLeft);
            trailLessonInstruction.lineSpacing=.82f;
            trailLessonInstruction.verticalOverflow=VerticalWrapMode.Overflow;

            trailLessonReturn=Panel(trailLessonFeedback,"Return word stone",LessonGuideWidth-194,3,185,28,
                Hex("644E40"),true);
            Icon(trailLessonReturn,"back",LintelRetry,8,7,14);
            GuideText(trailLessonReturn,"Return stone label","Return stone",28,0,80,28,14,
                LintelParchment,TextAnchor.MiddleLeft);
            var key=Panel(trailLessonReturn,"Return keycap",113,5,65,18,Hex("342B25"),true);
            GuideText(key,"Return shortcut","Backspace",0,0,65,18,13,LintelRetry,TextAnchor.MiddleCenter);
            WalkButton(trailLessonReturn,()=>{if(CanAct())QueueHand(HandAction.Return);});
        }

        static Text GuideText(RectTransform parent,string name,string text,float x,float y,float width,float height,
            int size,Color tone,TextAnchor alignment)
        {
            var label=Type(parent,text,x,y,width,height,size,tone,alignment);
            label.name=name;
            label.resizeTextForBestFit=true;
            label.resizeTextMinSize=Mathf.Max(13,size-4);
            label.resizeTextMaxSize=size;
            label.verticalOverflow=VerticalWrapMode.Truncate;
            return label;
        }

        void ClearTrailLessonAttempt()
        {
            trailLessonAttempt=null;
            trailLessonAttemptStone=null;
            trailLessonReturned=false;
        }

        void NoteTrailLessonAttempt(string explanation,bool accepted)
        {
            if(trail==null)return;
            trailLessonAttempt=string.IsNullOrWhiteSpace(explanation)?
                (accepted?"That word fits the scene.":trail.StoryRetry):explanation;
            trailLessonAttemptStone=trail.Held;
            trailLessonAttemptCount=trail.Count;
            trailLessonAttemptAccepted=accepted;
            trailLessonReturned=false;
            showHint=false;
            ClearMasterLinHint();
            RefreshTrailLessonGuide();
        }

        void RefreshTrailLessonGuide()
        {
            if(trail==null || !trailLessonGuide || trailLessonGuide.parent!=page || trailLessonRoles.Length!=trail.Length)
                return;
            if(trailLessonAttempt!=null)
            {
                if(trailLessonAttemptCount!=trail.Count ||
                    trail.Held!=null && (trailLessonReturned || trailLessonAttemptStone!=trail.Held))
                    ClearTrailLessonAttempt();
                else if(!trailLessonAttemptAccepted && trail.Held==null)trailLessonReturned=true;
            }

            trailLessonProgress.text=trail.Count+" / "+trail.Length;
            for(int i=0;i<trail.Length;i++)
            {
                var role=trail.Chapter.RoleAt(i);
                var inlay=trailLessonRoles[i];
                bool placed=i<trail.Count,active=i==trail.Count && !trail.Finished;
                Color pigment=TrailPigments[(int)role];
                inlay.Role.color=active?LintelGold:placed?LintelJade:LintelFaded;
                inlay.Word.color=active || placed?LintelParchment:LintelFaded;
                inlay.Word.text=placed?trail.Selected[i].Han:InkTrailBook.RoleHan(role);
                inlay.Stone.color=active?Alpha(Color.Lerp(Hex("6D4C38"),pigment,.24f),.96f):
                    placed?Alpha(Color.Lerp(Hex("293F35"),pigment,.18f),.92f):Alpha(Hex("44423A"),.48f);
                inlay.Rule.color=active?LintelGold:placed?Alpha(LintelJade,.72f):Alpha(LintelGold,.19f);
                inlay.Progress.color=placed?LintelJade:active?LintelGold:Alpha(LintelGold,.20f);
                inlay.Placed.gameObject.SetActive(placed);
            }

            string clue=trail.Finished?trail.Sentence.Han:trail.StoryClue;
            trailLessonClue.font=trail.Finished?trailLessonChinese:trailLessonLatin;
            trailLessonClue.resizeTextMaxSize=trail.Finished?24:19;
            trailLessonClue.text=string.IsNullOrWhiteSpace(clue)?TrailRoleQuestion(trail.Role):clue;

            bool lin=MasterLinHintActive;
            if(lin || showHint)
                ShowTrailLessonFeedback(lin?"Master Lin":"Hint",TrailMentorHint(),LintelGold,returnable:trail.Held!=null);
            else if(trailLessonAttempt!=null && !state.HasEmber)
            {
                if(trailLessonAttemptAccepted)
                    ShowTrailLessonFeedback("Fits the scene",trailLessonAttempt,LintelJade);
                else ShowTrailLessonFeedback("Look again",trailLessonAttempt,LintelRetry,trailLessonAttemptStone,
                    returnable:trail.Held!=null);
            }
            else if(state.HasEmber && !state.Solved)
                ShowTrailLessonFeedback("Ember found","Follow the light to the lantern stand.",LintelGold);
            else if(trail.Finished)
                ShowTrailLessonFeedback("Your sentence",trail.Sentence.English,LintelJade);
            else if(trail.Held!=null)
                ShowTrailCarryAid();
            else
                trailLessonFeedback.gameObject.SetActive(false);
        }

        void ShowTrailCarryAid()
        {
            trailLessonFeedback.gameObject.SetActive(true);
            trailLessonFeedbackPaper.enabled=false;
            trailLessonStatusRule.enabled=false;
            trailLessonBadge.gameObject.SetActive(false);
            trailLessonGuess.gameObject.SetActive(false);
            trailLessonInstruction.gameObject.SetActive(false);
            trailLessonReturn.gameObject.SetActive(true);
        }

        void ShowTrailLessonFeedback(string status,string instruction,Color accent,InkTrailWord guess=null,bool returnable=false)
        {
            trailLessonFeedback.gameObject.SetActive(true);
            trailLessonFeedbackPaper.enabled=true;
            trailLessonStatusRule.enabled=true;
            trailLessonBadge.gameObject.SetActive(true);
            trailLessonInstruction.gameObject.SetActive(true);
            trailLessonStatus.text=status;
            trailLessonStatus.color=accent;
            trailLessonStatusRule.color=accent;
            trailLessonFeedbackPaper.color=Color.Lerp(Hex("202626"),accent,.09f);
            trailLessonBadgeFace.color=Color.Lerp(Hex("33312C"),accent,.20f);
            trailLessonGuess.gameObject.SetActive(guess!=null);
            if(guess!=null)trailLessonGuess.text=guess.Han+"  ("+guess.English+")";
            trailLessonReturn.gameObject.SetActive(returnable);

            float left=guess==null?157:390;
            float right=returnable?LessonGuideWidth-205:LessonGuideWidth-17;
            var description=trailLessonInstruction.rectTransform;
            description.anchoredPosition=new Vector2(left,0);
            description.sizeDelta=new Vector2(right-left,34);
            trailLessonInstruction.font=trailLessonLatin;
            foreach(char character in instruction)
                if(character is >= '\u3000' and <= '\u9FFF')
                {
                    trailLessonInstruction.font=trailLessonChinese;
                    break;
                }
            trailLessonInstruction.text=instruction;
        }

        static string TrailRoleLabel(InkTrailRole role)=>role switch {
            InkTrailRole.Action=>"Does what?",
            InkTrailRole.Object=>"What thing?",
            _=>InkTrailBook.RoleName(role)
        };

        static string TrailRoleQuestion(InkTrailRole role)=>role switch {
            InkTrailRole.Who=>"Who acts in this scene?",
            InkTrailRole.When=>"When does this happen?",
            InkTrailRole.Where=>"Where does it happen?",
            InkTrailRole.WithWhom=>"Who comes along?",
            InkTrailRole.How=>"How does the person do it?",
            InkTrailRole.Action=>"What does the person do?",
            _=>"What goes with the action?"
        };

        static string TrailRoleHint(InkTrailRole role)=>role switch {
            InkTrailRole.Who=>"Look for the person described in the clue.",
            InkTrailRole.When=>"Look for the time described in the clue.",
            InkTrailRole.Where=>"Look for the place described in the clue.",
            InkTrailRole.WithWhom=>"Choose the companion described beside the person.",
            InkTrailRole.How=>"Choose the word that describes how the action happens.",
            InkTrailRole.Action=>"Choose an action that matches what happens.",
            _=>"Think of what receives the action in this scene."
        };
    }

    internal sealed class InkTrailLessonLintel : MaskableGraphic
    {
        static readonly Color Timber=Hex("23292A"),DarkLip=Hex("161A1C"),Brass=Hex("A28360"),
            RimLight=Hex("DBB98B"),Grain=Hex("6A6554");

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var art=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            art.Fill("M 10 5 L 1358 5 L 1368 14 L 1368 60 L 1360 68 L 8 68 L 0 60 L 0 15 Z",
                Alpha(DarkLip,.74f));
            art.Shape("M 10 1 L 1358 1 L 1366 8 L 1366 57 L 1358 64 L 10 64 L 2 57 L 2 8 Z",
                Alpha(Timber,.97f),Alpha(Brass,.63f),1.1f);
            art.Stroke("M 10 5 L 284 5 Q 425 4 543 5 L 1357 5",Alpha(RimLight,.33f),.75f);
            art.Stroke("M 11 61 L 590 61 Q 767 60 897 61 L 1357 61",Alpha(Grain,.46f),1);
            art.Stroke("M 2 22 L 6 18 L 6 46 L 2 50",Alpha(RimLight,.46f),.83f);
            art.Stroke("M 1366 22 L 1362 18 L 1362 46 L 1366 50",Alpha(RimLight,.46f),.83f);
        }
    }
}
