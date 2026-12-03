using System;
using System.Collections.Generic;
using UnityEngine;

namespace InkEmber
{
    internal sealed class InkLevel
    {
        internal readonly string Name,Prompt,Hint;
        internal readonly char[] Floor;
        internal readonly int Width,Height,Start,Ember,Exit;
        internal readonly (char verb,int pos)[] Initial;
        internal readonly (char plate,int pos)[] Plates;
        internal readonly int[] Mirrors;

        internal InkLevel(string name,string prompt,string hint,params string[] rows)
        {
            Name=name;Prompt=prompt;Hint=hint;Width=rows[0].Length;Height=rows.Length;
            Floor=new char[Width*Height];
            var words=new System.Collections.Generic.List<(char,int)>();
            var seals=new System.Collections.Generic.List<(char,int)>();
            var mirrors=new System.Collections.Generic.List<int>();
            for(int y=0;y<Height;y++)
            {
                if(rows[y].Length!=Width)throw new ArgumentException(name+" has an uneven row");
                for(int x=0;x<Width;x++)
                {
                    int n=y*Width+x;
                    char c=rows[y][x];
                    if(c=='@')Start=n;
                    if(c=='*')Ember=n;
                    if(c=='X')Exit=n;
                    if(IsVerb(c))words.Add((c,n));
                    if(IsPlate(c))seals.Add((c,n));
                    if(c=='O')mirrors.Add(n);
                    Floor[n]=c=='@'||IsVerb(c)?'.':c;
                }
            }
            Initial=words.ToArray();Plates=seals.ToArray();Mirrors=mirrors.ToArray();
            if(Mirrors.Length!=0 && Mirrors.Length!=2)throw new ArgumentException(name+" requires a pair of mirrors.");
        }

        internal int PairedMirror(int tile)=>Mirrors[0]==tile?Mirrors[1]:Mirrors[0];

        internal int Next(int index,Vector2Int change)
        {
            int x=index%Width+change.x,y=index/Width+change.y;
            return x<0 || x>=Width || y<0 || y>=Height ? -1:y*Width+x;
        }
        internal static bool IsVerb(char c)=>"olbs".IndexOf(c)>=0;
        internal static bool IsPlate(char c)=>"DELBW".IndexOf(c)>=0;
        internal static char Expected(char plate)=>plate switch {'D'=>'o','E'=>'o','L'=>'l','B'=>'b','W'=>'s',_=>' '};
        internal static string Han(char c)=>c switch {
            'o'=>"开",'l'=>"点",'b'=>"造",'s'=>"停",'D'=>"门",'E'=>"门",'L'=>"灯",'B'=>"桥",'W'=>"风",_=>""};
        internal static string Pin(char c)=>c switch {
            'o'=>"kāi",'l'=>"diǎn",'b'=>"zào",'s'=>"tíng",'D'=>"mén",'E'=>"mén",'L'=>"dēng",'B'=>"qiáo",'W'=>"fēng",_=>""};
        internal static string Meaning(char c)=>c switch {
            'o'=>"open",'l'=>"light",'b'=>"build",'s'=>"stop",'D'=>"gate",'E'=>"gate",'L'=>"lantern",'B'=>"bridge",'W'=>"wind",_=>""};
        internal static string Effect(char c)=>c switch {
            'D'=>"Open the round gate",'E'=>"Open the square gate",'L'=>"Light the lantern",'B'=>"Build the bridge",'W'=>"Still the wind",_=>""};

        internal static string TargetName(char c)=>c switch {
            'D'=>"Round gate",'E'=>"Square gate",'L'=>"Lantern",'B'=>"Bridge",'W'=>"Wind pennant",_=>""};
    }

    internal sealed class InkState
    {
        internal readonly InkLevel Level;
        internal readonly InkTrailRun Trail;
        internal readonly char[] Mechanisms;
        internal int Player {get; private set;}
        internal bool HasEmber {get; private set;}
        internal bool Solved=>HasEmber && Player==Level.Exit;
        internal int[] Blocks {get; private set;}
        internal int HeldStone {get; private set;}=-1;
        internal char HeldVerb=>HeldStone>=0?Level.Initial[HeldStone].verb:' ';
        internal int MirrorEntry {get; private set;}=-1;

        int pickup;
        int activated;
        readonly Stack<(int player,bool ember,int[] blocks,int held,int source,int active,InkTrailWord[] sentence,int trailHeld)> history=new();

        internal InkState(InkLevel level):this(level,null) {}

        internal InkState(InkLevel level,InkTrailRun trail)
        {
            Level=level;Trail=trail;Player=level.Start;
            Blocks=Array.ConvertAll(level.Initial,entry=>entry.pos);
            Mechanisms=trail==null?Array.ConvertAll(level.Plates,plate=>plate.plate):
                Array.ConvertAll(trail.Chapter.Locks,entry=>entry.mechanism);
        }

        internal bool CanUndo=>history.Count>0;
        internal bool EmberLit=>Trail!=null?Trail.Finished:Array.FindIndex(Level.Plates,p=>p.plate=='L')<0 || Active('L');
        static int EffectBit(char plate)=>1<<("DELBW".IndexOf(plate)+1);

        internal bool Active(char plate)
        {
            if(Trail!=null)return Trail.Open(plate);
            if((activated&EffectBit(plate))!=0)return true;
            foreach(var p in Level.Plates)
                if(p.plate==plate && AtPlate(p.pos)==InkLevel.Expected(plate))return true;
            return false;
        }

        internal char AtPlate(int pos)
        {
            int at=AtStone(pos);
            return at<0?' ':Level.Initial[at].verb;
        }

        internal int AtStone(int tile)=>tile<0?-1:Array.IndexOf(Blocks,tile);

        internal string Obstacle(int at)
        {
            if(at<0 || at>=Level.Floor.Length)return "You’ve reached the edge.";
            if(Trail!=null && Trail.RestingChoiceAt(at)>=0)return "Pick up the word stone or walk around it.";
            return Level.Floor[at] switch {
                '#'=>"Follow the flat path around the raised wall.",
                '_'=>"You’ve reached the edge.",
                '~'=>"Cross the water on the bridge.",
                '+' when !Active('D')=>Trail?.LockHint('D')??"Match 开 with 门 to open the round gate.",
                ':' when !Active('E')=>Trail?.LockHint('E')??"Match 开 with 门 to open the square gate.",
                '=' when !Active('B')=>Trail?.LockHint('B')??"Take 造 to the bridge marker 桥.",
                '!' when !Active('W')=>Trail?.LockHint('W')??"Take 停 to the wind marker 风.",
                '*' when Trail!=null && !Trail.Finished=>"Finish your sentence to light the ember.",
                'X' when !HasEmber=>"Bring the ember to this lantern stand.",
                _=>null};
        }

        internal bool WithinReach(int tile)
        {
            if(tile<0 || tile>=Level.Floor.Length)return false;
            return Math.Abs(tile%Level.Width-Player%Level.Width)+Math.Abs(tile/Level.Width-Player/Level.Width)<=1;
        }

        internal string PlacementObstacle(int tile)
        {
            if(HeldStone<0)return "Pick up a word stone first.";
            if(tile<0 || tile>=Level.Floor.Length || !InkLevel.IsPlate(Level.Floor[tile]))
                return "Take this word to its matching marker.";
            char target=Level.Floor[tile];
            if(InkLevel.Expected(target)!=HeldVerb)
                return "The "+InkLevel.TargetName(target).ToLowerInvariant()+" needs "+
                    InkLevel.Han(InkLevel.Expected(target))+".";
            if(AtStone(tile)>=0)return "There’s already a word at this marker.";
            if(Active(target))return "This mechanism is already working.";
            return null;
        }

        internal bool PickUp(int stone,out string obstacle)
        {
            obstacle=null;
            if(Solved || stone<0 || stone>=Blocks.Length)return false;
            if(HeldStone>=0)
            {
                obstacle="Place or return the word you’re already carrying.";
                return false;
            }
            if(!WithinReach(Blocks[stone]))
            {
                obstacle="Walk closer to the word stone.";
                return false;
            }
            SaveStep();
            HeldStone=stone;
            pickup=Blocks[stone];
            ActivateAt(pickup,HeldStone);
            SetStone(stone,-1);
            return true;
        }

        internal bool Place(int tile,out string obstacle)
        {
            obstacle=PlacementObstacle(tile);
            if(Solved || obstacle!=null)return false;
            if(!WithinReach(tile))
            {
                obstacle="Walk closer to the matching marker.";
                return false;
            }
            SaveStep();
            SetStone(HeldStone,tile);
            ActivateAt(tile,HeldStone);
            HeldStone=-1;
            return true;
        }

        internal bool ReturnStone()
        {
            if(Solved || HeldStone<0)return false;
            SaveStep();
            SetStone(HeldStone,pickup);
            HeldStone=-1;
            return true;
        }

        void ActivateAt(int tile,int stone)
        {
            char target=Level.Floor[tile];
            if(InkLevel.IsPlate(target) && InkLevel.Expected(target)==Level.Initial[stone].verb)
                activated|=EffectBit(target);
        }

        void SetStone(int stone,int tile)
        {
            Blocks=(int[])Blocks.Clone();
            Blocks[stone]=tile;
        }

        void SaveStep()=>history.Push((Player,HasEmber,Blocks,HeldStone,pickup,activated,
            Trail?.Selected,Trail?.HeldChoice??-1));

        internal bool LiftTrailWord(int choice)
        {
            if(Trail==null || Trail.Finished || choice<0 || choice>=Trail.Options.Length ||
                Trail.HeldChoice==choice || !WithinReach(Trail.Tile(choice)) || StandingOnTrailStoneBed)return false;
            SaveStep();
            Trail.Hold(choice);
            return true;
        }

        internal bool StandingOnTrailStoneBed=>Trail?.Held!=null && Player==Trail.Tile(Trail.HeldChoice);

        internal bool ReturnTrailWord()
        {
            if(Trail?.Held==null || StandingOnTrailStoneBed)return false;
            SaveStep();
            Trail.Hold(-1);
            return true;
        }

        internal bool PlaceTrailWord()
        {
            if(Trail?.Held==null || !WithinReach(Trail.Slot) || !Trail.Accepts(Trail.Held))return false;
            SaveStep();
            Trail.SelectHeld();
            return true;
        }

        void Arrive(int step)
        {
            MirrorEntry=Level.Floor[step]=='O'?step:-1;
            Player=MirrorEntry>=0?Level.PairedMirror(step):step;
            if(Player==Level.Ember && EmberLit)HasEmber=true;
        }

        string WalkingObstacle(int from,Vector2Int direction)
        {
            int step=Level.Next(from,direction);
            string obstacle=Obstacle(step);
            if(obstacle!=null)return obstacle;
            if(direction.x!=0 && direction.y!=0 &&
               (Obstacle(Level.Next(from,new Vector2Int(direction.x,0)))!=null ||
                Obstacle(Level.Next(from,new Vector2Int(0,direction.y)))!=null))
                return "Go around the corner on the flat path.";
            return null;
        }

        internal Vector2Int ResolveWalk(Vector2Int intent,Vector2Int preferred)
        {
            if(intent.x==0 || intent.y==0 || WalkingObstacle(Player,intent)==null)return intent;
            var across=new Vector2Int(intent.x,0);
            var down=new Vector2Int(0,intent.y);
            bool canAcross=WalkingObstacle(Player,across)==null;
            bool canDown=WalkingObstacle(Player,down)==null;
            if(canAcross && (!canDown || preferred.y==0))return across;
            if(canDown)return down;
            return intent;
        }

        internal bool WalkStep(Vector2Int change,out string obstacle)
        {
            obstacle=null;
            if(Solved || change==Vector2Int.zero || Math.Abs(change.x)>1 || Math.Abs(change.y)>1)return false;
            obstacle=WalkingObstacle(Player,change);
            if(obstacle!=null)return false;
            SaveStep();
            Arrive(Level.Next(Player,change));
            return true;
        }

        bool StoneSpace(int tile)
        {
            if(tile<0 || tile>=Level.Floor.Length || AtStone(tile)>=0)return false;
            char floor=Level.Floor[tile];
            return floor=='.' || InkLevel.IsPlate(floor);
        }

        internal bool Move(Vector2Int change,out string obstacle)=>Move(change,false,out obstacle);

        // Shift keeps the former slide controls available without making ordinary walking depend on the stones.
        internal bool Move(Vector2Int change,bool pull,out string obstacle)
        {
            if(HeldStone>=0 || Math.Abs(change.x)+Math.Abs(change.y)!=1)
                return WalkStep(change,out obstacle);
            obstacle=null;
            if(Solved)return false;
            int step=Level.Next(Player,change);
            obstacle=Obstacle(step);
            if(obstacle!=null)return false;
            int ahead=AtStone(step), behind=pull?AtStone(Level.Next(Player,-change)):-1;
            int block=-1,destination=-1;
            if(behind>=0 && ahead<0 && StoneSpace(Player) && Level.Floor[step]!='O')
            {
                block=behind;
                destination=Player;
            }
            else if(ahead>=0)
            {
                destination=Level.Next(step,change);
                if(StoneSpace(destination))block=ahead;
            }
            SaveStep();
            if(block>=0)
            {
                ActivateAt(Blocks[block],block);
                SetStone(block,destination);
                ActivateAt(destination,block);
            }
            Arrive(step);
            return true;
        }

        internal bool FindWalk(int target,Vector2Int[] directions,Queue<int> route)
        {
            route.Clear();
            if(target==Player)return true;
            if(Obstacle(target)!=null)return false;
            var parent=new int[Level.Floor.Length];
            var entered=new int[parent.Length];
            Array.Fill(parent,-1);
            var frontier=new Queue<int>();
            parent[Player]=Player;
            frontier.Enqueue(Player);
            while(frontier.TryDequeue(out int from))
            {
                foreach(var direction in directions)
                {
                    if(WalkingObstacle(from,direction)!=null)continue;
                    int step=Level.Next(from,direction);
                    if(step==Level.Exit && target!=step)continue;
                    int landed=Level.Floor[step]=='O'?Level.PairedMirror(step):step;
                    if(step==target || landed==target)
                    {
                        var backward=new Stack<int>();
                        backward.Push(step);
                        for(int at=from;at!=Player;at=parent[at])backward.Push(entered[at]);
                        while(backward.TryPop(out int tile))route.Enqueue(tile);
                        return true;
                    }
                    if(parent[landed]>=0)continue;
                    parent[landed]=from;
                    entered[landed]=step;
                    frontier.Enqueue(landed);
                }
            }
            return false;
        }

        internal bool FindStoneApproach(int stone,Vector2Int[] directions,Queue<int> route)
        {
            route.Clear();
            return AtStone(stone)>=0 && FindApproach(stone,directions,route);
        }

        internal bool FindApproach(int stone,Vector2Int[] directions,Queue<int> route)
        {
            route.Clear();
            if(WithinReach(stone))return true;
            int best=int.MaxValue;
            var candidate=new Queue<int>();
            foreach(var direction in directions)
            {
                if(Math.Abs(direction.x)+Math.Abs(direction.y)!=1)continue;
                int stand=Level.Next(stone,direction);
                if(stand<0 || Level.Floor[stand] is 'O' or 'X' || !FindWalk(stand,directions,candidate))continue;
                if(candidate.Count>=best)continue;
                best=candidate.Count;
                route.Clear();
                foreach(int tile in candidate)route.Enqueue(tile);
            }
            return best<int.MaxValue;
        }

        internal void Undo()
        {
            if(!history.TryPop(out var previous))return;
            (Player,HasEmber,Blocks,HeldStone,pickup,activated)=
                (previous.player,previous.ember,previous.blocks,previous.held,previous.source,previous.active);
            Trail?.Restore(previous.sentence,previous.trailHeld);
            MirrorEntry=-1;
        }
    }

    internal static class InkBook
    {
        internal static readonly InkLevel[] All={
            new InkLevel("The Red Gate", "Carry 开 to 门 to open the round gate.", "Click 开, then the round gate’s 门 marker. Or press Space near 开 and again at 门.",
                "_############_",
                "##......#...##",
                "#.......#....#",
                "#.......+.*X.#",
                "#..@o.D.#....#",
                "#.......#....#",
                "#.......#...##",
                "#.......#...#_",
                "_############_"),
            new InkLevel("Across the Canal", "Carry 造 to 桥 to lower the canal bridge.", "Pick up 造 above the 桥 marker. Place it on 桥, then cross the bridge to the ember.",
                "_#######~~####_",
                "##.....~~~...##",
                "#.......~~~...#",
                "#....b..~~....#",
                "#.......~~....#",
                "#..@.B..==.*..#",
                "#.......~~..X.#",
                "#.......~~~..#_",
                "_#######~~####_"),
            new InkLevel("A Light in the Reeds", "Light the lantern and calm the wind.", "Carry 点 to 灯 in the upper clearing. Carry 停 to 风 below it, then cross to the ember.",
                "_#############_",
                "##......#....##",
                "#.......#.....#",
                "#..l..L.!....~#",
                "#.@.....#..*.~#",
                "#~......#...X.#",
                "#~~.....#.....#",
                "#...s.W.#....##",
                "_#......#....#_",
                "_#############_"),
            new InkLevel("Ink on Water", "Lower the bridge and light the lantern.", "Carry 造 to 桥 above the crossing. Carry 点 to 灯 below it before crossing the canal.",
                "_#######~~#####_",
                "##......~~....##",
                "#......~~~.....#",
                "#.....B.~~.....#",
                "#..l....~~..*..#",
                "#.......==.....#",
                "#.@.b...~~...X.#",
                "#....L..~~~....#",
                "##......~~....#_",
                "_#######~~#####_"),
            new InkLevel("Two Gates, One Word", "Open both gates with the same 开.", "Carry 开 to the square 门 first. Collect the ember, then pick up the same 开 for the round 门.",
                "___#####_______",
                "___#.*.#_______",
                "___#...#_______",
                "#####:#########",
                "##.......#...##",
                "#....E...#....#",
                "#....o...#....#",
                "#..@...D.+..X.#",
                "#........#....#",
                "#........#...#_",
                "_#############_"),
            new InkLevel("Against the Draft", "Calm the draft and bring the ember through the lower gate.", "Match 点 with 灯 and 停 with 风. Bring the ember back, then carry 开 to the lower 门.",
                "_##############_",
                "##.......#....##",
                "#........#.....#",
                "#..l.L...!..*..#",
                "#.#......#.....#",
                "#.#.s.W..#.....#",
                "#.#......#######",
                "#........#.....#",
                "#.@.o..D.+...X.#",
                "#........#....#_",
                "_##############_"),
            new InkLevel("Lanterns at Midnight", "Use all four word stones to reach the lantern stand.", "Match 点 with 灯 and 停 with 风 in the west. Use 开 at 门, then 造 at 桥 beyond the gate.",
                "_###########~~###_",
                "##.....#...~~~..##",
                "#..l.L.#....~~...#",
                "#......#..B.~~.*.#",
                "#......#....~~...#",
                "#.@o.D.+....==...#",
                "#......#..b.~~...#",
                "#......#....~~#!##",
                "#..s.W.#....~~...#",
                "#......#....~~.X#_",
                "_###########~~###_"),
            new InkLevel("The Mirror Terraces", "Open the lower gate and cross by moon mirror.", "Carry 开 to the lower 门 and step into its mirror. On the upper terrace, carry 点 to 灯.",
                "___________######_",
                "__________#.....X#",
                "__________#......#",
                "__________#..l.L*#",
                "_#######__#......#",
                "#.......#_#O.....#",
                "#.@o..D.#_########",
                "#.......#_________",
                "####+####_________",
                "__#.O.#___________",
                "__#####___________"),
        };
    }
}
