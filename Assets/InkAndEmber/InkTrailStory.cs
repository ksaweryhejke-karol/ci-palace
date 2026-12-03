namespace InkEmber
{
    internal static class InkTrailStory
    {
        // These are existing recorded sentences. Each visit uses one coherent account.
        static readonly string[][] Routes={
            new[]{"two_read","two_draw","two_light"},
            new[]{"three_read","three_light","three_draw"},
            new[]{"four_read","four_light","four_draw"},
            new[]{"five_light","five_draw","five_read"},
            new[]{"six_draw","six_light","six_read"},
            new[]{"seven_light","seven_draw","seven_read"}
        };

        internal static InkTrailSentence Sentence(InkTrailChapter chapter,int visit)
        {
            foreach(var routes in Routes)
                foreach(var sentence in chapter.Lesson.Sentences)
                    if(sentence.Key==routes[0])
                    {
                        string key=routes[(int)((uint)visit%(uint)routes.Length)];
                        return System.Array.Find(chapter.Lesson.Sentences,entry=>entry.Key==key);
                    }
            return chapter.Lesson.Sentences[0];
        }

        internal static (string clue,string reason) Evidence(InkTrailSentence scene,int role)
        {
            string key=scene.Words[role].Key;
            return key switch {
                "traveler"=>("The child with the straw hat and teal scarf stopped on their journey.",
                    "The hat and scarf belong to the little traveler, the person doing the action."),
                "girl"=>("The younger of the two sisters stayed behind. She is the child we’re following.",
                    "The younger sister is the little girl. She’s the one doing the action."),
                "grandpa"=>("The children’s father waved to his own father. The older man took the lantern.",
                    "The father of their father is Grandpa, 爷爷."),
                "today"=>("The diary dates the event to the day of writing. Choose the word that tells which day.",
                    "今天 means today, the same day the writer is speaking about."),
                "morning"=>("The sun has just risen and there’s dew on the paving. Choose the time of day.",
                    "The sky is getting light at the start of the day. That’s 早上."),
                "evening"=>("The first stars appear. The festival is just beginning. What time is it?",
                    "The stars appear after daylight fades. This scene happens 晚上."),
                "pavilion"=>("The person rests beneath a tiled roof with open sides and wooden pillars.",
                    "An open-sided shelter with a roof and pillars is a pavilion, 亭子."),
                "garden"=>("There’s no roof here. Paths wind between flower beds and trimmed hedges.",
                    "The flower beds and hedges place the scene in the garden."),
                "at_gate"=>("The person stops beside the entrance arch where two doors meet.",
                    "The entrance arch marks the gate. 在门边 means by the gate."),
                "with_friend"=>("Another child joins the traveler. They met on the trail and became friends.",
                    "The two children became friends on the trail. 和朋友 means with a friend."),
                "with_sister"=>("The girl’s sibling joins her. The two are sisters, and her companion is older.",
                    "姐姐 means older sister, so 和姐姐 tells us who came along."),
                "with_traveler"=>("Grandpa has company. A young guest arrives in a straw hat and teal scarf.",
                    "The straw hat and scarf identify the little traveler who joins Grandpa."),
                "together"=>("Both children do the same thing side by side, sharing the open pages.",
                    "一起 says the two children do the action together, side by side."),
                "quietly"=>("Both sisters work without speaking. You can only hear the brush on the paper.",
                    "安静地 describes the lack of noise while the sisters work."),
                "carefully"=>("The flame is easy to spill. Grandpa steadies it with both hands so it won’t fall.",
                    "小心地 describes doing something carefully to keep the flame safe."),
                "read"=>("The traveler follows the written lines one by one to find out what they say.",
                    "The person is making sense of written words. 读 names that action."),
                "draw"=>("A brush leaves petals and a stem on paper that had been blank.",
                    "Making a new image with a brush is 画, to draw."),
                "light"=>("An unlit wick catches. Its warm glow spreads across the paving.",
                    "点亮 means to light something, as the person does when the wick catches."),
                "book"=>("What’s in the traveler’s hands has a cover and pages bound together.",
                    "A cover and pages bound together make a book, 书."),
                "flower"=>("The finished sketch shows one stem with leaves and petals.",
                    "The sketch is of one flower. 一朵花 names what was drawn."),
                "lantern"=>("The wick sits inside a hanging paper shell that holds the glow.",
                    "The hanging paper shell and its light make it a lantern, 灯笼."),
                _=>("Use the scene to decide what belongs in this part of the sentence.",
                    "This word describes what happened in this scene.")
            };
        }

        internal static string Retry(string key)=>key switch {
            "traveler"=>"Look for the child dressed to walk a long way. Spot the hat and scarf on the banners.",
            "girl"=>"Look for the younger sister. Which picture shows the child who stayed behind?",
            "grandpa"=>"Work through the family clue. Whose father did the children see?",
            "today"=>"The diary tells us which day it is. Compare a whole day with a time within a day.",
            "morning"=>"The clue says daylight is just beginning. Choose the word for that part of the day.",
            "evening"=>"The stars come out after daylight fades. Choose the word for that part of the day.",
            "pavilion"=>"Look for the place with a roof and pillars that stays open on the sides.",
            "garden"=>"Look for the outdoor place with planted beds and paths between them.",
            "at_gate"=>"Look for the place where someone stops before going through an entrance.",
            "with_friend"=>"How do the two children know each other? Think about where they met.",
            "with_sister"=>"The companion is related to the girl. Look for the word about the older sibling.",
            "with_traveler"=>"The clue asks who came along. Find the companion in the straw hat and teal scarf.",
            "together"=>"Both people share one activity. Choose what tells you they did it side by side.",
            "quietly"=>"Imagine the sound in the scene. The brush is all you can hear.",
            "carefully"=>"Notice how both hands keep the flame steady. Choose what describes the way they move.",
            "read"=>"Look at what the person does with the written lines. They want to understand the words.",
            "draw"=>"Compare the paper before and after the brush touches it. What did the brush do?",
            "light"=>"Compare the wick before and after it catches. Which action makes it glow?",
            "book"=>"Choose a thing with pages that can be turned, next to the action that uses it.",
            "flower"=>"Choose the thing the brush made. Look for the shape with petals and a stem.",
            "lantern"=>"This slot needs the thing that holds the flame. Look for the paper shell.",
            _=>"Recall the highlighted part of the scene and compare what the stones mean."
        };

        internal static string Nudge(string key)=>key switch {
            "traveler"=>"Think of whose clothes you’ve seen on the trail. Look for that guest on a banner.",
            "girl"=>"Which banner shows the younger sister who stayed behind?",
            "grandpa"=>"Picture the family. Which word names the children’s father’s father?",
            "today"=>"Imagine saying it as the diary writer. Which choice names your own day?",
            "morning"=>"Think about when the sun first comes up. Find the stone that names that part of the day.",
            "evening"=>"Look at where the daylight has gone. Which stone names that part of the day?",
            "pavilion"=>"Picture a shelter open to the breeze. Which banner shows that shape of roof?",
            "garden"=>"Look for the location where the flower beds are growing around the path.",
            "at_gate"=>"Think of the structure you pass through when you enter the courtyard.",
            "with_friend"=>"Look for the stone that says who joined the traveler on the path.",
            "with_sister"=>"Look for the companion word that says which sister is older.",
            "with_traveler"=>"The teal scarf identifies the companion. Which stone puts that person beside Grandpa?",
            "together"=>"Both children share the action at the same time. Which word tells us that?",
            "quietly"=>"Imagine how the room sounds while they work. Which word tells us how they did it?",
            "carefully"=>"Picture how you would hold a flame safely. Which word describes those movements?",
            "read"=>"The clue shows someone getting meaning from the lines. Look for the action on the banner.",
            "draw"=>"Watch what the brush leaves behind. Which word describes making that image?",
            "light"=>"Compare the wick before and after the action. Which word describes that change?",
            "book"=>"Choose the thing the traveler’s fingers can turn a page of.",
            "flower"=>"Choose what the brush has made. Look closely at the petals and the single stem.",
            "lantern"=>"Look for the object that keeps the little flame inside its paper shell.",
            _=>"Read the scene once more, then compare the meanings on the nearby banners."
        };
    }
}
