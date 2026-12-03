using System;
using Jingyu;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const int AvatarColumns=3;
        static readonly Color GalleryPaper=Hex("F8E7C7"),
            GalleryGold=Hex("E6BA75"),GalleryMuted=Hex("BECDC4"),GalleryJade=Hex("8AB8A8");

        sealed class AvatarCard
        {
            internal Button Button;
            internal Image Rim,Underscore;
            internal RectTransform SelectionMark;
            internal Text Name;
        }

        int avatarIndex,avatarDraft,avatarOrientation;
        bool avatarWalking;
        RectTransform avatarChooser;
        AvatarCard[] avatarCards;
        Image[] avatarViewRules;
        Text[] avatarViewLabels;
        Text avatarName,avatarDescription,avatarWalkLabel;
        InkAvatarPreview avatarPreview;
        InkAvatarReveal avatarPreviewMotion;

        void LoadAvatarSelection()
        {
            avatarIndex=Mathf.Clamp(PlayerPrefs.GetInt(Pref+"avatar"),0,InkAvatars.Count-1);
        }

        void ChooseAvatar(Action start,Action back,bool editing=false)
        {
            ResetInput();
            DismissDialog();
            avatarDraft=avatarIndex;
            avatarOrientation=0;
            avatarWalking=false;
            avatarChooser=dialog=Box(page,"Companion chooser",0,0,W,H);
            dialogBack=back;

            var shade=Panel(dialog,"Lacquer surround",-360,-360,W+720,H+720,Hex("17252D"));
            shade.GetComponent<Image>().raycastTarget=true;
            Veil(dialog,0,0,W,H,Hex("202F35"),Hex("13232C"));
            var backdrop=Box(dialog,"Palace gallery backdrop",0,0,W,H).gameObject.AddComponent<InkAvatarGalleryBackdrop>();
            backdrop.raycastTarget=false;

            Type(dialog,editing?"Change companion":"Choose a companion",78,52,760,88,60,GalleryPaper,
                TextAnchor.MiddleLeft,true);

            avatarCards=new AvatarCard[InkAvatars.Count];
            for(int i=0;i<avatarCards.Length;i++)
                avatarCards[i]=MountAvatarCard(i);
            MountAvatarSpotlight();

            Action(dialog,"avatar_cancel","‹  Back",82,655,153,52,CloseDialog);
            Action(dialog,"avatar_confirm",editing?"Apply":"Continue  →",510,645,262,62,()=>
            {
                if(dialog!=avatarChooser)return;
                avatarIndex=avatarDraft;
                Store("avatar",avatarIndex);
                DismissDialog();
                ResetInput();
                start?.Invoke();
            },true);
            Type(dialog,"Arrows select · Tab moves between controls",82,723,674,28,17,GalleryMuted);

            RefreshAvatarChoice();
            avatarPreviewMotion.Reveal();
            avatarCards[avatarDraft].Button.Select();
        }

        AvatarCard MountAvatarCard(int index)
        {
            const float width=222,height=180;
            float x=82+index%AvatarColumns*235,y=170+index/AvatarColumns*195;
            var card=Panel(avatarChooser,"avatar_choice_"+index,x,y,width,height,Hex("25373C"),true);
            var well=Panel(card,"Painted backdrop",4,4,width-8,height-8,Hex("1D3035"),true);
            Veil(well,4,4,width-16,height-16,Alpha(Hex("385454"),.67f),Alpha(Hex("263A40"),.15f));
            var portrait=Box(well,"Companion portrait",32,7,150,128);
            InkArt.MountAvatarPreview(portrait,index,true);

            var selection=Box(card,"Chosen companion",width-37,13,22,22);
            Fill(selection,Hex("4F604C"),true);
            Icon(selection,"check",GalleryPaper,4,4,14);
            var underscore=Panel(well,"Caption rule",23,132,width-54,1,Alpha(GalleryJade,.33f));
            var name=Type(well,InkAvatars.Name(index),12,133,width-32,34,27,GalleryPaper,TextAnchor.MiddleCenter,true);

            return new AvatarCard {
                Button=Click(card,()=>ChooseAvatarDraft(index)),Rim=card.GetComponent<Image>(),
                Underscore=underscore.GetComponent<Image>(),SelectionMark=selection,Name=name
            };
        }

        void MountAvatarSpotlight()
        {
            const float width=493;
            var stage=Panel(avatarChooser,"Companion spotlight",861,121,width,593,Hex("46605D"),true);
            var lining=Panel(stage,"Spotlight lining",2,2,width-4,589,Hex("14252C"),true);
            var scene=Box(lining,"Painted court",8,8,473,332);
            var scenery=scene.gameObject.AddComponent<InkAvatarStageArt>();
            scenery.raycastTarget=false;

            var previewHost=Box(scene,"Companion preview",75,26,323,285);
            avatarPreview=InkArt.MountAvatarPreview(previewHost,avatarDraft,still);
            avatarPreviewMotion=InkAvatarReveal.Mount(previewHost,still);

            Panel(lining,"Spotlight rule",31,345,427,1,Alpha(GalleryGold,.46f));
            avatarName=Type(lining,"",32,357,427,62,48,GalleryPaper,TextAnchor.MiddleCenter,true);
            avatarDescription=Type(lining,"",35,421,421,59,20,GalleryMuted,TextAnchor.UpperCenter);
            avatarDescription.lineSpacing=.92f;
            avatarDescription.resizeTextForBestFit=true;
            avatarDescription.resizeTextMinSize=17;
            avatarDescription.resizeTextMaxSize=20;

            avatarViewRules=new Image[3];
            avatarViewLabels=new Text[3];
            string[] ids={"avatar_front","avatar_side","avatar_back"};
            string[] views={"Front","Side","Back"};
            for(int i=0;i<views.Length;i++)
            {
                int angle=i;
                var tab=Panel(lining,ids[i],31+i*88,507,84,45,Hex("263A3D"),true);
                avatarViewRules[i]=Panel(tab,"View indicator",9,42,66,2,GalleryGold).GetComponent<Image>();
                avatarViewLabels[i]=Type(tab,views[i],1,0,82,42,18,GalleryPaper,TextAnchor.MiddleCenter);
                Click(tab,()=>SetAvatarView(angle));
            }

            var walkPreview=Panel(lining,"avatar_walk",309,507,150,45,Hex("314442"),true);
            avatarWalkLabel=Type(walkPreview,"Preview walk",2,0,146,45,17,GalleryPaper,TextAnchor.MiddleCenter);
            var walkButton=Click(walkPreview,ToggleAvatarWalk);
            if(still)walkButton.gameObject.SetActive(false);
        }

        void ChooseAvatarDraft(int index)
        {
            if(index==avatarDraft)return;
            avatarDraft=index;
            avatarPreview.SetAvatar(index);
            RefreshAvatarChoice();
            avatarPreviewMotion.Reveal();
        }

        void SetAvatarView(int angle)
        {
            if(angle==avatarOrientation)return;
            avatarOrientation=angle;
            avatarPreview.SetView(angle);
            RefreshAvatarChoice();
            avatarPreviewMotion.Reveal();
        }

        void ToggleAvatarWalk()
        {
            avatarWalking=!avatarWalking;
            avatarPreview.SetWalking(avatarWalking);
            avatarWalkLabel.text=avatarWalking?"Pause walk":"Preview walk";
        }

        void RefreshAvatarChoice()
        {
            for(int i=0;i<avatarCards.Length;i++)
            {
                bool active=i==avatarDraft;
                var card=avatarCards[i];
                card.Rim.color=active?GalleryGold:Hex("395052");
                card.Underscore.color=active?GalleryGold:Alpha(GalleryJade,.28f);
                card.Name.color=active?GalleryPaper:GalleryMuted;
                card.SelectionMark.gameObject.SetActive(active);
            }

            avatarName.text=InkAvatars.Name(avatarDraft);
            avatarDescription.text=InkAvatars.Description(avatarDraft);
            for(int i=0;i<avatarViewRules.Length;i++)
            {
                bool active=i==avatarOrientation;
                avatarViewRules[i].enabled=active;
                avatarViewLabels[i].color=active?GalleryGold:GalleryMuted;
            }
        }

        bool HandleAvatarChoiceKeys(Keyboard keyboard)
        {
            if(!dialog || dialog!=avatarChooser || EventSystem.current==null)return false;
            int horizontal=(keyboard.rightArrowKey.wasPressedThisFrame?1:0)-
                (keyboard.leftArrowKey.wasPressedThisFrame?1:0);
            int vertical=(keyboard.downArrowKey.wasPressedThisFrame?1:0)-
                (keyboard.upArrowKey.wasPressedThisFrame?1:0);
            if(horizontal==0 && vertical==0)return false;

            var selected=EventSystem.current.currentSelectedGameObject;
            int focus=Array.FindIndex(avatarCards,card=>card.Button.gameObject==selected);
            if(focus<0)return false;
            int rows=(avatarCards.Length+AvatarColumns-1)/AvatarColumns;
            int col=Mathf.Clamp(focus%AvatarColumns+horizontal,0,AvatarColumns-1);
            int row=Mathf.Clamp(focus/AvatarColumns+vertical,0,rows-1);
            int next=Mathf.Min(row*AvatarColumns+col,avatarCards.Length-1);
            avatarCards[next].Button.Select();
            ChooseAvatarDraft(next);
            return true;
        }
    }

    internal sealed class InkAvatarReveal : MonoBehaviour
    {
        RectTransform target;
        CanvasGroup appearance;
        Vector2 rest;
        float started;
        bool still;

        internal static InkAvatarReveal Mount(RectTransform target,bool still)
        {
            var motion=target.gameObject.AddComponent<InkAvatarReveal>();
            motion.target=target;
            motion.appearance=target.gameObject.AddComponent<CanvasGroup>();
            motion.appearance.blocksRaycasts=false;
            motion.rest=target.anchoredPosition;
            motion.still=still;
            motion.enabled=false;
            return motion;
        }

        internal void Reveal()
        {
            if(still)return;
            started=Time.unscaledTime;
            appearance.alpha=.46f;
            target.anchoredPosition=rest+Vector2.down*6;
            enabled=true;
        }

        void Update()
        {
            float phase=Mathf.Clamp01((Time.unscaledTime-started)/.22f);
            float ease=1-(1-phase)*(1-phase)*(1-phase);
            appearance.alpha=Mathf.Lerp(.46f,1,ease);
            target.anchoredPosition=rest+Vector2.down*(1-ease)*6;
            if(phase>=1)enabled=false;
        }
    }

    internal sealed class InkAvatarGalleryBackdrop : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var art=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            art.Push(1170,370,1.3f,.92f);
            art.Glow(0,0,402,Alpha(Hex("72968C"),.19f));
            art.Pop();
            art.Fill("M 0 699 Q 175 659 317 697 Q 469 731 621 712 Q 789 682 948 717 Q 1214 774 1440 681 L 1440 810 L 0 810 Z",
                Alpha(Hex("0D2029"),.39f));
            art.Stroke("M 81 147 L 320 147 Q 434 146 526 147 L 780 147",Alpha(Hex("DFC18A"),.43f),1);
            art.Stroke("M 82 618 L 772 618",Alpha(Hex("B0C7BD"),.20f),1);
        }
    }

    internal sealed class InkAvatarStageArt : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var art=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,
                new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            art.Shape("M 9 325 L 9 121 Q 9 6 236 6 Q 464 6 464 121 L 464 325 Z",
                Hex("192F35"),Alpha(Hex("B9976B"),.61f),1.25f);
            art.Push(237,122,1,.82f);
            art.Glow(0,0,152,Alpha(Hex("9EBA8B"),.33f));
            art.Pop();
            art.Ellipse(236,120,67,67,Alpha(Hex("C5B98C"),.22f),54);
            art.Ellipse(236,120,59,59,Alpha(Hex("F5D99C"),.68f),54);
            art.Ellipse(235,120,55,55,Alpha(Hex("FFE6A5"),.42f),54);

            art.Fill("M 10 246 Q 69 230 117 204 Q 137 192 155 195 Q 205 180 234 217 Q 263 227 304 206 Q 344 185 360 200 Q 409 209 463 190 L 463 325 L 10 325 Z",
                Hex("29484A"));
            art.Fill("M 10 263 Q 85 231 111 245 Q 166 248 218 263 Q 280 269 330 242 Q 377 220 409 233 L 463 247 L 463 325 L 10 325 Z",
                Hex("234041"));
            art.Stroke("M 41 228 Q 98 211 140 207",Alpha(Hex("B3C5A4"),.34f),1.15f);
            art.Stroke("M 346 212 Q 391 211 430 206",Alpha(Hex("B3C5A4"),.34f),1.15f);
            art.Fill("M 113 279 L 235 260 L 359 279 L 359 290 L 236 312 L 113 290 Z",Hex("142D35"));
            art.Shape("M 113 279 L 235 259 L 359 279 L 236 301 Z",Hex("61796C"),Alpha(Hex("D0C296"),.71f),1);
            art.Stroke("M 124 285 L 236 305 L 347 285",Alpha(Hex("C0B48B"),.53f),1);
            art.Stroke("M 9 325 L 464 325",Alpha(Hex("C3A77F"),.41f),.95f);
        }
    }
}
