using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        readonly struct SentenceWord
        {
            public readonly string Han, Pinyin, Meaning;

            public SentenceWord(string han,string pinyin,string meaning)
            {
                Han=han;Pinyin=pinyin;Meaning=meaning;
            }
        }

        sealed class GardenSentence
        {
            public readonly char Plate;
            public readonly string Scene,ChineseScene,Key,English;
            public readonly SentenceWord Action,Object;

            public GardenSentence(char plate,string scene,string chineseScene,string key,SentenceWord action,SentenceWord thing,string english)
            {
                Plate=plate;Scene=scene;ChineseScene=chineseScene;Key=key;
                Action=action;Object=thing;English=english;
            }
        }

        static readonly SentenceWord TravelerWord=new("小旅人","xiǎo lǚrén","little traveler");
        static readonly SentenceWord BirdWord=new("小鸟","xiǎo niǎo","little bird");
        static readonly SentenceWord StoneWord=new("石头","shítou","stone");
        static readonly SentenceWord OpenWord=new("打开","dǎkāi","open");
        static readonly SentenceWord LightWord=new("点亮","diǎnliàng","light");
        static readonly SentenceWord BuildWord=new("造了","zào le","built");
        static readonly SentenceWord BlockWord=new("挡住了","dǎngzhù le","blocked");
        static readonly SentenceWord RoundWord=new("圆门","yuán mén","round gate");
        static readonly SentenceWord SquareWord=new("方门","fāng mén","square gate");
        static readonly SentenceWord LanternWord=new("灯笼","dēnglong","lantern");
        static readonly SentenceWord BridgeWord=new("一座桥","yí zuò qiáo","a bridge");
        static readonly SentenceWord WindWord=new("风","fēng","wind");

        static readonly GardenSentence[] GardenSentences={
            new('D',"You opened the round gate.","圆门开了。","round",OpenWord,RoundWord,
                "The little traveler opens the round gate."),
            new('E',"You opened the square gate.","方门开了。","square",OpenWord,SquareWord,
                "The little traveler opens the square gate."),
            new('L',"You lit the lantern.","灯笼亮了。","lantern",LightWord,LanternWord,
                "The little traveler lights the lantern."),
            new('B',"You made a bridge across the water.","水上有桥了。","bridge",BuildWord,BridgeWord,
                "The little traveler built a bridge."),
            new('W',"You stopped the wind along the path.","路上的风停了。","wind",BlockWord,WindWord,
                "The little traveler blocked the wind.")
        };
        static readonly string[] RoleHan={"谁","做什么","什么"};
        static readonly string[] RoleEnglish={"Who","Action","Object"};
        static readonly string[] RoleQuestion={"谁做的？","做了什么？","什么变了？"};
        static readonly string[] RolePrompt={"Who did it?","What did they do?","What changed?"};
        static readonly Color[] RoleInk={Hex("3B5962"),Hex("874D38"),Hex("42685F")};
        static readonly Color SentencePaper=Hex("FAEED6"),SentenceRule=Hex("B7A183"),SentenceMuted=Hex("5F5B4C");
        readonly List<GardenSentence> learningSeen=new();
        readonly HashSet<char> learningDone=new();
        readonly Dictionary<char,AudioClip> learningClips=new();
        RectTransform learningChip,learningChipDone;
        Text learningChipText;
        int learningDiscoveries=-1;

        void LearningReset()
        {
            learningSeen.Clear();
            learningDone.Clear();
        }

        void DrawLearningChip()
        {
            learningChip=Panel(page,"Sentence practice",1055,27,257,62,Alpha(Night,.94f),true);
            Panel(learningChip,"Sentence edge",0,59,257,2,Hex("94734E"));
            Icon(learningChip,"duo",Gold,14,16,24);
            Type(learningChip,"Build a sentence",47,6,195,27,20,Pale);
            // The first glyph selects the mixed Han font even when the line is replaced later.
            learningChipText=Type(learningChip,"开门",47,33,195,21,15,Gold);
            learningChipDone=Box(learningChip,"Sentence practiced",223,33,19,19);
            Icon(learningChipDone,"check",Gold,0,0,19);
            Click(learningChip,()=>OpenLearning(false));
            RefreshLearning();
        }

        void RefreshLearning()
        {
            if(state==null)return;
            if(learningDiscoveries<0)learningDiscoveries=PlayerPrefs.GetInt(Pref+"sentenceDiscoveries")&31;
            int discovered=learningDiscoveries;
            for(int i=0;i<GardenSentences.Length;i++)
            {
                var lesson=GardenSentences[i];
                if(!state.Active(lesson.Plate))continue;
                discovered|=1<<i;
                if(!learningSeen.Contains(lesson))learningSeen.Add(lesson);
            }
            if(discovered!=learningDiscoveries)
            {
                learningDiscoveries=discovered;
                Store("sentenceDiscoveries",learningDiscoveries);
            }
            if(!learningChip || learningChip.parent!=page)return;
            var available=RecentSentence();
            learningChip.gameObject.SetActive(available!=null && !state.Solved);
            if(available==null)return;
            char verb=InkLevel.Expected(available.Plate);
            learningChipText.text=InkLevel.Han(verb)+"  ·  "+InkLevel.Han(available.Plate);
            learningChipDone.gameObject.SetActive(learningDone.Contains(available.Plate));
        }

        GardenSentence RecentSentence()
        {
            GardenSentence fallback=null;
            for(int i=learningSeen.Count-1;i>=0;i--)
            {
                var lesson=learningSeen[i];
                if(!state.Active(lesson.Plate))continue;
                fallback??=lesson;
                if(!learningDone.Contains(lesson.Plate))return lesson;
            }
            return fallback;
        }

        void Learning()=>OpenLearning(true);

        void OpenLearning(bool paused)
        {
            RefreshLearning();
            var lesson=RecentSentence();
            if(lesson!=null && !paused)
            {
                ShowGardenSentence(lesson,null);
                return;
            }
            var card=Modal("Mandarin practice",615,paused?(System.Action)Settings:null);
            Type(card,"Choose a garden moment you’ve discovered.",40,91,560,39,22,SentenceMuted);
            int row=0;
            for(int i=0;i<GardenSentences.Length;i++)
            {
                if((learningDiscoveries&(1<<i))==0)continue;
                var item=GardenSentences[i];
                var entry=Panel(card,"sentence_"+item.Key,39,140+row*73,568,62,SentencePaper,true);
                Panel(entry,"Sentence index rule",0,59,568,2,SentenceRule);
                Type(entry,item.ChineseScene,16,5,500,29,25,Ink);
                Type(entry,item.Scene,17,34,495,22,17,SentenceMuted);
                if(learningDone.Contains(item.Plate))Icon(entry,"check",RoleInk[2],519,19,21);
                else Icon(entry,"forward",RoleInk[2],519,19,21);
                var button=Click(entry,()=>ShowGardenSentence(item,()=>OpenLearning(paused)));
                if(row++==0)button.Select();
            }
            if(row==0)
            {
                Type(card,"Your first sentence will appear here when a gate, lamp, bridge or wind marker changes.",40,171,548,86,24,Ink);
            }
            var back=Action(card,"sentence_back",paused?"Back to pause":"Back to the garden",39,547,267,50,
                CloseDialog,row==0,true);
            if(row==0)back.Select();
        }

        void ShowGardenSentence(GardenSentence lesson,System.Action back)
        {
            var card=Modal("Build a sentence",638,back);
            Type(card,lesson.ChineseScene,39,88,568,32,28,Ink,TextAnchor.MiddleLeft);
            Type(card,lesson.Scene,40,120,568,24,18,SentenceMuted);
            var task=Box(card,"Sentence task",0,155,646,455);
            DrawSentenceStep(task,lesson,0);
        }

        void DrawSentenceStep(RectTransform task,GardenSentence lesson,int step)
        {
            Clear(task);
            SentenceWord[] wanted={TravelerWord,lesson.Action,lesson.Object};
            for(int slot=0;slot<3;slot++)
            {
                var tile=Panel(task,"Sentence role "+RoleEnglish[slot],39+slot*193,3,179,93,
                    slot<step?SentencePaper:Hex("E1D2B5"),true);
                Panel(tile,"Role rule",0,90,179,2,RoleInk[slot]);
                Type(tile,RoleHan[slot]+"  ·  "+RoleEnglish[slot],9,5,161,22,17,RoleInk[slot],TextAnchor.MiddleCenter);
                if(slot<step)
                {
                    Type(tile,wanted[slot].Han,8,26,163,40,29,Ink,TextAnchor.MiddleCenter);
                    Type(tile,wanted[slot].Pinyin,7,67,165,18,16,SentenceMuted,TextAnchor.MiddleCenter);
                }
                else
                {
                    Type(tile,slot==step?"…":"·",9,23,161,56,35,RoleInk[slot],TextAnchor.MiddleCenter);
                }
            }

            if(step==3)
            {
                learningDone.Add(lesson.Plate);
                RefreshLearning();
                ShowFinishedSentence(task,lesson,wanted);
                return;
            }

            Type(task,RoleQuestion[step],39,118,568,40,31,Ink);
            Type(task,RolePrompt[step],40,157,565,24,18,SentenceMuted);
            var response=Type(task,"Tap the word that fits this scene.",41,320,565,48,20,SentenceMuted);
            var options=SentenceChoices(lesson,step);
            int start=((int)lesson.Plate+2*step)%3;
            for(int col=0;col<3;col++)
            {
                var option=options[(col+start)%options.Length];
                var tile=Panel(task,"Choose "+option.Han,39+col*193,194,179,109,SentencePaper,true);
                Panel(tile,"Choice rule",0,106,179,2,SentenceRule);
                Type(tile,option.Han,6,gloss?7:13,167,42,29,Ink,TextAnchor.MiddleCenter);
                Type(tile,option.Pinyin,6,gloss?50:60,167,21,17,SentenceMuted,TextAnchor.MiddleCenter);
                if(gloss)Type(tile,option.Meaning,5,76,169,22,16,RoleInk[step],TextAnchor.MiddleCenter);
                var button=Click(tile,()=>{
                    if(option.Han==wanted[step].Han)DrawSentenceStep(task,lesson,step+1);
                    else response.text=step switch {
                        0=>"Look for the traveler who moved the word stone.",
                        1=>"Think about what changed in the garden. Try another action.",
                        _=>"Look back at the garden scene above. Which thing changed?"
                    };
                });
                if(col==0)button.Select();
            }
            Action(task,"sentence_leave","Back",39,398,166,45,CloseDialog,false,true);
        }

        static SentenceWord[] SentenceChoices(GardenSentence lesson,int step)
        {
            if(step==0)return new[]{TravelerWord,BirdWord,StoneWord};
            if(step==1)return new[]{lesson.Action,lesson.Plate is 'D' or 'E'?LightWord:OpenWord,
                lesson.Plate=='B'?BlockWord:BuildWord};
            return lesson.Plate switch {
                'D'=>new[]{RoundWord,SquareWord,LanternWord},
                'E'=>new[]{SquareWord,RoundWord,BridgeWord},
                'L'=>new[]{LanternWord,WindWord,RoundWord},
                'B'=>new[]{BridgeWord,RoundWord,LanternWord},
                _=>new[]{WindWord,LanternWord,BridgeWord}
            };
        }

        void ShowFinishedSentence(RectTransform task,GardenSentence lesson,SentenceWord[] words)
        {
            var example=Panel(task,"Completed Mandarin sentence",39,122,565,203,SentencePaper,true);
            Panel(example,"Gold rule",0,0,565,2,Hex("B28A53"));
            Type(example,words[0].Han+words[1].Han+words[2].Han+"。",13,18,539,69,39,Ink,TextAnchor.MiddleCenter);
            Type(example,words[0].Pinyin+"  "+words[1].Pinyin+"  "+words[2].Pinyin,
                17,88,531,37,22,RoleInk[1],TextAnchor.MiddleCenter);
            Type(example,lesson.English,18,133,529,51,22,SentenceMuted,TextAnchor.MiddleCenter);
            var audioStatus=Type(task,"",42,334,560,39,18,SentenceMuted);
            if(SentenceAudioAvailable(lesson))
                Action(task,"sentence_listen","Listen in Mandarin",39,385,230,54,
                    ()=>PlayGardenSentence(lesson,audioStatus),false,true);
            Action(task,"sentence_practice","Practice again",282,385,145,54,()=>{
                var previous=dialog.GetComponent<AudioSource>();
                if(previous)previous.Stop();
                DrawSentenceStep(task,lesson,0);
            },false,true);
            Action(task,"sentence_continue","Continue",444,385,159,54,CloseDialog,true,true).Select();
        }

        static string SentenceAudioPath(GardenSentence lesson)=>
            Path.Combine(Application.streamingAssetsPath,"InkEmberLearning",lesson.Key+".wav");

        bool SentenceAudioAvailable(GardenSentence lesson)=>
            learningClips.ContainsKey(lesson.Plate) || File.Exists(SentenceAudioPath(lesson));

        void PlayGardenSentence(GardenSentence lesson,Text status)
        {
            // The garden is silent until the player chooses this button. Closing the sheet stops its source.
            if(!dialog)return;
            if(!learningClips.TryGetValue(lesson.Plate,out var clip))
            {
                clip=ReadLearningClip(SentenceAudioPath(lesson),lesson.Key);
                if(clip)learningClips.Add(lesson.Plate,clip);
            }
            if(!clip)
            {
                status.text="This recording is unavailable. You can still read the sentence and pinyin.";
                return;
            }
            if(!FindAnyObjectByType<AudioListener>())gameObject.AddComponent<AudioListener>();
            var source=dialog.GetComponent<AudioSource>();
            if(!source)
            {
                source=dialog.gameObject.AddComponent<AudioSource>();
                source.playOnAwake=false;
                source.spatialBlend=0;
                source.volume=.75f;
            }
            source.clip=clip;
            source.Play();
            status.text="";
        }

        static AudioClip ReadLearningClip(string file,string key)
        {
            try
            {
                using var reader=new BinaryReader(File.OpenRead(file));
                if(reader.ReadUInt32()!=0x46464952)return null;
                reader.ReadUInt32();
                if(reader.ReadUInt32()!=0x45564157)return null;
                int rate=0;
                for(var stream=reader.BaseStream;stream.Position+8<=stream.Length;)
                {
                    uint kind=reader.ReadUInt32();
                    int count=reader.ReadInt32();
                    long end=stream.Position+count;
                    if(count<0 || end>stream.Length)return null;
                    if(kind==0x20746d66 && count>=16)
                    {
                        if(reader.ReadUInt16()!=1 || reader.ReadUInt16()!=1)return null;
                        rate=reader.ReadInt32();
                        reader.ReadUInt32();
                        reader.ReadUInt16();
                        if(reader.ReadUInt16()!=16 || rate<12000 || rate>48000)return null;
                    }
                    else if(kind==0x61746164 && rate>0 && count>0 && count<=rate*2*10 && (count&1)==0)
                    {
                        var data=new float[count/2];
                        for(int i=0;i<data.Length;i++)data[i]=reader.ReadInt16()/32768f;
                        var clip=AudioClip.Create("Mandarin sentence "+key,data.Length,1,rate,false);
                        clip.SetData(data,0);
                        return clip;
                    }
                    stream.Position=end+(count&1);
                }
            }
            catch(IOException) {}
            catch(UnauthorizedAccessException) {}
            return null;
        }
    }
}
