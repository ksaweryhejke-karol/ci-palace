using System;
using System.Collections.Generic;
using System.Linq;

namespace InkEmber
{
    internal sealed class InkTrailChapter
    {
        internal readonly InkTrailLesson Lesson;
        internal readonly InkLevel Level;
        internal readonly int Theme;
        internal readonly int[] Lanes,Slots;
        internal readonly int[] Choices=new int[9];
        internal readonly (char mechanism,int words,string effect)[] Locks;

        internal InkTrailChapter(InkTrailLesson lesson,string name,int theme,int[] lanes,
            (char,int,string)[] locks,params string[] layout)
        {
            Lesson=lesson;
            Theme=theme;
            Lanes=lanes;
            Slots=new int[lanes.Length];
            Locks=locks;
            Array.Fill(Slots,-1);
            Array.Fill(Choices,-1);
            var rows=new string[layout.Length];
            for(int y=0;y<layout.Length;y++)
            {
                if(layout[y].Length!=layout[0].Length)
                    throw new ArgumentException(name+" has an uneven row.");
                char[] row=layout[y].ToCharArray();
                for(int x=0;x<row.Length;x++)
                {
                    char cell=row[x];
                    int tile=y*row.Length+x;
                    if(cell>='1' && cell<='9')
                    {
                        int choice=cell-'1';
                        if(Choices[choice]>=0)throw new ArgumentException(name+" repeats a word tile.");
                        Choices[choice]=tile;
                        row[x]='.';
                    }
                    else if(cell>='a' && cell<='g')
                    {
                        int slot=cell-'a';
                        if(slot>=Slots.Length || Slots[slot]>=0)
                            throw new ArgumentException(name+" needs one socket per role.");
                        Slots[slot]=tile;
                        row[x]='.';
                    }
                }
                rows[y]=new string(row);
            }
            if(lanes.Length!=lesson.Sentences[0].Words.Length || Slots.Any(tile=>tile<0) ||
                lanes.Any(lane=>lane<0 || lane>2 || Choices[lane*3]<0 || Choices[lane*3+1]<0 || Choices[lane*3+2]<0))
                throw new ArgumentException(name+" needs three word tiles for every reading area.");
            Level=new InkLevel(name,lesson.Prompt,"Read the role in the glowing socket. The nearby pictures explain each word.",rows);
            foreach(int slot in Slots)
            foreach(int anchor in Choices)
                if(anchor>=0 && Math.Abs(slot%Level.Width-anchor%Level.Width)+
                    Math.Abs(slot/Level.Width-anchor/Level.Width)<=1)
                    throw new ArgumentException(name+" needs a clear tile between each socket and stone bed.");
        }

        internal InkTrailRole RoleAt(int index)=>Lesson.Sentences[0].Words[index].Role;
    }

    internal sealed class InkTrailRun
    {
        internal readonly InkTrailChapter Chapter;
        readonly InkTrailSentence story;
        internal readonly int Visit;
        internal InkTrailWord[] Selected {get; private set;}=Array.Empty<InkTrailWord>();
        internal InkTrailWord[] Options {get; private set;}=Array.Empty<InkTrailWord>();
        internal int Count=>Selected.Length;
        internal int Length=>Chapter.Lanes.Length;
        internal bool Finished=>Count==Length;
        internal InkTrailSentence Sentence=>Finished?story:null;
        internal string StoryClue=>Finished?"":InkTrailStory.Evidence(story,Count).clue;
        internal string StoryReason=>Finished?"":InkTrailStory.Evidence(story,Count).reason;
        internal string StoryNudge=>Finished?"":InkTrailStory.Nudge(story.Words[Count].Key);
        internal string StoryRetry=>Finished?"":InkTrailStory.Retry(story.Words[Count].Key);
        internal int HeldChoice {get; private set;}=-1;
        internal InkTrailWord Held=>HeldChoice<0?null:Options[HeldChoice];
        internal InkTrailRole Role=>Chapter.RoleAt(Math.Min(Count,Length-1));
        internal int Slot=>Finished?-1:Chapter.Slots[Count];

        internal InkTrailRun(InkTrailChapter chapter):this(chapter,0) {}

        internal InkTrailRun(InkTrailChapter chapter,int visit)
        {
            Chapter=chapter;
            Visit=visit;
            story=InkTrailStory.Sentence(chapter,visit);
            Refresh();
        }

        internal int Tile(int option)=>Chapter.Choices[Chapter.Lanes[Math.Min(Count,Length-1)]*3+option];

        internal int RestingChoiceAt(int tile)
        {
            for(int i=0;i<Options.Length;i++)
                if(i!=HeldChoice && Tile(i)==tile)return i;
            return -1;
        }

        internal bool Open(char mechanism)
        {
            foreach(var entry in Chapter.Locks)
                if(entry.mechanism==mechanism)return Count>=entry.words;
            return false;
        }

        internal string LockHint(char mechanism)
        {
            foreach(var entry in Chapter.Locks)
                if(entry.mechanism==mechanism)
                    return entry.words==Length?"Finish the sentence to open this passage.":
                        $"Connect {entry.words} pieces of the sentence to open this passage.";
            return "Follow the next word stones.";
        }

        internal string ChangeMessage(int previous)
        {
            foreach(var entry in Chapter.Locks)
                if(previous<entry.words && Count>=entry.words)return entry.effect;
            return "";
        }

        internal bool Accepts(InkTrailWord word)
            =>!Finished && word!=null && word.Key==story.Words[Count].Key;

        internal void Hold(int choice)=>HeldChoice=choice;

        internal void SelectHeld()
        {
            var next=new InkTrailWord[Count+1];
            Array.Copy(Selected,next,Count);
            next[Count]=Held;
            Restore(next,-1);
        }

        internal void Restore(InkTrailWord[] words,int held)
        {
            if(!ReferenceEquals(Selected,words))
            {
                Selected=words;
                Refresh();
            }
            HeldChoice=held;
        }

        void Refresh()
        {
            if(Finished)
            {
                Options=Array.Empty<InkTrailWord>();
                return;
            }

            var options=new List<InkTrailWord>(3);
            AddOption(options,story.Words[Count]);
            // Share the role and socket color so only the meaning settles the choice.
            foreach(var sentence in Chapter.Lesson.Sentences)
                AddOption(options,sentence.Words[Count]);
            foreach(var word in Chapter.Lesson.Distractors)
                if(word.Role==Role)AddOption(options,word);
            if(options.Count!=3)throw new InvalidOperationException(Chapter.Level.Name+" needs three different choices.");
            int shift=(Count*2+Length+Selected.Sum(word=>word.Key[0]))%options.Count;
            Options=new[]{options[shift],options[(shift+1)%3],options[(shift+2)%3]};
        }

        static void AddOption(List<InkTrailWord> options,InkTrailWord word)
        {
            if(options.Count<3 && !options.Any(other=>other.Key==word.Key || other.Han==word.Han))options.Add(word);
        }
    }

    internal static class InkTrailMaps
    {
        internal static readonly InkTrailChapter[] All=Build();

        static string[] MirrorCourts()
        {
            string[] west={
                "________________","________________","________________","_##############_",
                "##.1...#...4#.##","#......#....#..#","#.@..ab+cd..:.O#","#..2...#....#..#",
                "#......#...5#..#","#.##..3#....#..#","#......#.6..####","_##############_"
            };
            string[] east={
                "########_","#..7...X#","#.....8.#","#....*..#","#....ef.#","#O.9....#",
                "########_","_________","_________","_________","_________","_________"
            };
            return west.Zip(east,(near,far)=>near+"_"+far).ToArray();
        }

        static InkTrailChapter[] Build()
        {
            var lessons=InkTrailBook.All;
            return new[]{
                new InkTrailChapter(lessons[0],"The Listening Gate",0,new[]{0,1},
                    new[]{('D',1,"Your action opened the round gate. Look for its object in the next court."),
                        ('E',2,"The square gate opened to the upper landing. Take the stairs to the lantern.")},
                    "_##############_______",
                    "##.....#......##______",
                    "#..1...#..4....#______",
                    "#......#.......#__####",
                    "#.@..a.+...5...####..#",
                    "#.2....#.....b.:^^.*X#",
                    "#...3..#..6....####..#",
                    "##.....#......##__####",
                    "_##############_______"),
                new InkTrailChapter(lessons[1],"The Courtyard of Names",2,new[]{0,1,2},
                    new[]{('D',1,"The round gate opened to the action court."),
                        ('E',2,"The square gate opened. Look for the object beyond it."),
                        ('B',3,"The bridge lowered to the steps. Climb to the ember and lantern stand.")},
                    "_##################~______",
                    "##....#......#....#~______",
                    "#..1..#..4...#.7...~______",
                    "#.....#......#...8.~__####",
                    "#2@.a.+.5....#.....~###..#",
                    "#.....#....b.:...c.=^^.*X#",
                    "#.3...#..6...#.9...~###..#",
                    "##....#......#....#~__####",
                    "_##################~______"),
                new InkTrailChapter(lessons[2],"Paths to the Pavilion",1,new[]{0,1,1,2},
                    new[]{('D',1,"The courtyard gate opened to the pavilion."),
                        ('E',3,"The square gate opened to the riverside word stones."),
                        ('B',4,"The bridge lowered and the upper lantern terrace is open.")},
                    "_#################~~______",
                    "##.1..#..4...##7.~~~______",
                    "#.....#......#...8~~__####",
                    "#...a.+..b...#....~~###..#",
                    "#.@...#......#..d.==^^.*X#",
                    "#.2...#.5..c.:....~~###..#",
                    "#.....#......#.9.~~~__####",
                    "##...3#...6..#...#~~______",
                    "_#################~~______"),
                new InkTrailChapter(lessons[3],"The Lantern Canal",3,new[]{0,0,1,1,2},
                    new[]{('D',2,"The first two pieces opened the riverside gate."),('B',4,"The bridge lowered. The last group of words is across the canal.")},
                    "_############~~######_",
                    "##...1..#...~~~.....##",
                    "#.......#..4.~~.7...8#",
                    "#.@...ab+....~~......#",
                    "#..2....#cd..==...e*X#",
                    "#.......#...5~~......#",
                    "#.###..3#....~~.9....#",
                    "#.......#.6.~~~.....#_",
                    "_############~~######_"),
                new InkTrailChapter(lessons[4],"Garden of Companions",7,new[]{0,0,1,1,2,2},
                    new[]{('D',2,"The quiet pavilion opened."),('E',4,"The square gate opened. The moon mirror leads to the upper garden.")},
                    MirrorCourts()),
                new InkTrailChapter(lessons[5],"The Festival Walk",6,new[]{0,0,1,1,2,2,2},
                    new[]{('D',2,"The first gate opened."),('B',4,"The bridge lowered to the festival terrace."),
                        ('E',7,"Your complete sentence opened the lantern court.")},
                    "_############~~############_",
                    "##...1..#...~~~....8.#....##",
                    "#.......#..4.~~.7....#.....#",
                    "#.@...ab+....~~......#.....#",
                    "#.......#cd..==...efg:..*X.#",
                    "#...2...#...5~~......#.....#",
                    "#..##...#....~~..9...#.....#",
                    "#......3#.6.~~~......#....#_",
                    "_############~~############_")
            };
        }
    }
}
