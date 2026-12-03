using Jingyu;
using UnityEngine;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    // Ink and wash illustrations, shared by listening banners and the carved trail markers.
    internal static class InkTrailPictures
    {
        static readonly Color Ivory=Hex("F4DBA7"),Ochre=Hex("C79A57"),GoldLeaf=Hex("F1BE72"),
            Terra=Hex("A85D48"),Lacquer=Hex("A3483F"),Moss=Hex("67816A"),Jade=Hex("467973"),
            River=Hex("648D91"),Slate=Hex("506879"),Lilac=Hex("82748D"),
            Skin=Hex("DAA475"),Cheek=Hex("BD765E"),Silver=Hex("DAD0AF"),
            Hair=Hex("483A33"),Umber=Hex("775046");

        enum Person { Traveler, Girl, Grandpa, Boy, Grandma, Teacher, Sister, Father, Brother }
        enum SkyHour { Today, Morning, Evening, Yesterday, Afternoon, Tomorrow }
        enum Place { Pavilion, Garden, Gate, Gallery, Bridge, Home }

        readonly struct Brush
        {
            public readonly ValleyIllustration G;
            public readonly Color Ink, Pigment;
            public readonly bool Engraved;

            public Brush(ValleyIllustration g,Color ink,Color pigment,bool engraved)
            {
                G=g;Ink=ink;Pigment=pigment;Engraved=engraved;
            }

            public void Form(string path,Color wash,float width=1.48f)
            {
                G.Fill(path,Engraved?Alpha(Color.Lerp(Ink,Pigment,.54f),.27f):wash);
                G.Stroke(path,Ink,width+(Engraved?.25f:0));
            }

            public void Wash(string path,Color color)
            {
                if(!Engraved)G.Fill(path,color);
            }

            public void Line(string path,float width=1.58f)
                =>G.Stroke(path,Ink,width+(Engraved?.16f:0));

            public void Glint(string path,Color color,float width=1.16f)
                =>G.Stroke(path,Engraved?Alpha(Ink,.70f):color,width);

            public void Disc(float x,float y,float rx,float ry,Color color,bool accent=false)
                =>G.Ellipse(x,y,rx,ry,Engraved?(accent?Ink:Alpha(Ink,.30f*color.a)):color,rx>8?22:14);
        }

        internal static void Draw(ValleyIllustration g,string key,Color ink,Color pigment,bool engraved=false)
        {
            var p=new Brush(g,ink,pigment,engraved);
            switch(key)
            {
                case "traveler": Portrait(p,Person.Traveler);break;
                case "girl": Portrait(p,Person.Girl);break;
                case "grandpa": Portrait(p,Person.Grandpa);break;
                case "boy": Portrait(p,Person.Boy);break;
                case "grandma": Portrait(p,Person.Grandma);break;
                case "teacher": Portrait(p,Person.Teacher);break;
                case "today": Daylight(p,SkyHour.Today);break;
                case "morning": Daylight(p,SkyHour.Morning);break;
                case "evening": Daylight(p,SkyHour.Evening);break;
                case "yesterday": Daylight(p,SkyHour.Yesterday);break;
                case "afternoon": Daylight(p,SkyHour.Afternoon);break;
                case "tomorrow": Daylight(p,SkyHour.Tomorrow);break;
                case "pavilion": Setting(p,Place.Pavilion);break;
                case "garden": Setting(p,Place.Garden);break;
                case "at_gate": Setting(p,Place.Gate);break;
                case "gallery": Setting(p,Place.Gallery);break;
                case "at_bridge": Setting(p,Place.Bridge);break;
                case "at_home": Setting(p,Place.Home);break;
                case "with_friend": Companions(p,Person.Traveler,Person.Girl);break;
                case "with_sister": Companions(p,Person.Girl,Person.Sister);break;
                case "with_traveler": Companions(p,Person.Grandpa,Person.Traveler);break;
                case "with_dad": Companions(p,Person.Girl,Person.Father);break;
                case "with_teacher": Companions(p,Person.Traveler,Person.Teacher);break;
                case "with_brother": Companions(p,Person.Boy,Person.Brother);break;
                case "together": Together(p);break;
                case "quietly": Quiet(p);break;
                case "carefully": Careful(p);break;
                case "attentively": Attention(p);break;
                case "slowly": Snail(p);break;
                case "happily": Happy(p);break;
                case "read": Reading(p);break;
                case "draw": Drawing(p);break;
                case "light": Lighting(p);break;
                case "look_at": Looking(p);break;
                case "open": Opening(p);break;
                case "kick": Kicking(p);break;
                case "eat": Eating(p);break;
                case "book": Book(p);break;
                case "flower": Flower(p);break;
                case "lantern": Lantern(p);break;
                case "picture": Frame(p);break;
                case "story": Scroll(p);break;
                case "gate": RoundGate(p);break;
                case "football": Ball(p);break;
                case "apple": Apple(p);break;
            }
        }

        static void Portrait(Brush p,Person person,bool faceRight=false,bool smile=false)
        {
            var coat=person switch {
                Person.Traveler=>Lacquer,Person.Girl=>Jade,Person.Grandpa=>Umber,Person.Grandma=>Lilac,
                Person.Teacher=>Jade,Person.Sister=>Terra,Person.Father=>Moss,_=>Slate
            };
            p.Form("M -21 23 Q -20 11 -10 8 L -6 6 L 8 6 Q 13 8 16 11 Q 21 15 21 23 Q 0 29 -21 23 Z",
                Color.Lerp(coat,p.Pigment,.12f));
            p.Wash("M -20 23 Q -16 13 -9 12 Q -8 19 -5 26 Z",Alpha(p.Ink,.17f));
            p.Wash("M 7 11 Q 17 12 20 21 L 19 24 L 11 25 Q 11 17 7 11 Z",Alpha(Ivory,.19f));
            FillCollar(p,person);
            p.Form("M -5 7 L -5 3 L 6 3 L 6 8 L 1 13 Z",Skin,.95f);
            bool elder=person is Person.Grandma or Person.Grandpa;
            Color hair=elder?Silver:Hair;
            if(person is Person.Girl or Person.Sister)
                p.Form(person==Person.Girl?"M -11 -9 Q -20 -6 -19 6 Q -17 13 -11 9 L -9 -5 Z":
                    "M -11 -7 Q -17 -5 -17 4 Q -18 13 -13 21 Q -7 18 -9 12 L -7 -4 Z",hair,1.34f);
            if(person==Person.Grandma)
            {
                p.Form("M 6 -17 Q 8 -27 13 -27 Q 20 -29 20 -22 Q 21 -16 14 -14 Z",Silver,1.22f);
                p.Glint("M 13 -24 Q 19 -24 17 -18",Ivory,.96f);
            }
            if(person==Person.Grandpa)
                p.Form("M -4 -19 Q -5 -25 0 -26 Q 4 -26 6 -22 L 4 -17 Z",Silver,1.21f);
            p.Form("M -12 -7 Q -18 -11 -17 -5 Q -17 0 -12 1 Z",Skin,1.16f);
            p.Form("M 12 -7 Q 17 -11 17 -5 Q 17 0 12 1 Z",Skin,1.16f);
            p.Form(faceRight?
                "M -13 -14 Q -8 -23 1 -21 Q 11 -19 13 -10 L 16 -4 L 12 -2 Q 13 4 7 8 Q -4 12 -11 5 Q -15 0 -13 -14 Z":
                "M -13 -15 Q -9 -23 1 -22 Q 10 -21 13 -14 L 13 -2 Q 11 8 2 9 Q -9 9 -13 1 Z",Skin,1.32f);
            p.Wash("M -11 -8 Q -5 -14 5 -11 L 7 -8 Q 7 -2 1 0 Q -6 4 -11 -1 Z",Alpha(Ivory,.29f));
            p.Disc(-7,1,2.1f,1.3f,Alpha(Cheek,.67f));
            if(!faceRight)p.Disc(8,1,1.9f,1.25f,Alpha(Cheek,.58f));
            if(person!=Person.Traveler)
            {
                if(elder)
                    p.Form("M -13 -8 Q -18 -15 -10 -21 Q -2 -27 8 -21 Q 15 -18 13 -9 L 9 -14 Q 6 -17 1 -16 Q -5 -15 -9 -10 Z",
                        hair,1.17f);
                else
                    p.Form(person is Person.Boy or Person.Brother?
                        "M -13 -8 Q -17 -18 -9 -22 L -3 -20 L -2 -24 L 3 -22 L 9 -22 Q 15 -16 13 -8 L 8 -13 L 3 -12 L 0 -16 L -4 -12 L -9 -13 Z":
                        "M -14 -7 Q -17 -16 -10 -22 Q -5 -26 5 -22 Q 14 -21 14 -9 L 10 -11 L 7 -17 Q 1 -13 -6 -12 L -9 -10 L -10 -6 Z",
                        hair,1.22f);
                p.Glint("M -10 -18 Q -4 -21 2 -19",elder?Ivory:Hex("846550"),.95f);
                if(person is Person.Girl or Person.Sister)
                    p.Disc(-15,5,2.1f,1.63f,GoldLeaf,true);
            }
            if(faceRight)p.Disc(8,-5,1.55f,1.72f,p.Ink,true);
            else
            {
                p.Disc(-5,-5,1.48f,1.65f,p.Ink,true);
                p.Disc(6,-5,1.48f,1.65f,p.Ink,true);
            }
            if(elder)
            {
                p.Glint("M -8 -8 Q -5 -10 -2 -8",Silver,1.46f);
                p.Glint("M 3 -8 Q 6 -10 9 -8",Silver,1.46f);
                p.Glint("M -11 -1 L -9 1",Cheek,1.01f);
                p.Glint("M 10 0 L 9 2",Cheek,1.01f);
            }
            if(person==Person.Grandpa)
            {
                p.Form("M -1 -1 Q -5 -4 -8 2 Q -3 4 0 1 Q 4 4 9 1 Q 6 -3 1 -1 Z",Silver,1.06f);
                p.Glint("M -4 5 Q 0 8 4 5",Ivory,1.06f);
            }
            else p.Line(smile?"M -4 2 Q 0 8 5 2":"M -3 3 Q 0 5 4 2",1.14f);
            if(person==Person.Teacher)
            {
                p.Line("M -11 -6 Q -7 -10 -2 -8 L -1 -5 L -3 -1 Q -8 0 -11 -3 Z",1.12f);
                p.Line("M 2 -6 Q 7 -10 11 -8 L 12 -5 L 10 -1 Q 5 0 2 -3 Z",1.12f);
                p.Line("M -1 -5 L 2 -5",1.12f);
            }
            if(person==Person.Traveler)
            {
                p.Form("M -23 -9 Q -14 -13 -6 -23 Q 0 -29 8 -21 Q 16 -13 23 -10 Q 9 -5 0 -6 Q -12 -5 -23 -9 Z",
                    Ivory,1.58f);
                p.Wash("M -22 -9 Q -12 -13 -6 -23 Q -1 -28 0 -25 Q -1 -17 3 -7 Q -12 -6 -22 -9 Z",Ochre);
                p.Glint("M -20 -9 Q 2 -5 20 -10",Terra,1.20f);
                p.Glint("M -11 -14 L -4 -22",GoldLeaf,.99f);
                p.Glint("M 14 -12 L 7 -20",GoldLeaf,.99f);
            }
        }

        static void FillCollar(Brush p,Person person)
        {
            p.Form(person==Person.Traveler?
                "M -13 9 Q -3 6 5 9 L 10 8 L 9 13 Q 1 18 -7 14 L -17 16 L -20 12 Z":
                "M -11 9 L -5 6 L 1 12 L 8 6 L 13 11 L 5 16 L 1 20 L -2 18 Z",
                person==Person.Traveler?Jade:Ivory,1.07f);
            p.Glint("M -12 20 Q 0 22 13 19",Ivory,1.06f);
        }

        static void Companions(Brush p,Person left,Person right)
        {
            p.G.Push(-14,-3,.58f,.58f);
            Portrait(p,left);
            p.G.Pop();
            p.G.Push(14,-3,.58f,.58f);
            Portrait(p,right);
            p.G.Pop();
            p.Form("M -18 15 Q -9 15 0 20 Q 9 15 18 15 L 17 19 Q 8 21 0 25 Q -7 21 -17 19 Z",
                Color.Lerp(Ochre,p.Pigment,.29f),1.25f);
            p.Glint("M -15 17 Q -7 18 0 22 Q 7 18 15 17",Ivory,1.03f);
        }

        static void Daylight(Brush p,SkyHour hour)
        {
            if(hour==SkyHour.Evening)
            {
                p.Form("M 5 -25 Q -8 -24 -11 -13 Q -14 0 -3 4 Q 8 8 16 -1 Q 5 1 1 -7 Q -4 -15 5 -25 Z",Ivory);
                Star(p,-18,-16,3.8f);
                Star(p,18,-20,4.2f);
                p.Disc(24,-9,1.1f,1.1f,Ochre,true);
            }
            else
            {
                float x=hour==SkyHour.Afternoon?10:0;
                float y=hour==SkyHour.Morning?1:-11;
                p.G.Push(x,y);
                SolarDisc(p,hour==SkyHour.Morning?10:9);
                p.G.Pop();
            }
            p.Form("M -27 13 Q -19 6 -11 5 Q -6 5 0 8 Q 15 4 26 11 L 27 19 Q 13 24 -1 23 Q -17 23 -26 18 Z",
                hour==SkyHour.Evening?Slate:Color.Lerp(Moss,p.Pigment,.16f),1.26f);
            p.Glint("M -24 13 Q -13 8 -5 11 Q 6 14 17 10 L 24 11",Ivory,1.10f);
            if(hour==SkyHour.Yesterday || hour==SkyHour.Tomorrow)
            {
                p.G.Push(0,20,hour==SkyHour.Yesterday?-1:1,1);
                p.Form("M -13 -3 L 4 -3 L 4 -7 L 13 0 L 4 7 L 4 3 L -13 3 Z",GoldLeaf,1.43f);
                p.G.Pop();
            }
            else if(hour==SkyHour.Morning)p.Glint("M -9 18 Q 0 15 10 19",GoldLeaf,1.65f);
            else if(hour==SkyHour.Afternoon)
                p.Wash("M -19 20 Q 7 17 25 13 L 22 17 Q 8 24 -6 23 Z",Alpha(p.Ink,.22f));
        }

        static void SolarDisc(Brush p,float radius)
        {
            p.Disc(0,0,radius,radius,GoldLeaf);
            p.Glint("M -6 -3 Q -3 -7 1 -7",Ivory,1.3f);
            p.Line("M 0 -13 L 0 -17",1.31f);
            p.Line("M -15 -3 L -19 -4",1.28f);
            p.Line("M 15 -3 L 19 -4",1.28f);
            p.Line("M -11 -10 L -14 -13",1.16f);
            p.Line("M 11 -10 L 14 -13",1.16f);
        }

        static void Star(Brush p,float x,float y,float size)
        {
            float s=size/5;
            p.G.Push(x,y,s,s);
            p.Form("M 0 -6 Q 1 -1 6 0 Q 1 1 0 6 Q -1 1 -6 0 Q -1 -1 0 -6 Z",GoldLeaf,1.21f);
            p.G.Pop();
        }

        static void Setting(Brush p,Place place)
        {
            switch(place)
            {
                case Place.Pavilion:
                    p.Form("M -25 17 L 25 17 L 23 23 L -23 23 Z",Ochre);
                    p.Form("M -17 5 L -12 5 L -12 17 L -17 17 Z",Terra,1.19f);
                    p.Form("M 11 5 L 16 5 L 16 17 L 11 17 Z",Terra,1.19f);
                    p.Form("M -24 6 Q -16 2 -9 -12 L 0 -18 L 9 -12 Q 17 3 25 6 Q 6 12 0 9 Q -8 12 -24 6 Z",
                        Lacquer,1.68f);
                    p.Glint("M -19 6 Q 0 12 20 6",Ivory,1.30f);
                    p.Glint("M -8 4 Q -3 -2 0 -15",GoldLeaf,1.00f);
                    p.Glint("M 7 4 Q 4 -6 2 -13",GoldLeaf,1.00f);
                    p.Line("M -10 23 L -5 19 L 6 19 L 10 23",1.13f);
                    SitePin(p,22,-10);
                    break;
                case Place.Garden:
                    p.Form("M -26 10 Q -23 1 -13 0 Q 2 0 9 6 Q 19 5 26 11 L 23 20 Q -5 26 -24 20 Z",
                        Moss,1.50f);
                    p.Form("M -21 14 Q -15 8 -7 9 Q 4 8 7 14 Q 6 19 -3 19 Q -15 20 -21 14 Z",River,1.22f);
                    p.Glint("M -16 14 Q -11 12 -7 13",Ivory,1.03f);
                    p.G.Push(9,0,.62f,.62f);
                    Flower(p);
                    p.G.Pop();
                    p.Form("M -17 4 Q -22 -4 -20 -10 Q -12 -7 -12 3 Z",Jade,1.12f);
                    p.Form("M -17 2 Q -16 -12 -10 -15 Q -8 -7 -13 2 Z",Moss,1.12f);
                    p.Line("M -18 4 L -14 4 L -13 -5",1.06f);
                    SitePin(p,23,-13);
                    break;
                case Place.Gate:
                    p.G.Push(-3,-1,.87f,.87f);
                    RoundGate(p);
                    p.G.Pop();
                    p.Line("M -24 22 Q 0 19 22 22",1.35f);
                    SitePin(p,21,-8);
                    break;
                case Place.Gallery:
                    p.Form("M -26 20 L -26 -12 L -1 -19 L 25 -12 L 25 21 L -26 21 Z",Color.Lerp(Slate,p.Pigment,.17f));
                    p.Form("M -27 -11 L -27 -16 L -1 -24 L 26 -16 L 26 -11 L -1 -18 Z",Ochre,1.49f);
                    p.G.Push(-14,1,.41f,.43f);
                    Frame(p);
                    p.G.Pop();
                    p.G.Push(10,1,.41f,.43f);
                    Frame(p);
                    p.G.Pop();
                    p.Glint("M -23 15 L 21 15",Ivory,1.25f);
                    SitePin(p,23,-5);
                    break;
                case Place.Bridge:
                    p.Form("M -27 9 Q -16 5 -9 9 Q 7 12 27 10 L 26 21 Q 8 25 -4 23 Q -20 20 -27 21 Z",River,1.23f);
                    p.Form("M -27 13 L -26 7 Q -22 5 -18 3 Q -11 -9 0 -10 Q 13 -9 21 3 L 27 7 L 27 13 L 20 12 Q 10 1 0 1 Q -9 1 -20 12 Z",
                        Ochre,1.52f);
                    p.Line("M -24 8 Q -12 5 -7 -4 Q 1 -12 11 -2 Q 19 6 24 8",1.33f);
                    p.Glint("M -18 17 Q -12 18 -7 16",Ivory,1.05f);
                    p.Glint("M 4 18 Q 13 18 18 16",Ivory,1.10f);
                    SitePin(p,21,-10);
                    break;
                default:
                    p.Form("M -18 20 L -18 -3 L 0 -17 L 17 -3 L 17 20 Z",Ochre);
                    p.Form("M -23 -1 L -26 -5 L -1 -24 L 24 -5 L 20 -1 L -1 -17 Z",Lacquer,1.43f);
                    p.Form("M -3 20 L -3 5 Q 2 1 7 5 L 7 20 Z",Umber,1.16f);
                    p.Form("M -14 2 L -7 2 L -7 9 L -14 9 Z",GoldLeaf,1.08f);
                    p.Line("M -11 3 L -11 8",1.04f);
                    p.Line("M -15 15 L -8 15",1.00f);
                    SitePin(p,22,4);
                    break;
            }
        }

        static void SitePin(Brush p,float x,float y)
        {
            p.G.Push(x,y,.68f,.68f);
            p.Form("M 0 11 Q -2 7 -6 3 Q -10 -4 -5 -8 Q 0 -13 5 -8 Q 10 -4 6 3 Q 2 7 0 11 Z",GoldLeaf,1.24f);
            p.Disc(0,-3,2.4f,2.4f,p.Ink,true);
            p.G.Pop();
        }

        static void Book(Brush p)
        {
            p.Form("M -26 -12 Q -13 -16 0 -9 Q 12 -16 26 -12 L 26 15 Q 13 13 0 20 Q -14 13 -26 15 Z",Lacquer);
            p.Form("M -23 -15 Q -11 -18 0 -10 Q 9 -18 23 -15 L 22 12 Q 10 12 0 17 Q -10 12 -22 12 Z",Ivory,1.34f);
            p.Wash("M 0 -10 Q 9 -18 23 -15 L 22 12 Q 10 12 0 17 Z",Hex("EAC58B"));
            p.Line("M 0 -9 L 0 15",1.34f);
            p.Glint("M -17 -7 Q -10 -8 -5 -4",Umber);
            p.Glint("M -16 -1 Q -10 -2 -5 2",Umber);
            p.Glint("M -16 5 Q -10 5 -5 8",Umber);
            p.Glint("M 5 -4 Q 10 -8 17 -7",Umber);
            p.Glint("M 5 2 Q 10 -2 17 -1",Umber);
            p.Glint("M 5 8 Q 10 5 17 5",Umber);
        }

        static void Flower(Brush p)
        {
            p.Line("M -4 24 Q -4 11 0 -5",2.13f);
            p.Form("M -4 19 Q -17 17 -17 7 Q -7 8 -4 19 Z",Moss,1.24f);
            p.Form("M -4 17 Q 3 4 15 7 Q 11 17 -4 17 Z",Jade,1.25f);
            p.Form("M 0 -23 Q 5 -26 9 -20 Q 11 -19 9 -15 Q 17 -17 18 -10 Q 18 -4 11 -2 Q 13 5 7 8 Q 2 9 -1 2 Q -7 8 -11 4 Q -16 0 -10 -5 Q -18 -9 -14 -15 Q -10 -20 -4 -16 Q -5 -22 0 -23 Z",
                Lacquer,1.49f);
            p.Wash("M 0 -23 Q 5 -26 9 -20 Q 12 -17 8 -13 L 1 -8 Q -3 -16 0 -23 Z",Terra);
            p.Wash("M -14 -14 Q -10 -17 -3 -11 L 0 -7 Q -9 -6 -13 -10 Z",Hex("CC765B"));
            p.Disc(1,-8,5.1f,4.8f,GoldLeaf,true);
            p.Glint("M -14 9 Q -9 12 -5 16",Ivory,1.10f);
        }

        static void Lantern(Brush p)
        {
            p.Line("M -9 -19 Q -8 -27 0 -27 Q 8 -27 9 -19",1.85f);
            p.Disc(0,-2,21,21,Alpha(GoldLeaf,.21f));
            p.Form("M -10 -17 Q -20 -12 -20 -1 Q -20 10 -10 15 L 10 15 Q 20 10 20 -1 Q 20 -12 10 -17 Z",
                Lacquer,1.71f);
            p.Form("M -4 -17 Q -11 -9 -10 -1 Q -10 8 -4 15 L 4 15 Q 12 8 11 -1 Q 11 -9 4 -17 Z",GoldLeaf,1.34f);
            p.Wash("M -2 -16 Q -5 -5 -4 7 Q -3 12 0 15 L 3 15 Q 7 3 6 -6 L 3 -16 Z",Ivory);
            p.Form("M -12 -19 L 12 -19 L 12 -15 L -12 -15 Z",Umber,1.44f);
            p.Form("M -12 14 L 12 14 L 12 19 L -12 19 Z",Umber,1.41f);
            p.Line("M 0 19 L 0 23 Q 1 25 5 26",1.26f);
            p.Glint("M -16 -8 Q -19 0 -15 7",Ivory,.94f);
        }

        static void Frame(Brush p)
        {
            p.Form("M -24 -18 L 24 -18 L 24 19 L -24 19 Z",Umber,1.65f);
            p.Form("M -20 -14 L 20 -14 L 20 15 L -20 15 Z",Ivory,1.19f);
            p.Disc(9,-7,4.1f,4.1f,GoldLeaf,true);
            p.Form("M -19 9 L -11 -1 L -7 -4 L 2 7 L 11 1 L 19 10 L 19 14 L -19 14 Z",Jade,1.21f);
            p.Glint("M -12 9 Q -4 11 1 9",Ivory,1.02f);
            p.Glint("M -23 18 L -23 -17 L 23 -17",GoldLeaf,1.00f);
        }

        static void Scroll(Brush p)
        {
            p.Form("M -19 -17 Q -25 -11 -21 -7 L -17 -7 L -17 12 Q -18 20 -12 21 L 18 21 Q 24 19 23 13 L 17 13 L 17 -15 Z",
                Ivory);
            p.Form("M -20 -17 Q -17 -19 -13 -16 L 19 -16 Q 23 -13 21 -10 L -21 -10 Q -25 -13 -20 -17 Z",
                Ochre,1.19f);
            p.Glint("M -12 -3 Q -2 -5 9 -3",Umber,1.25f);
            p.Glint("M -12 2 Q -1 0 10 2",Umber,1.25f);
            p.Glint("M -12 8 Q -4 6 2 7",Umber,1.25f);
            p.G.Push(8,11,.48f,.48f);
            Star(p,0,0,7);
            p.G.Pop();
            p.Line("M -17 12 Q -8 14 -12 21",1.20f);
        }

        static void RoundGate(Brush p)
        {
            p.Form("M -25 22 L -24 2 Q -25 -19 -10 -23 Q 0 -27 10 -23 Q 25 -19 24 2 L 25 22 L 15 22 L 15 6 Q 14 -9 0 -13 Q -14 -9 -15 6 L -15 22 Z",
                Terra,1.71f);
            p.Glint("M -21 13 L -21 2 Q -21 -17 -9 -19 Q 0 -24 9 -19 Q 20 -16 21 2 L 21 13",Ivory,1.20f);
            p.Line("M -25 16 L -16 16",1.32f);
            p.Line("M 16 16 L 25 16",1.32f);
            p.Line("M -11 -22 L -8 -17",1.15f);
            p.Line("M 11 -22 L 8 -17",1.15f);
            p.Line("M -14 22 L 14 22",1.37f);
        }

        static void Ball(Brush p)
        {
            p.Form("M 0 -20 Q 19 -20 20 -1 Q 20 19 0 20 Q -18 19 -20 1 Q -20 -17 0 -20 Z",Ivory,1.61f);
            p.Form("M 0 -8 L 7 -3 L 5 6 L -5 8 L -10 0 Z",Slate,1.22f);
            p.Form("M -10 -17 L -6 -11 L -12 -7 L -18 -10 Q -15 -15 -10 -17 Z",Slate,1.03f);
            p.Form("M 18 -7 L 14 -5 L 13 3 L 19 6 Q 21 0 18 -7 Z",Slate,1.03f);
            p.Form("M -7 18 L -3 12 L 4 12 L 7 18 Q 0 21 -7 18 Z",Slate,1.03f);
            p.Line("M -12 -7 L -10 0",1.12f);
            p.Line("M 7 -3 L 14 -5",1.12f);
            p.Line("M -5 8 L -3 12",1.12f);
        }

        static void Apple(Brush p)
        {
            p.Form("M 0 -10 Q -11 -18 -19 -8 Q -25 -1 -18 11 Q -12 22 -5 21 Q -1 18 4 21 Q 11 23 18 14 Q 24 3 20 -5 Q 14 -17 0 -10 Z",
                Lacquer,1.57f);
            p.Wash("M -18 -6 Q -13 -13 -7 -9 Q -13 -3 -14 3 Q -19 4 -19 -1 Z",Terra);
            p.Line("M 0 -9 Q -2 -17 -5 -21",1.78f);
            p.Form("M -2 -14 Q 4 -24 16 -24 Q 13 -16 6 -13 Z",Moss,1.27f);
            p.Glint("M -15 -5 Q -18 -1 -17 4",Ivory,1.33f);
            p.Glint("M 2 -16 Q 7 -18 11 -21",Ivory,1.00f);
        }

        static void Reading(Brush p)
        {
            p.G.Push(-8,-8,.67f,.67f);
            Portrait(p,Person.Traveler,true);
            p.G.Pop();
            p.Form("M -21 5 Q -18 0 -12 6 L -5 12 L 2 10 L 4 14 L -8 19 Q -18 17 -21 5 Z",Lacquer,1.25f);
            p.G.Push(7,11,.70f,.70f);
            Book(p);
            p.G.Pop();
            p.Form("M -13 14 Q -11 11 -8 14 L -7 18 Q -10 20 -13 18 Z",Skin,1.04f);
            p.Form("M 20 12 Q 23 10 25 13 L 24 17 Q 22 19 20 16 Z",Skin,1.04f);
        }

        static void Drawing(Brush p)
        {
            p.G.Push(-10,-8,.64f,.64f);
            Portrait(p,Person.Girl,true);
            p.G.Pop();
            p.Form("M -3 8 L 17 7 L 27 19 L 1 24 L -8 16 Z",Ivory,1.41f);
            p.Glint("M 1 21 L 24 18",Ochre,1.05f);
            p.Line("M 15 18 Q 15 15 12 13",1.20f);
            p.Disc(12,13,2.1f,2.0f,Lacquer,true);
            p.Glint("M 14 16 Q 17 15 19 15",Moss,1.06f);
            p.Form("M -17 5 Q -14 3 -9 7 L 2 5 L 5 10 L -10 13 Q -15 12 -17 5 Z",Jade,1.27f);
            p.Form("M 3 6 Q 6 3 9 6 L 10 9 L 6 11 L 3 9 Z",Skin,1.10f);
            p.Form("M 6 7 L 18 -12 L 20 -10 L 9 10 Z",Ochre,1.14f);
            p.Form("M 6 7 L 9 10 L 5 14 Q 3 15 3 13 Z",Umber,1.05f);
        }

        static void Lighting(Brush p)
        {
            p.G.Push(-12,-7,.60f,.60f);
            Portrait(p,Person.Grandpa,true);
            p.G.Pop();
            p.G.Push(12,2,.66f,.66f);
            Lantern(p);
            p.G.Pop();
            p.Form("M -21 7 Q -15 2 -11 6 L -2 6 L 1 11 L -11 13 Q -17 13 -21 7 Z",Umber,1.21f);
            p.Form("M -2 6 Q 1 3 5 5 L 6 8 Q 5 12 1 11 Z",Skin,1.11f);
            p.Line("M 3 7 L 9 4",1.85f);
            p.Form("M 10 -5 Q 11 -1 13 0 Q 16 4 12 6 Q 8 7 7 3 Q 7 0 10 -5 Z",GoldLeaf,1.08f);
            Star(p,24,-14,3.8f);
            p.Disc(20,-19,1.26f,1.26f,GoldLeaf,true);
        }

        static void Looking(Brush p)
        {
            p.G.Push(-13,-6,.62f,.62f);
            Portrait(p,Person.Girl,true);
            p.G.Pop();
            p.G.Push(14,4,.54f,.56f);
            Frame(p);
            p.G.Pop();
            p.Disc(0,-9,1.13f,1.13f,GoldLeaf,true);
            p.Disc(4,-11,1.12f,1.12f,GoldLeaf,true);
            p.Disc(8,-13,1.08f,1.08f,GoldLeaf,true);
        }

        static void Opening(Brush p)
        {
            p.G.Push(-1,-1,.87f,.87f);
            RoundGate(p);
            p.G.Pop();
            p.Form("M -11 18 L -11 1 Q -9 -6 -5 -8 L 10 -16 L 10 12 Z",Lacquer,1.57f);
            p.Glint("M -8 15 L -8 2 L 7 -12",Ochre,1.12f);
            p.Disc(5,2,2.15f,2.15f,GoldLeaf,true);
            p.Line("M 10 20 Q 23 20 26 10",1.73f);
            p.Line("M 20 12 L 26 10 L 28 16",1.52f);
        }

        static void Kicking(Brush p)
        {
            p.Form("M -18 -21 Q -13 -24 -8 -21 L -5 -8 L 3 4 L -4 10 L -17 -2 Q -23 -10 -18 -21 Z",Slate);
            p.Form("M -4 6 L 3 2 L 10 7 Q 14 8 13 12 Q 9 15 4 12 L -5 12 Z",Terra,1.43f);
            p.Glint("M -11 -17 L -9 -6 L -2 4",Ivory,1.04f);
            p.G.Push(16,12,.53f,.53f);
            Ball(p);
            p.G.Pop();
            p.Line("M 16 -4 Q 21 -10 26 -6",1.43f);
            p.Line("M 20 -11 L 26 -7 L 24 -1",1.21f);
            p.Glint("M -20 17 L -9 17",Ochre,1.24f);
        }

        static void Eating(Brush p)
        {
            p.G.Push(-9,-7,.71f,.71f);
            Portrait(p,Person.Boy,true);
            p.G.Pop();
            p.Form("M -14 10 Q -6 15 1 10 L 6 3 L 11 5 Q 10 12 2 17 Q -5 20 -14 17 Z",Slate,1.27f);
            p.Form("M 5 4 Q 5 0 12 -1 L 14 3 Q 13 7 9 8 Z",Skin,1.14f);
            p.G.Push(15,-3,.53f,.52f);
            Apple(p);
            p.G.Pop();
        }

        static void Together(Brush p)
        {
            p.G.Push(-13,-5,.56f,.56f);
            Portrait(p,Person.Traveler,true);
            p.G.Pop();
            p.G.Push(13,-5,-.56f,.56f);
            Portrait(p,Person.Girl,true);
            p.G.Pop();
            p.G.Push(0,14,.62f,.52f);
            Book(p);
            p.G.Pop();
            p.Disc(-13,15,2.6f,1.8f,Skin,true);
            p.Disc(13,15,2.6f,1.8f,Skin,true);
        }

        static void Quiet(Brush p)
        {
            p.G.Push(-2,-3,.92f,.92f);
            Portrait(p,Person.Girl);
            p.G.Pop();
            p.Form("M -2 15 Q -4 5 -2 -1 Q -1 -4 1 -3 Q 3 -2 2 1 L 2 5 Q 7 4 8 8 L 7 13 Q 5 17 -2 15 Z",Skin,1.25f);
            p.Glint("M -18 -10 Q -21 -7 -21 -4",Ochre,1.21f);
            p.Glint("M 17 -12 Q 20 -9 20 -5",Ochre,1.21f);
        }

        static void Careful(Brush p)
        {
            Hands(p);
            p.Disc(0,-5,13,13,Alpha(GoldLeaf,.27f));
            p.Form("M 2 -21 Q -6 -13 -6 -8 Q -6 -3 0 -2 Q 8 -2 9 -9 Q 8 -14 2 -21 Z",GoldLeaf,1.56f);
            p.Wash("M 0 -14 Q -5 -6 -2 -4 Q 1 -2 4 -5 Q 6 -8 0 -14 Z",Ivory);
            Star(p,16,-14,3.1f);
            p.Disc(-14,-13,1.4f,1.4f,GoldLeaf,true);
        }

        static void Hands(Brush p)
        {
            p.Form("M -26 15 L -23 7 L -17 3 Q -14 2 -12 5 L -9 8 Q -4 7 -1 9 Q 2 12 -1 15 Q -8 20 -17 20 L -20 23 Z",
                Skin,1.34f);
            p.Form("M 26 15 L 23 7 L 17 3 Q 14 2 12 5 L 9 8 Q 4 7 1 9 Q -2 12 1 15 Q 8 20 17 20 L 20 23 Z",
                Skin,1.34f);
            p.Glint("M -20 11 Q -15 8 -10 11 L -6 10",Ivory,1.08f);
            p.Glint("M 20 11 Q 15 8 10 11 L 6 10",Ivory,1.08f);
        }

        static void Attention(Brush p)
        {
            p.Form("M -25 0 Q -11 -17 0 -15 Q 13 -15 25 0 Q 13 13 0 13 Q -11 13 -25 0 Z",Ivory,1.80f);
            p.Disc(1,-1,8.0f,8.7f,Jade,true);
            p.Disc(1,-1,4.4f,4.8f,p.Ink,true);
            if(!p.Engraved)p.Disc(3,-4,2.1f,2.2f,Ivory);
            p.Line("M -20 -10 L -23 -13",1.37f);
            p.Line("M -10 -15 L -12 -19",1.37f);
            p.Line("M 0 -17 L 0 -22",1.47f);
            p.Line("M 11 -15 L 13 -19",1.38f);
            p.Line("M 19 -11 L 23 -15",1.37f);
            p.Glint("M -13 18 Q 0 23 12 18",Ochre,1.42f);
        }

        static void Snail(Brush p)
        {
            p.Form("M -25 16 Q -20 9 -13 8 L 9 8 Q 13 5 14 -1 Q 18 -4 23 -1 Q 25 8 27 13 Q 21 21 -2 21 Q -16 21 -25 16 Z",
                Moss,1.60f);
            p.Form("M -18 9 Q -23 0 -18 -10 Q -13 -20 -2 -20 Q 10 -19 13 -8 Q 16 3 8 9 Q 1 15 -18 9 Z",Terra,1.58f);
            p.Glint("M -16 -4 Q -14 -14 -4 -15 Q 5 -15 8 -8 Q 11 2 2 5 Q -8 8 -11 -1 Q -12 -7 -5 -9 Q 0 -10 2 -6 Q 4 -2 0 0",Ivory,1.53f);
            p.Line("M 18 2 L 15 -8",1.39f);
            p.Line("M 22 2 L 25 -6",1.39f);
            p.Disc(15,-8,1.6f,1.6f,p.Ink,true);
            p.Disc(25,-6,1.6f,1.6f,p.Ink,true);
            p.Glint("M 17 12 Q 21 14 24 11",Ivory,1.14f);
        }

        static void Happy(Brush p)
        {
            p.G.Push(0,-2,.88f,.88f);
            Portrait(p,Person.Boy,false,true);
            p.G.Pop();
            Star(p,-23,-9,4.2f);
            Star(p,23,-14,4.0f);
            p.Glint("M -24 6 Q -22 8 -20 6",Ochre,1.17f);
            p.Glint("M 20 6 Q 22 8 25 5",Ochre,1.17f);
        }
    }
}
