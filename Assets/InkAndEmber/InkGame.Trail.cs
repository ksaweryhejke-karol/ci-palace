using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        const int TrailDrop=-2;
        InkTrailRun trail;
        int trailProgress,trailChoice=-1,trailChoiceCount;
        bool trailVoice=true,trailDropAfterPickup,trailVisitRecorded;
        string trailMessage="";
        readonly Queue<(string pack,string key)> trailSpeechQueue=new();
        readonly Dictionary<string,AudioClip> trailRecordings=new();
        AudioSource trailSpeaker;
        AudioClip trailPickupSound,trailSetSound;
        float nextTrailVoiceAt;

        void StartTrail(int index)=>StartTrailVisit(index,PlayerPrefs.GetInt(Pref+"trailVisit."+index));

        void StartTrailVisit(int index,int visit)
        {
            StopTrailSpeech();
            level=index;
            trail=new InkTrailRun(InkTrailMaps.All[index],Mathf.Max(0,visit));
            state=new InkState(trail.Chapter.Level,trail);
            trailVisitRecorded=false;
            finished=false;
            playing=true;
            showHint=false;
            trailMessage="";
            lastDirection=Vector2Int.zero;
            followBearing=-1;
            manualFollowUntil=-10;
            LearningReset();
            chapterSince=Time.unscaledTime;
            DrawLevel();
        }

        void RestartGarden()
        {
            if(trail!=null)StartTrailVisit(level,trail.Visit);
            else StartLevel(level);
        }

        void TrailLessons()
        {
            var sheet=Modal("Sentence trail",686,playing?(System.Action)Settings:null);
            Type(sheet,"Build a little more of the sentence in each garden.",39,90,570,35,20,Ink);
            for(int i=0;i<InkTrailMaps.All.Length;i++)
            {
                var chapter=InkTrailMaps.All[i];
                int index=i;
                int y=140+i*79;
                bool available=i<=trailProgress;
                var row=Panel(sheet,"trail_lesson_"+i,39,y,568,66,available?Hex("FAEDD2"):Hex("E1D2B9"),true);
                Type(row,chapter.Level.Name,14,4,383,35,25,Ink,TextAnchor.MiddleLeft,true);
                Type(row,chapter.Lesson.Name,15,37,390,21,17,Hex("55594F"));
                Type(row,chapter.Lanes.Length+" pieces",425,16,115,31,18,Hex("55594F"),TextAnchor.MiddleRight);
                if(!available)Icon(row,"lock",Hex("7D6E58"),541,23,14);
                var button=Click(row,()=>ChooseAvatar(()=>StartTrail(index),TrailLessons));
                button.interactable=available;
                if(i==trailProgress)button.Select();
            }
        }

        int TrailGuide()
        {
            if(state.Solved)return -1;
            if(state.HasEmber)return state.Level.Exit;
            if(trail.Finished)return state.Level.Ember;
            if(trail.Held!=null)return trail.Slot;
            int center=trail.Tile(0);
            for(int i=1;i<trail.Options.Length;i++)
                if(GridDistance(trail.Tile(i),state.Player)<GridDistance(center,state.Player))center=trail.Tile(i);
            if(trailCourtyards.At(center)==lastCourtyardRegion)
            {
                if(followCamera==null)return -1;
                for(int i=0;i<trail.Options.Length;i++)
                    if(followCamera.PropVisible(trail.Tile(i)))return -1;
                return center;
            }
            if(state.Level.Mirrors.Length==2 && view.IsUpperTerrace(center)!=view.IsUpperTerrace(state.Player))
                foreach(int tile in state.Level.Mirrors)
                    if(view.IsUpperTerrace(tile)==view.IsUpperTerrace(state.Player))return tile;
            foreach(var move in moves)
            {
                int approach=state.Level.Next(center,move);
                if(state.Obstacle(approach)==null)return approach;
            }
            return center;
        }

        void TrailPick(int option)
        {
            if(!CanAct() || trail==null || trail.Finished || option<0 ||
                option>=trail.Options.Length || trail.HeldChoice==option)return;
            if(state.StandingOnTrailStoneBed)
            {
                SetTrailMessage("Step off the stone’s bed before picking up another word.");
                return;
            }
            ApproachTrailTile(trail.Tile(option),option);
        }

        void TrailPlace()
        {
            if(!CanAct() || trail==null || trail.Finished)return;
            if(trailChoice>=0 && trailChoiceCount==trail.Count)
            {
                trailDropAfterPickup=true;
                return;
            }
            if(trail.Held==null)
            {
                SetTrailMessage("Pick up a word stone first, then bring it to the glowing socket.");
                return;
            }
            ApproachTrailTile(trail.Slot,TrailDrop);
        }

        void ApproachTrailTile(int tile,int action)
        {
            ResetInput();
            if(!state.FindApproach(tile,walkMoves,walk))
            {
                SetTrailMessage("Walk around the stones to reach the next word or socket.");
                return;
            }
            trailChoice=action;
            trailChoiceCount=trail.Count;
            actors.RefreshWalkTrail();
        }

        void UseTrailHands()
        {
            if(TryMasterLinHint())return;
            if(trail.Finished)return;
            if(trail.Held!=null)
            {
                if(state.WithinReach(trail.Slot))FinishTrailPlace();
                else SetTrailMessage("Walk up to the glowing socket and press Space.");
                return;
            }
            int nearest=-1,distance=2;
            for(int i=0;i<trail.Options.Length;i++)
            {
                int gap=GridDistance(trail.Tile(i),state.Player);
                if(gap>=distance)continue;
                nearest=i;
                distance=gap;
            }
            if(nearest>=0)FinishTrailPick(nearest);
            else SetTrailMessage("Walk up to a word and press Space, or click a word to walk to it.");
        }

        void ReturnTrailStone()
        {
            if(state.StandingOnTrailStoneBed)
            {
                SetTrailMessage("Step off the stone’s bed to put it back.");
                return;
            }
            if(!state.ReturnTrailWord())return;
            trailMessage="Choose another stone from this group.";
            DrawWorldFeedback();
        }

        bool CompleteQueuedTrailAction()
        {
            int option=trailChoice;
            bool approachSocket=trailDropAfterPickup;
            trailChoice=-1;
            trailDropAfterPickup=false;
            if(option==-1 || trail==null || trailChoiceCount!=trail.Count)return false;
            if(option==TrailDrop)FinishTrailPlace();
            else
            {
                FinishTrailPick(option);
                if(approachSocket && trail.HeldChoice==option)TrailPlace();
            }
            return true;
        }

        void FinishTrailPick(int option)
        {
            if(!state.LiftTrailWord(option))return;
            PlayTrailTouch(false);
            QueueTrailSpeech("words",trail.Held.Key);
            nextMove=Time.unscaledTime+(still?.08f:.19f);
            trailMessage="";
            DrawWorldFeedback();
        }

        void FinishTrailPlace()
        {
            if(trail.Held==null || !state.WithinReach(trail.Slot))return;
            int before=trail.Count;
            string reason=trail.StoryReason;
            actors.CaptureStep();
            if(!state.PlaceTrailWord())
            {
                nextMove=Time.unscaledTime+.20f;
                NoteTrailLessonAttempt(trail.StoryRetry,false);
                trailMessage="";
                RefreshTrailVisuals();
                return;
            }
            NoteTrailLessonAttempt(reason,true);
            PlayTrailTouch(true);
            nextMove=Time.unscaledTime+actors.Step(Vector2Int.zero,true,-1);
            blockedIntent=Vector2Int.zero;
            string change=trail.ChangeMessage(before);
            if(trail.Finished)
            {
                QueueTrailSpeech("sentences",trail.Sentence.Key);
                trailMessage=string.IsNullOrEmpty(change)?"The whole sentence lit the ember.":change;
            }
            else trailMessage=change;
            DrawWorldFeedback();
        }

        void SetTrailMessage(string message)
        {
            trailMessage=message;
            RefreshTrailVisuals();
            RefreshTrailLessonGuide();
        }

        void QueueTrailSpeech(string pack,string key,bool replay=false)
        {
            if(trailVoice || replay)trailSpeechQueue.Enqueue((pack,key));
        }

        void UpdateTrailSpeech()
        {
            if(trail==null || Time.unscaledTime<nextTrailVoiceAt ||
                !trailSpeechQueue.TryDequeue(out var cue))return;
            string relative=cue.pack+"/"+cue.key;
            if(!trailRecordings.TryGetValue(relative,out var clip))
            {
                string file=Path.Combine(Application.streamingAssetsPath,"InkEmberTrail",cue.pack,cue.key+".wav");
                clip=ReadLearningClip(file,cue.key);
                if(!clip)return;
                trailRecordings.Add(relative,clip);
            }
            var speaker=TrailSpeaker();
            speaker.clip=clip;
            speaker.Play();
            nextTrailVoiceAt=Time.unscaledTime+clip.length+.11f;
        }

        AudioSource TrailSpeaker()
        {
            if(trailSpeaker)return trailSpeaker;
            if(!FindAnyObjectByType<AudioListener>())gameObject.AddComponent<AudioListener>();
            trailSpeaker=gameObject.AddComponent<AudioSource>();
            trailSpeaker.playOnAwake=false;
            trailSpeaker.spatialBlend=0;
            trailSpeaker.volume=.88f;
            return trailSpeaker;
        }

        void PlayTrailTouch(bool placing)
        {
            if(!trailVoice)return;
            ref AudioClip sound=ref (placing?ref trailSetSound:ref trailPickupSound);
            if(!sound)
            {
                const int rate=24000;
                var samples=new float[rate/9];
                float tone=placing?367:548, overtone=placing?619:907;
                for(int i=0;i<samples.Length;i++)
                {
                    float time=(float)i/rate;
                    float bell=Mathf.Sin(2*Mathf.PI*tone*time)+.28f*Mathf.Sin(2*Mathf.PI*overtone*time);
                    float envelope=Mathf.Sin(Mathf.Clamp01(time/.004f)*Mathf.PI*.5f)*
                        Mathf.Exp(-48*time)*(1-(float)i/samples.Length);
                    samples[i]=.30f*bell*envelope;
                }
                sound=AudioClip.Create(placing?"Stone settles":"Stone pickup",samples.Length,1,rate,false);
                sound.SetData(samples,0);
            }
            TrailSpeaker().PlayOneShot(sound,.32f);
        }

        void ListenToTrailClue(int option)
        {
            if(!CanAct() || trail==null || trail.Finished || option<0 ||
                option>=trail.Options.Length || trail.HeldChoice==option)return;
            InkTrailWord word=trail.Options[option];
            QueueTrailSpeech("words",word.Key,true);
            SetTrailMessage(word.Han+"  ·  "+word.Pinyin+"  ·  "+word.English);
        }

        void StopTrailSpeech()
        {
            trailSpeechQueue.Clear();
            if(trailSpeaker)trailSpeaker.Stop();
            nextTrailVoiceAt=0;
        }

        void RepeatTrailSentence()
        {
            if(trail?.Sentence==null)return;
            StopTrailSpeech();
            QueueTrailSpeech("sentences",trail.Sentence.Key,true);
        }

        void ToggleTrailVoice()
        {
            trailVoice=!trailVoice;
            Store("trailVoice",trailVoice?1:0);
            if(!trailVoice)StopTrailSpeech();
            Settings();
            dialog.Find("Paper/trail_voice")?.GetComponent<Button>().Select();
        }

        void CompleteTrail()
        {
            finished=true;
            trailProgress=Mathf.Max(trailProgress,Mathf.Min(InkTrailMaps.All.Length-1,level+1));
            Store("trailUnlocked",trailProgress);
            Store("trailSolved",PlayerPrefs.GetInt(Pref+"trailSolved")|1<<level);
            if(!trailVisitRecorded)
            {
                string key="trailVisit."+level;
                if(PlayerPrefs.GetInt(Pref+key)==trail.Visit)Store(key,trail.Visit==int.MaxValue?0:trail.Visit+1);
                trailVisitRecorded=true;
            }
            ShowTrailResult();
        }

        void ShowTrailResult()
        {
            menu.gameObject.SetActive(false);
            RefreshTrailVisuals();
            bool more=level<InkTrailMaps.All.Length-1;
            var sheet=Modal(more?"Sentence carried":"The trail is complete",450);
            Type(sheet,trail.Sentence.Han,39,112,567,97,36,Ink,TextAnchor.MiddleCenter);
            Type(sheet,trail.Sentence.English,42,208,561,64,21,Hex("55594F"),TextAnchor.MiddleCenter);
            Action(sheet,"trail_result_replay","Listen again",42,281,258,54,RepeatTrailSentence,false,true);
            Action(sheet,"takeback","Undo · Z",335,281,269,54,Undo,false,true);
            Action(sheet,"next",more?"Next lesson   →":"Back to title",42,352,562,55,
                ()=>{if(more)StartTrail(level+1);else Cover();},true,true).Select();
        }
    }
}
