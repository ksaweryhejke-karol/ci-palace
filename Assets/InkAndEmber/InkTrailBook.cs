using System.Text;
using static InkEmber.InkTrailRole;

namespace InkEmber
{
    internal enum InkTrailRole { Who, When, Where, WithWhom, How, Action, Object }

    internal sealed class InkTrailWord
    {
        internal readonly string Key,Han,Pinyin,English;
        internal readonly InkTrailRole Role;

        internal InkTrailWord(string key,string han,string pinyin,string english,InkTrailRole role)
        {
            Key=key;Han=han;Pinyin=pinyin;English=english;Role=role;
        }
    }

    internal sealed class InkTrailSentence
    {
        internal readonly string Key,English;
        internal readonly InkTrailWord[] Words;

        internal InkTrailSentence(string key,string english,params InkTrailWord[] words)
        {
            Key=key;English=english;Words=words;
        }

        internal string Han
        {
            get
            {
                var sentence=new StringBuilder();
                for(int i=0;i<Words.Length;i++)
                {
                    sentence.Append(Words[i].Han);
                    if(i==0 && Words[i].Role==When)sentence.Append('，');
                }
                return sentence.Append('。').ToString();
            }
        }
    }

    internal sealed class InkTrailLesson
    {
        internal readonly string Name,Prompt;
        internal readonly InkTrailSentence[] Sentences;
        internal readonly InkTrailWord[] Distractors;

        internal InkTrailLesson(string name,string prompt,InkTrailWord[] distractors,params InkTrailSentence[] sentences)
        {
            Name=name;Prompt=prompt;Sentences=sentences;Distractors=distractors;
        }
    }

    internal static class InkTrailBook
    {
        static readonly InkTrailWord Traveler=new("traveler","小旅人","xiǎo lǚrén","little traveler",Who);
        static readonly InkTrailWord Girl=new("girl","小女孩","xiǎo nǚhái","little girl",Who);
        static readonly InkTrailWord Grandpa=new("grandpa","爷爷","yéye","Grandpa",Who);
        static readonly InkTrailWord Boy=new("boy","小男孩","xiǎo nánhái","little boy",Who);
        static readonly InkTrailWord Grandma=new("grandma","奶奶","nǎinai","Grandma",Who);
        static readonly InkTrailWord Teacher=new("teacher","老师","lǎoshī","teacher",Who);

        static readonly InkTrailWord Today=new("today","今天","jīntiān","today",When);
        static readonly InkTrailWord Morning=new("morning","早上","zǎoshang","in the morning",When);
        static readonly InkTrailWord Evening=new("evening","晚上","wǎnshang","in the evening",When);
        static readonly InkTrailWord Yesterday=new("yesterday","昨天","zuótiān","yesterday",When);
        static readonly InkTrailWord Afternoon=new("afternoon","下午","xiàwǔ","in the afternoon",When);
        static readonly InkTrailWord Tomorrow=new("tomorrow","明天","míngtiān","tomorrow",When);

        static readonly InkTrailWord Pavilion=new("pavilion","在亭子里","zài tíngzi lǐ","in the pavilion",Where);
        static readonly InkTrailWord Garden=new("garden","在花园里","zài huāyuán lǐ","in the garden",Where);
        static readonly InkTrailWord AtGate=new("at_gate","在门边","zài ménbiān","by the gate",Where);
        static readonly InkTrailWord Gallery=new("gallery","在展览馆","zài zhǎnlǎnguǎn","at the exhibition hall",Where);
        static readonly InkTrailWord AtBridge=new("at_bridge","在桥边","zài qiáobiān","by the bridge",Where);
        static readonly InkTrailWord AtHome=new("at_home","在家里","zài jiā lǐ","at home",Where);

        static readonly InkTrailWord WithFriend=new("with_friend","和朋友","hé péngyou","with a friend",WithWhom);
        static readonly InkTrailWord WithSister=new("with_sister","和姐姐","hé jiějie","with her older sister",WithWhom);
        static readonly InkTrailWord WithTraveler=new("with_traveler","和小旅人","hé xiǎo lǚrén","with the traveler",WithWhom);
        static readonly InkTrailWord WithDad=new("with_dad","和爸爸","hé bàba","with Dad",WithWhom);
        static readonly InkTrailWord WithTeacher=new("with_teacher","和老师","hé lǎoshī","with a teacher",WithWhom);
        static readonly InkTrailWord WithBrother=new("with_brother","和弟弟","hé dìdi","with a younger brother",WithWhom);

        static readonly InkTrailWord Together=new("together","一起","yìqǐ","together",How);
        static readonly InkTrailWord Quietly=new("quietly","安静地","ānjìng de","quietly",How);
        static readonly InkTrailWord Carefully=new("carefully","小心地","xiǎoxīn de","carefully",How);
        static readonly InkTrailWord Attentively=new("attentively","认真地","rènzhēn de","attentively",How);
        static readonly InkTrailWord Slowly=new("slowly","慢慢地","mànmàn de","slowly",How);
        static readonly InkTrailWord Happily=new("happily","开心地","kāixīn de","happily",How);

        static readonly InkTrailWord Read=new("read","读","dú","read",Action);
        static readonly InkTrailWord Draw=new("draw","画","huà","draw",Action);
        static readonly InkTrailWord Light=new("light","点亮","diǎnliàng","light",Action);
        static readonly InkTrailWord LookAt=new("look_at","看","kàn","look at",Action);
        static readonly InkTrailWord Open=new("open","打开","dǎkāi","open",Action);
        static readonly InkTrailWord Kick=new("kick","踢","tī","kick",Action);
        static readonly InkTrailWord Eat=new("eat","吃","chī","eat",Action);

        static readonly InkTrailWord Book=new("book","书","shū","book",Object);
        static readonly InkTrailWord Flower=new("flower","一朵花","yì duǒ huā","a flower",Object);
        static readonly InkTrailWord Lantern=new("lantern","灯笼","dēnglong","lantern",Object);
        static readonly InkTrailWord Picture=new("picture","图画","túhuà","picture",Object);
        static readonly InkTrailWord Story=new("story","故事","gùshi","story",Object);
        static readonly InkTrailWord Gate=new("gate","门","mén","gate",Object);
        static readonly InkTrailWord Football=new("football","足球","zúqiú","football",Object);
        static readonly InkTrailWord Apple=new("apple","苹果","píngguǒ","apple",Object);

        static readonly InkTrailWord[] WrongTurns={
            Boy,Grandma,Teacher,Yesterday,Afternoon,Tomorrow,AtBridge,AtHome,WithTeacher,WithBrother,
            Slowly,Happily,Open,Kick,Eat,Gate,Football,Apple
        };

        internal static readonly InkTrailLesson[] All={
            new("Start with an action","Choose an action and what goes with it.",WrongTurns,
                new InkTrailSentence("two_read","Read a book.",Read,Book),
                new InkTrailSentence("two_draw","Draw a flower.",Draw,Flower),
                new InkTrailSentence("two_light","Light the lantern.",Light,Lantern),
                new InkTrailSentence("two_story","Read a story.",Read,Story),
                new InkTrailSentence("two_sketch","Draw a picture.",Draw,Picture)),
            new("Add who","Choose who acts. Then say what they do.",WrongTurns,
                new InkTrailSentence("three_read","The little traveler reads a book.",Traveler,Read,Book),
                new InkTrailSentence("three_draw","The little girl draws a flower.",Girl,Draw,Flower),
                new InkTrailSentence("three_light","Grandpa lights the lantern.",Grandpa,Light,Lantern),
                new InkTrailSentence("three_look","The little girl looks at the pictures.",Girl,LookAt,Picture),
                new InkTrailSentence("three_traveler_look","The little traveler looks at the pictures.",Traveler,LookAt,Picture),
                new InkTrailSentence("three_girl_story","The little girl reads a story.",Girl,Read,Story)),
            new("Add a place","Put the place before the action to tell where it happens.",WrongTurns,
                new InkTrailSentence("four_read","The little traveler reads a book in the pavilion.",Traveler,Pavilion,Read,Book),
                new InkTrailSentence("four_draw","The little girl draws a flower in the garden.",Girl,Garden,Draw,Flower),
                new InkTrailSentence("four_light","Grandpa lights the lantern by the gate.",Grandpa,AtGate,Light,Lantern),
                new InkTrailSentence("four_look","The little girl looks at the pictures at the exhibition hall.",Girl,Gallery,LookAt,Picture),
                new InkTrailSentence("four_gate_story","The little traveler reads a story by the gate.",Traveler,AtGate,Read,Story),
                new InkTrailSentence("four_garden_story","The little girl reads a story in the garden.",Girl,Garden,Read,Story)),
            new("Tell when and where","Start with the time. Then say who, where and what happened.",WrongTurns,
                new InkTrailSentence("five_read","Today, the little traveler reads a book in the pavilion.",Today,Traveler,Pavilion,Read,Book),
                new InkTrailSentence("five_draw","In the morning, the little girl draws a flower in the garden.",Morning,Girl,Garden,Draw,Flower),
                new InkTrailSentence("five_light","In the evening, Grandpa lights the lantern by the gate.",Evening,Grandpa,AtGate,Light,Lantern),
                new InkTrailSentence("five_look","In the morning, the little girl looks at the pictures at the exhibition hall.",Morning,Girl,Gallery,LookAt,Picture),
                new InkTrailSentence("five_pavilion_look","Today, the little traveler looks at pictures in the pavilion.",Today,Traveler,Pavilion,LookAt,Picture),
                new InkTrailSentence("five_garden_story","In the morning, the little girl reads a story in the garden.",Morning,Girl,Garden,Read,Story)),
            new("Say who came along","Put the companion beside the person they join.",WrongTurns,
                new InkTrailSentence("six_read","Today, the little traveler reads a book in the pavilion with a friend.",Today,Traveler,WithFriend,Pavilion,Read,Book),
                new InkTrailSentence("six_draw","In the morning, the little girl and her sister draw a flower in the garden.",Morning,Girl,WithSister,Garden,Draw,Flower),
                new InkTrailSentence("six_light","In the evening, Grandpa and the little traveler light the lantern by the gate.",Evening,Grandpa,WithTraveler,AtGate,Light,Lantern),
                new InkTrailSentence("six_look","In the morning, the little girl and Dad look at the pictures at the exhibition hall.",Morning,Girl,WithDad,Gallery,LookAt,Picture),
                new InkTrailSentence("six_pavilion_story","Today, the little traveler reads a story in the pavilion with a friend.",Today,Traveler,WithFriend,Pavilion,Read,Story),
                new InkTrailSentence("six_garden_picture","In the morning, the little girl and her sister draw a picture in the garden.",Morning,Girl,WithSister,Garden,Draw,Picture)),
            new("Make a fuller sentence","Put a word for how just before the action.",WrongTurns,
                new InkTrailSentence("seven_read","Today, the little traveler and a friend read a book together in the pavilion.",Today,Traveler,WithFriend,Pavilion,Together,Read,Book),
                new InkTrailSentence("seven_draw","In the morning, the little girl and her sister quietly draw a flower in the garden.",Morning,Girl,WithSister,Garden,Quietly,Draw,Flower),
                new InkTrailSentence("seven_light","In the evening, Grandpa and the little traveler carefully light the lantern by the gate.",Evening,Grandpa,WithTraveler,AtGate,Carefully,Light,Lantern),
                new InkTrailSentence("seven_look","In the morning, the little girl and Dad look attentively at the pictures at the exhibition hall.",Morning,Girl,WithDad,Gallery,Attentively,LookAt,Picture),
                new InkTrailSentence("seven_pavilion_quiet","Today, the little traveler and a friend read a book quietly in the pavilion.",Today,Traveler,WithFriend,Pavilion,Quietly,Read,Book),
                new InkTrailSentence("seven_garden_together","In the morning, the little girl and her sister draw a picture together in the garden.",Morning,Girl,WithSister,Garden,Together,Draw,Picture))
        };

        internal static string RoleName(InkTrailRole role)=>role switch {
            Who=>"Who",When=>"When",Where=>"Where",WithWhom=>"With whom",How=>"How",
            Action=>"Action",Object=>"Object",_=>string.Empty
        };

        internal static string RoleHan(InkTrailRole role)=>role switch {
            Who=>"谁",When=>"什么时候",Where=>"在哪里",WithWhom=>"和谁",How=>"怎么做",
            Action=>"做什么",Object=>"什么",_=>string.Empty
        };
    }
}
