using UnityEngine;
using static Jingyu.ValleyIllustration;

namespace Jingyu
{
    public sealed partial class ValleyTheatre
    {
        static void Cameo(ValleyIllustration g,Resident person,Color ink)
        {
            Color clothing=person==Resident.Bo?Indigo:person==Resident.Mei?Vermilion:person==Resident.An?Teal:Night;
            g.Shape("M 8 55 Q 11 46 22 43 L 28 40 L 37 40 L 45 45 Q 53 49 55 55 Z",clothing,ink,1.3f);
            g.Shape("M 23 43 L 29 40 L 35 41 L 40 44 L 33 51 Z",person==Resident.An?Celadon:Linen,ink,.88f);
            g.Push(31,39,person==Resident.Bo?.83f:.95f,person==Resident.Bo?.83f:.95f);Profile(g,person);g.Pop();
        }

        static bool JourneyGlyph(ValleyIllustration g,string id,Color ink)
        {
            Color wash=Alpha(ink,.16f),mid=Alpha(ink,.54f);
            void Line(string p,float w=2.55f)=>g.Stroke(p,ink,w);
            void Wash(string p)=>g.Shape(p,wash,ink,2.25f);
            void Dot(float x,float y,float a)=>g.Ellipse(x,y,a,a,ink,14);
            switch(id)
            {
                case "bo":case "to_bo":Cameo(g,Resident.Bo,ink);break;
                case "mei":case "to_mei":Cameo(g,Resident.Mei,ink);break;
                case "an":Cameo(g,Resident.An,ink);break;
                case "yue":Cameo(g,Resident.Yue,ink);break;
                case "rows_to":
                    Wash("M 6 36 Q 18 42 39 38 Q 50 36 56 31 Q 53 45 39 47 L 22 48 Q 11 46 6 36 Z");
                    Line("M 24 39 L 26 28 L 31 25 L 35 30 L 40 29",2.5f);Dot(30,19,3.8f);
                    Line("M 42 16 L 31 48",2.55f);Wash("M 32 43 L 36 44 L 32 54 L 27 53 Z");
                    Line("M 8 53 Q 14 50 20 53",1.65f);break;
                case "pier":
                    Wash("M 7 28 L 41 22 L 56 28 L 22 35 Z");
                    Line("M 7 28 L 7 34 L 22 40 L 56 33 L 56 28",2.2f);
                    Line("M 14 36 L 14 47",3.3f);Line("M 27 40 L 27 51",3.3f);Line("M 48 35 L 48 45",3.3f);
                    Line("M 13 29 L 13 15",3.3f);Line("M 43 23 L 43 11",3.3f);Line("M 13 17 Q 26 24 42 14",1.75f);
                    Line("M 5 53 Q 12 50 19 53",1.6f);Line("M 36 51 Q 43 48 53 51",1.6f);break;
                case "island":
                    Wash("M 5 44 Q 12 41 18 37 Q 27 31 38 38 Q 50 40 57 45 Q 51 49 35 49 Q 15 50 5 44 Z");
                    Line("M 28 38 Q 20 25 27 18",3.1f);
                    Wash("M 16 24 Q 12 19 18 15 Q 18 8 26 10 Q 32 5 36 11 Q 43 10 43 18 Q 44 24 38 26 Q 37 18 33 20 L 30 25 L 27 21 L 21 28 L 21 22 Z");
                    Line("M 7 53 Q 17 51 25 54",1.8f);Line("M 34 54 Q 42 51 52 53",1.8f);break;
                case "swallow_kite":
                    g.Push(31,28,.89f,.89f);SilkKite(g,true,Brass);g.Pop();break;
                case "fish_kite":
                    g.Push(32,27,.88f,.88f,-9);SilkKite(g,false,Vermilion);g.Pop();break;
                case "flies":
                    Wash("M 35 13 L 44 6 L 52 15 L 45 26 Z");Line("M 44 8 L 45 24",1.5f);
                    Line("M 44 27 Q 37 39 18 47",2.1f);
                    Line("M 14 33 L 27 18 L 18 20",2.4f);Line("M 27 18 L 26 28",2.4f);
                    Wash("M 10 48 L 17 44 L 24 51 L 17 55 Z");break;
                case "reels":
                    Wash("M 16 35 L 30 33 L 32 45 L 18 47 Z");Line("M 11 36 L 34 31",3.1f);
                    Line("M 14 49 L 37 44",3.1f);Line("M 19 38 L 29 36",1.55f);Line("M 20 42 L 30 40",1.55f);
                    Line("M 30 35 Q 39 28 43 17",2.05f);
                    Wash("M 38 14 L 44 8 L 51 14 L 45 21 Z");
                    Line("M 50 28 L 42 42 L 51 39",2.4f);Line("M 42 42 L 41 33",2.4f);break;
                case "hands":
                    Wash("M 5 38 L 12 33 Q 16 31 21 34 L 29 39 L 37 37 Q 39 37 39 39 L 49 34 Q 54 32 55 35 Q 52 40 45 44 L 32 51 L 17 46 L 10 50 Z");
                    Line("M 18 38 L 28 44 L 37 40",1.75f);
                    Wash("M 22 17 L 43 17 L 39 27 Q 32 31 26 27 Z");Line("M 24 15 Q 33 12 43 15",1.7f);break;
                case "tea":
                    Wash("M 10 28 Q 31 34 52 28 L 46 40 Q 44 46 35 47 L 28 47 Q 16 44 10 28 Z");
                    g.Ellipse(31,28,21,5,ink,24);g.Ellipse(31,27,17,2.8f,Hex(0xc59b56),22);
                    Line("M 24 49 Q 32 51 41 48",2.25f);Line("M 6 47 Q 29 58 56 46",1.8f);
                    Line("M 26 21 Q 30 17 26 13 Q 23 9 27 5",2);Line("M 38 21 Q 42 18 39 14 Q 36 10 40 7",2);break;
                case "water":
                    Wash("M 15 18 Q 31 13 47 18 L 44 49 Q 31 56 19 49 Z");Line("M 17 21 Q 32 25 45 20",1.9f);
                    g.Fill("M 18 32 Q 25 35 32 32 Q 40 29 45 31 L 42 48 Q 32 52 21 48 Z",Hex(0x99bdbe));Line("M 18 32 Q 25 35 32 32 Q 40 29 45 31",1.9f);
                    Line("M 22 24 L 24 42",1.7f);break;
                case "bridge":
                    Wash("M 6 39 Q 31 15 57 39 L 57 45 Q 32 23 6 45 Z");Line("M 8 30 Q 31 8 56 30",2.4f);
                    for(int i=0;i<5;i++){float x=9+i*11,y=25f+Mathf.Pow(i-2,2)*2.65f;g.Push(x,y);Line("M 0 0 L 0 -12",2.15f);g.Pop();}
                    Line("M 11 52 Q 17 49 25 52 Q 31 55 38 51 Q 43 48 51 51",1.8f);break;
                case "rooftop":
                    Wash("M 5 34 Q 15 35 24 24 L 31 16 L 34 16 Q 47 34 59 32 L 55 38 Q 49 40 43 36 L 32 26 L 22 35 Q 12 42 5 38 Z");
                    Line("M 13 40 L 13 51 L 51 51 L 51 40",2.35f);Line("M 22 43 L 27 39 L 32 43 L 32 50",2);
                    Line("M 31 13 L 34 11 L 36 14",1.9f);Line("M 36 27 L 45 33",1.65f);break;
                case "looks_for":
                    Wash("M 10 32 L 37 17 L 41 25 L 14 40 Z");Wash("M 34 15 L 43 10 L 50 22 L 41 27 Z");
                    Line("M 12 37 L 8 40",2.7f);Line("M 29 33 L 29 53",2.6f);Line("M 30 36 L 40 50",2.3f);Line("M 28 37 L 19 51",2.3f);
                    Star(g,52,10,3.3f,ink);break;
                case "moon":
                    Wash("M 39 9 Q 20 11 16 29 Q 11 45 27 52 Q 44 58 56 41 Q 40 46 30 36 Q 22 23 39 9 Z");
                    Star(g,48,18,3.2f,ink);Star(g,53,28,2.0f,ink);break;
                case "dipper":
                    g.Push(35,31,.96f,1.15f,-8);Dipper(g,1,1,ink);g.Pop();break;
                default:return false;
            }
            return true;
        }
    }
}
