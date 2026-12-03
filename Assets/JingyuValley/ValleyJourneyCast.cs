using UnityEngine;
using static Jingyu.ValleyIllustration;

namespace Jingyu
{
    public sealed partial class ValleyTheatre
    {
        static readonly Color Indigo=Hex(0x384f68), IndigoShade=Hex(0x25394d), Reed=Hex(0xe4c18b);
        static readonly Color Umber=Hex(0x72503e), Brass=Hex(0xc69b59), Honey=Hex(0xf1cf88);
        static readonly Color Linen=Hex(0xf4dfb8), Plum=Hex(0x86495b), Vermilion=Hex(0xca6856);
        static readonly Color Celadon=Hex(0x78a79b), Teal=Hex(0x346766), Slate=Hex(0x607a93);
        static readonly Color Night=Hex(0x333e65), Lilac=Hex(0xb5adc7);

        enum Resident { Bo, Mei, An, Yue }

        // Every portrait uses the same profile seen on stage. Long-distance recognition comes from
        // the hat brim, plum hair ornament, folded headcloth and round spectacles respectively.
        static void Profile(ValleyIllustration g, Resident person)
        {
            bool bo=person==Resident.Bo, mei=person==Resident.Mei, an=person==Resident.An;
            var skin=bo?Hex(0xc78f68):an?Hex(0xd5a47f):mei?Hex(0xeab48f):Hex(0xdcab90);
            var shade=bo?Hex(0x9c6a50):Hex(0xbd876e);
            if(mei){
                g.Ellipse(-14,-10,5.6f,8,Ink);g.Ellipse(-16,-4,4.6f,6,Ink);
                g.Shape("M -19 -2 Q -16 0 -12 -3 Q -11 4 -16 9 L -19 11 Q -19 6 -19 -2 Z",Ink,Coal,.7f);
            }
            if(person==Resident.Yue){
                g.Shape("M -10 -21 Q -22 -23 -23 -15 Q -25 -3 -20 10 Q -18 15 -21 20 Q -11 16 -12 7 Q -15 0 -9 -6 Z",IndigoShade,Ink,.85f);
                g.Stroke("M -18 -14 Q -21 -7 -17 4",Slate,1.05f);
            }
            string cheek=bo?"M -13 -14 Q -13 -26 0 -26 Q 12 -26 15 -16 L 14 -11 L 18 -6 L 15 -4 L 15 0 Q 11 8 2 7 Q -9 6 -12 -2 Z":
                "M -13 -14 Q -12 -26 0 -26 Q 11 -26 14 -16 L 14 -11 L 17 -7 L 14 -5 Q 13 3 6 5 Q -3 8 -10 1 Q -14 -3 -13 -14 Z";
            g.Shape(cheek,skin,Umber,.85f);
            g.Fill("M -12 -3 Q -7 0 -4 0 Q 1 4 7 4 Q 0 8 -6 4 Q -10 1 -12 -3 Z",shade);
            g.Ellipse(-8,-7,3.2f,4.1f,shade);g.Stroke("M -9 -8 Q -7 -10 -6 -7",Umber,.7f);
            if(bo){
                g.Fill("M -13 -6 Q -17 -16 -12 -24 L 7 -26 L 13 -21 L 10 -16 Q 0 -20 -6 -12 L -8 -6 Z",Coal);
                g.Shape("M -27 -17 Q -15 -25 -5 -38 L 1 -40 Q 12 -30 20 -24 L 27 -21 Q 7 -15 -23 -15 Z",Reed,Umber,1.15f);
                g.Fill("M -17 -23 L -11 -28 Q 1 -26 10 -31 L 16 -26 Q 0 -20 -17 -23 Z",Indigo);
                g.Stroke("M -24 -18 Q 0 -16 25 -21",Brass,1.1f);
                g.Stroke("M -15 -23 L -4 -36",Honey,.85f);g.Stroke("M -8 -22 L -2 -32",Honey,.85f);
                g.Stroke("M 3 -36 L 12 -27",Honey,.85f);
                g.Fill("M -5 1 Q 2 5 7 1 Q 10 -2 14 -2 L 14 2 Q 10 8 1 8 Q -3 6 -5 1 Z",Hex(0x514b43));
                g.Stroke("M 1 5 L 3 7",Reed,.7f);g.Stroke("M 5 -14 Q 9 -16 13 -14",Coal,1.45f);
                g.Stroke("M 5 -5 L 8 -4",shade,.85f);
            }else if(mei){
                g.Fill("M -14 -6 Q -20 -21 -8 -29 Q 4 -35 14 -24 L 16 -19 Q 13 -15 11 -14 L 9 -20 L 5 -15 L 3 -20 Q -1 -15 -8 -12 L -9 -5 Z",Ink);
                g.Ellipse(-11,-24,8.2f,8.2f,Ink);
                g.Stroke("M -16 -24 Q -14 -31 -7 -29",Blue,.85f);
                g.Stroke("M -12 -22 Q -9 -29 0 -29",Vermilion,1.35f);
                PlumBlossom(g,-12,-23,1.8f,Vermilion);g.Stroke("M 6 -13 Q 9 -15 12 -13",Ink,1.0f);
                g.Ellipse(5,-5,2.4f,1.2f,Alpha(Vermilion,.46f));
            }else if(an){
                g.Ellipse(-14,-14,8,9,Blue);g.Ellipse(-18,-16,4.4f,5.5f,Slate);
                g.Fill("M -14 -4 Q -20 -17 -10 -27 Q 0 -33 10 -24 L 15 -18 Q 11 -16 6 -20 Q 1 -18 -3 -16 Q -5 -10 -9 -5 Z",Hex(0x555754));
                g.Stroke("M -12 -10 Q -11 -20 -2 -23",Hex(0xc5c3a9),1.25f);
                g.Shape("M -19 -17 Q -18 -29 -7 -34 Q 5 -37 11 -28 L 14 -23 Q 1 -29 -12 -15 Z",Celadon,Teal,1);
                g.Stroke("M -16 -20 Q -9 -30 4 -29",Linen,1.15f);
                g.Fill("M -15 -20 Q -23 -27 -25 -24 Q -25 -17 -20 -16 L -27 -11 Q -21 -10 -16 -17 Z",Celadon);
                g.Stroke("M 5 -13 Q 8 -15 12 -13.5",Hex(0x6a645b),1.35f);
                g.Stroke("M 3 -6 L 5 -5",shade,.82f);g.Ellipse(-8,-3,1.3f,1.7f,Brass);
            }else{
                g.Fill("M -13 -6 Q -20 -20 -8 -28 Q 4 -34 13 -23 L 15 -19 Q 14 -14 11 -15 L 9 -21 Q 4 -15 -4 -14 L -8 -6 Z",IndigoShade);
                g.Shape("M -17 -19 Q -17 -29 -8 -32 Q 4 -37 11 -30 L 13 -25 Q -1 -28 -13 -17 Z",Night,IndigoShade,.9f);
                g.Stroke("M -16 -22 Q -6 -30 10 -28",Brass,1.25f);
                g.Stroke("M -17 -13 L 2 -11",Brass,1.15f);
                g.Ellipse(9,-10,6,5.6f,Brass,20);g.Ellipse(9,-10,4.65f,4.25f,skin,20);
                g.Stroke("M 4 -13 Q 7 -15 9 -14",Linen,.85f);
                g.Fill("M -16 -18 L -23 -20 L -19 -14 L -26 -12 L -19 -9 Z",Brass);
            }
            if(an)g.Stroke("M 6 -8 Q 9 -11 12 -8",Ink,1.15f);
            else {g.Ellipse(10,-9,1.12f,1.55f,Ink,10);g.Ellipse(10.3f,-9.6f,.32f,.38f,Linen,7);}
            g.Stroke(bo?"M 8 1 Q 11 2 13 0":"M 7 0 Q 10 2 13 -1",bo?skin:Umber,.8f);
        }

        static void PlumBlossom(ValleyIllustration g,float x,float y,float radius,Color color)
        {
            for(int i=0;i<5;i++){
                float a=i*1.256637f;
                g.Ellipse(x+Mathf.Sin(a)*radius,y+Mathf.Cos(a)*radius,radius*.79f,radius*.79f,color,10);
            }
            g.Ellipse(x,y,radius*.55f,radius*.55f,Honey,10);
        }

        // A shoulder can aim its sleeve toward the pole, reel, serving cup or telescope.
        // The wrist stays inside the cuff through the whole pose.
        static void WorkingArm(ValleyIllustration g,Color cloth,Color edge,Color cuff,Color skin,float angle)
        {
            g.Push(-6,-46,1,1,angle);
            g.Shape("M -6 -3 Q -2 -9 3 -5 L 10 4 L 19 3 L 22 11 L 7 15 Q 3 16 -1 11 Z",cloth,edge,1);
            g.Shape("M 16 3 L 21 2 L 24 11 L 19 12 Z",cuff,edge,.7f);
            g.Shape("M 22 4 Q 25 3 27 1 Q 30 -1 29 2 L 27 4 Q 33 2 34 4 Q 33 7 30 8 L 24 9 Z",skin,Umber,.7f);
            g.Stroke("M -1 7 Q 2 13 7 12",Alpha(Linen,.44f),.9f);g.Pop();
        }

        static void Footwear(ValleyIllustration g,bool bo,Color pants, bool seated)
        {
            if(seated){
                g.Shape("M -11 -22 Q -18 -15 -21 -7 Q -22 -2 -16 0 L 10 0 Q 18 2 24 -3 L 21 -9 L 4 -14 L 5 -22 Z",pants,IndigoShade,1);
                g.Stroke("M -18 -4 Q -5 -1 6 -6",Alpha(Linen,.35f),1);return;
            }
            g.Fill("M -14 -24 L -1 -23 L -5 -4 L -14 -3 L -16 -8 Z",pants);
            g.Fill("M -1 -23 L 11 -23 L 16 -6 L 10 -3 L 4 -6 Z",pants);
            g.Stroke("M -14 -9 L -6 -8",bo?Linen:Slate,1.7f);g.Stroke("M 6 -9 L 14 -11",bo?Linen:Slate,1.6f);
            g.Shape("M -14 -6 L -5 -6 Q -4 -3 1 -3 Q 4 0 0 1 L -16 1 Z",Ink,IndigoShade,.65f);
            g.Shape("M 9 -7 L 15 -8 Q 19 -4 22 -4 Q 25 -2 23 0 L 9 1 Z",Ink,IndigoShade,.65f);
            g.Stroke("M -15 0 L 0 0",Reed,.9f);g.Stroke("M 10 0 L 22 -1",Reed,.9f);
        }

        static void Person(ValleyIllustration g,Resident person,float breath,float aim,bool seated=false)
        {
            g.PaintingFigure=true;
            bool bo=person==Resident.Bo,mei=person==Resident.Mei,an=person==Resident.An;
            Color cloth=bo?Indigo:mei?Vermilion:an?Linen:Night;
            Color edge=mei?Umber:an?Teal:IndigoShade;
            Color cuff=bo?Celadon:mei?Plum:an?Celadon:Lilac;
            float down=seated?16:0;
            Footwear(g,bo,bo?IndigoShade:mei?Plum:an?Teal:Night,seated);
            g.Push(0,down+breath*.36f);
            if(bo){
                g.Shape("M -8 -61 Q -17 -61 -20 -54 L -23 -41 L -19 -27 L -21 -15 Q -9 -12 0 -16 L 14 -15 L 16 -19 L 11 -29 L 15 -45 Q 16 -55 6 -61 Z",cloth,edge,1.2f);
                g.Fill("M -17 -52 Q -23 -46 -23 -37 L -29 -22 L -21 -17 L -15 -24 L -9 -43 Z",Indigo);
                g.Fill("M -27 -26 L -20 -22 L -22 -17 Q -29 -15 -30 -19 Z",Hex(0xc78f68));
                g.Shape("M -5 -60 L 0 -63 L 8 -57 L 3 -50 L -7 -37 L -9 -46 Z",Linen,edge,.9f);
                g.Stroke("M 8 -56 L -8 -35",Celadon,1.6f);
                g.Stroke("M -20 -27 Q -4 -23 12 -30",Reed,2.5f);
                g.Stroke("M -20 -25 Q -4 -21 13 -28",Brass,.95f);
                g.Shape("M -10 -24 L -6 -24 L -6 -12 L -10 -8 L -12 -10 Z",Brass,Umber,.7f);
                g.Stroke("M -15 -18 L -10 -16",Slate,.8f);
            }else if(mei){
                g.Shape("M -8 -57 Q -15 -56 -17 -47 L -21 -33 L -18 -29 L -21 -17 Q -9 -14 -4 -17 Q 6 -14 15 -17 L 11 -31 L 12 -46 Q 13 -54 5 -57 Z",cloth,Umber,1.1f);
                g.Shape("M -9 -57 L -3 -59 L 6 -55 L 3 -42 L -3 -29 L -8 -31 L -12 -37 Z",Reed,Umber,.8f);
                g.Fill("M -7 -57 L 0 -61 L 6 -56 L 3 -50 Z",Plum);
                g.Stroke("M 8 -54 Q 2 -44 -2 -39",Honey,1.65f);
                g.Stroke("M -16 -23 Q -2 -17 13 -23",Plum,2.1f);
                g.Stroke("M -16 -20 Q -3 -15 13 -21",Honey,.8f);
                g.Fill("M -17 -46 Q -19 -41 -23 -36 L -22 -28 L -17 -28 L -12 -43 Z",Plum);
                PlumBlossom(g,-12,-29,1.5f,Linen);
            }else if(an){
                g.Shape("M -8 -59 Q -15 -58 -20 -51 L -24 -37 L -16 -32 L -20 -13 Q -4 -8 19 -14 L 14 -39 L 15 -48 Q 14 -55 5 -59 Z",cloth,Umber,1.15f);
                g.Shape("M -10 -56 L -6 -58 Q -7 -48 1 -44 Q 7 -48 7 -56 L 11 -54 L 13 -41 L 10 -33 L 17 -13 Q -1 -8 -18 -14 L -13 -30 L -15 -42 Z",Teal,Ink,1);
                g.Stroke("M -14 -36 Q -2 -31 10 -37",Celadon,1.5f);
                g.Shape("M -7 -28 Q -1 -26 5 -28 L 5 -21 Q -1 -17 -6 -21 Z",Celadon,Ink,.7f);
                g.Fill("M -2 -24 Q -3 -28 0 -28 Q 2 -25 -2 -24 Z",Linen);g.Stroke("M -14 -15 Q -2 -11 13 -16",Linen,.9f);
                g.Stroke("M -19 -39 L -15 -36",Brass,1.7f);
            }else{
                g.Shape("M -6 -62 Q -18 -62 -22 -49 L -20 -37 L -26 -9 Q -15 -3 -4 -8 Q 4 -3 22 -10 L 15 -28 L 13 -44 Q 14 -58 4 -62 Z",Night,IndigoShade,1.1f);
                g.Fill("M -11 -59 Q -5 -58 -1 -49 L -10 -32 L -16 -9 L -24 -10 L -19 -36 L -20 -49 Z",Indigo);
                g.Shape("M -7 -61 L 0 -65 L 7 -61 L 6 -56 L -3 -46 L -8 -53 Z",Lilac,IndigoShade,.8f);
                g.Stroke("M 6 -58 L -8 -38",Brass,1.5f);g.Stroke("M -19 -12 Q -10 -6 -4 -12 Q 5 -7 18 -13",Brass,1.0f);
                g.Stroke("M -15 -26 L -11 -23 L -8 -28 L -4 -26",Lilac,.7f);
                g.Ellipse(-15,-26,1,1,Linen,8);g.Ellipse(-8,-28,1,1,Linen,8);g.Ellipse(-4,-26,1.2f,1.2f,Brass,8);
            }
            float neck=bo?-64:mei?-58:an?-62:-64;
            g.Push(0,neck,1,1,breath*.6f+aim*.08f);Profile(g,person);g.Pop();
            WorkingArm(g,cloth,edge,cuff,bo?Hex(0xc78f68):an?Hex(0xd5a47f):Peach,aim);
            g.Pop();
            g.PaintingFigure=false;
        }
    }
}
