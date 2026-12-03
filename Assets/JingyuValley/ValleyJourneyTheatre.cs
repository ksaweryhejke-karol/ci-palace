using UnityEngine;
using static Jingyu.ValleyIllustration;

namespace Jingyu
{
    public sealed partial class ValleyTheatre
    {
        static float Beat(float seconds,float begin,float length)=>Ease((seconds-begin)/length);

        static void ContactShade(ValleyIllustration g,float x,float y,float width,float depth,Color shade)
        {
            g.Push(x,y,width,depth);
            g.Glow(0,0,1,shade);
            g.Pop();
        }

        static void RiverIsland(ValleyIllustration g)
        {
            // Broken vertical reflections carry the blue of the water through the tree and bank.
            g.Fill("M -21 1 Q -9 2 7 0 L 18 2 L 10 4 L 1 4 L 4 6 L -18 5 L -12 3 Z",Hex(0x466878,.35f));
            g.Fill("M -11 7 L 2 7 L 6 9 L -9 10 L -6 11 L -19 11 L -16 9 Z",Hex(0x567180,.32f));
            g.Fill("M -10 13 Q -4 12 1 12 L 0 14 L -8 16 L -14 15 Z",Hex(0x617987,.24f));
            g.Shape("M -30 0 Q -23 -2 -18 -6 L -12 -7 L -7 -12 L -1 -14 L 9 -10 L 15 -7 L 22 -6 L 28 -2 L 23 0 L 3 2 L -14 2 Z",Hex(0x748272),Hex(0x4f6166),.80f);
            g.Fill("M -25 0 L -14 -5 L -10 -4 L -3 -12 L 5 -11 L 2 -7 L -4 -6 L -7 -2 Z",Hex(0x9ca08a));
            g.Fill("M -8 1 L -2 -3 L 9 -5 L 20 -4 L 26 -2 L 13 0 Z",Hex(0x535f60));
            g.Shape("M -16 -6 Q -10 -10 -4 -10 L 1 -12 L 11 -9 L 16 -7 Q 2 -9 -6 -6 Z",Hex(0x8e9567),Hex(0x66765e),.55f);
            g.Stroke("M -24 -2 L -19 -4 L -13 -4",Hex(0xc0bda0),.75f);
            g.Stroke("M 11 -6 L 15 -6 L 17 -5",Hex(0xb4b49c),.65f);
            g.Shape("M -11 -8 Q -6 -15 -7 -23 Q -10 -29 -9 -34 L -7 -37 L -5 -36 Q -8 -29 -4 -25 Q -1 -20 -6 -13 L -4 -10 Z",Hex(0x6d654e),Hex(0x4d5650),.75f);
            g.Stroke("M -8 -10 Q -3 -18 -6 -24",Hex(0xab9973),.82f);
            g.Stroke("M -6 -22 Q -3 -29 5 -32",Hex(0x676650),1.5f);
            g.Shape("M -25 -26 Q -24 -34 -19 -36 Q -17 -41 -10 -40 Q -5 -45 2 -40 Q 9 -40 14 -33 Q 14 -28 10 -24 L 8 -20 L 8 -27 L 5 -25 L 2 -20 L 3 -28 L -1 -27 L -4 -22 L -4 -28 L -11 -27 L -15 -19 L -14 -27 L -20 -23 L -20 -27 Z",Hex(0x536e65),Hex(0x4e6763),.64f);
            g.Fill("M -22 -32 Q -20 -37 -14 -36 Q -11 -42 -6 -39 Q -2 -43 3 -39 L 10 -35 Q 6 -37 2 -34 L -2 -35 L -7 -30 L -7 -34 L -15 -31 L -14 -34 Z",Hex(0x839176));
            g.Fill("M -8 -33 Q -4 -37 2 -35 Q 6 -36 11 -32 L 9 -26 L 8 -31 L 5 -29 L 4 -25 L 3 -31 L -1 -30 L -4 -26 L -3 -31 Z",Hex(0x71866c));
            g.Stroke("M -18 -32 Q -21 -27 -22 -23",Hex(0x9ba384),.72f);
            g.Stroke("M 2 -32 Q 0 -29 -1 -26",Hex(0xadb08f),.72f);
            g.Stroke("M -32 2 Q -23 3 -13 2",Hex(0xd2d8d1,.84f),.95f);
            g.Stroke("M -2 3 Q 12 2 21 1",Hex(0xb9cbd0,.83f),.86f);
        }

        static void MooringJetty(ValleyIllustration g)
        {
            for(int j=0;j<3;j++){
                g.Push(-18+j*16,-j);
                g.Fill("M -2 4 L 2 4 L 1 8 L 2 10 L -3 10 L -1 8 Z",Hex(0x5f6970,.52f));
                g.Stroke("M -2 12 L 2 12",Hex(0x71818b,.66f),1.35f);
                g.Shape("M -2 -14 L 2 -15 L 2 4 L 0 6 L -2 5 Z",Hex(0x7d6857),Hex(0x5d5c59),.65f);
                g.Stroke("M 1 -12 L 1 2",Hex(0xb29876),.67f);
                g.Stroke("M -5 5 Q -2 6 3 5",Hex(0xc5d0d1,.8f),.80f);
                g.Pop();
            }
            g.Shape("M -26 -12 L 18 -16 L 24 -13 L -21 -8 Z",Hex(0xaa9170),Hex(0x6f6559),.80f);
            g.Fill("M -21 -8 L 24 -13 L 24 -10 L -21 -5 Z",Hex(0x735f50));
            for(int j=0;j<6;j++){
                g.Push(-20+7*j,-12.1f-.62f*j);
                g.Stroke("M 0 0 L 4 2.7",Hex(0x786a59),.76f);g.Pop();
            }
            g.Stroke("M -21 -8 L 23 -13",Hex(0xc1aa86),.85f);
            g.Shape("M -22 -13 L -23 -28 L -19 -29 L -18 -13 Z",Hex(0x847361),Hex(0x615e56),.64f);
            g.Stroke("M -23 -27 L -19 -28",Hex(0xc0ae8d),1.15f);
            g.Stroke("M -22 -22 L -18 -23",Hex(0xd1b47e),1.1f);
            g.Stroke("M -20 -22 Q -13 -14 -10 -20",Hex(0x8a785f),.91f);
        }

        void FerryPerformance(ValleyIllustration g,float time,float elapsed)
        {
            float travel=celebrating?Beat(elapsed,.38f,2.38f):0;
            bool island=Chosen("island");
            float direction=island?-1:1;
            g.Push(-128,-18,1.05f,1.05f);RiverIsland(g);g.Pop();
            g.Push(113,-4);MooringJetty(g);g.Pop();

            if(Chosen("island")||Chosen("pier")){
                float shore=island?-128:113, surface=island?-14:3;
                g.Push(shore,surface);
                g.Stroke("M -21 3 Q -8 6 6 4",Hex(0xe6e1d3,.69f),1.1f);
                g.Stroke("M 1 7 Q 14 8 23 5",Hex(0xced8db,.86f),.82f);g.Pop();
            }
            float cx=direction*52*travel;
            float cy=-1+Mathf.Sin(time*1.35f)*.7f-4*travel;
            g.Push(cx,cy,celebrating?direction:1,1);
            ContactShade(g,0,9,62,7,Hex(0x465964,.48f));
            g.Fill("M -51 7 Q -28 13 3 11 Q 34 10 46 5 Q 35 13 16 15 L -8 16 L -2 14 L -32 14 L -44 11 Z",Hex(0x6a685f,.44f));
            g.Fill("M -37 17 L -18 17 L -13 16 L -2 17 L -8 19 L -31 19 Z",Hex(0x9e886e,.43f));
            g.Fill("M 8 16 Q 23 14 29 15 L 23 17 L 7 18 Z",Hex(0x6b7480,.37f));
            g.Stroke("M -28 23 Q -20 21 -10 22",Hex(0x908e87,.44f),1.2f);
            g.Stroke("M -4 13 Q 5 12 14 13",Hex(0xc9d2d3,.72f),.92f);
            g.Pop();
            if(travel>0 && travel<1){
                float alpha=Mathf.Sin(travel*Mathf.PI);
                g.Push(cx,cy,direction,1);
                g.Stroke("M -52 2 Q -70 8 -90 4",Alpha(Linen,alpha*.8f),1.6f);
                g.Stroke("M -47 5 Q -61 11 -78 10",Alpha(Celadon,alpha*.84f),.95f);g.Pop();
            }
            g.Push(cx,cy,celebrating?direction:1,1,Mathf.Sin(time*1.04f)*.6f);
            // The stern awning, its tied rope and a painted eye belong to Bo's boat.
            g.Stroke("M -37 -5 L -37 -27",Umber,2.1f);g.Stroke("M -13 -5 L -13 -28",Umber,2.1f);
            g.Shape("M -46 -23 Q -41 -38 -26 -36 Q -17 -37 -7 -27 L -8 -24 Q -28 -29 -46 -23 Z",Reed,Umber,1.1f);
            g.Stroke("M -42 -26 Q -36 -34 -31 -34",Honey,1.1f);
            g.Stroke("M -34 -27 Q -29 -34 -24 -34",Brass,1.0f);
            g.Stroke("M -23 -28 Q -20 -31 -17 -30",Brass,1.0f);
            g.Stroke("M -40 -23 Q -33 -12 -14 -24",Brass,.95f);
            float beat=celebrating?Mathf.Sin(3.4f*Mathf.PI*travel)*Mathf.Sin(Mathf.PI*travel):0;
            float pose=-9+beat*10;
            g.Push(11,-5,.70f,.70f,beat*2);Person(g,Resident.Bo,Mathf.Sin(time*1.48f),pose);g.Pop();
            g.Push(26,-32,1,1,beat*17);
            g.Stroke("M -10 36 L 15 -52",Umber,2.6f);g.Stroke("M -9 33 L 15 -52",Reed,1.15f);
            g.Shape("M -6 21 L -9 24 L -15 39 Q -14 43 -11 43 L -7 40 L -3 25 Z",Brass,Umber,.75f);
            g.Stroke("M 7 -25 L 9 -34",IndigoShade,2.6f);g.Pop();
            g.Shape("M -57 -15 Q -44 -7 -28 -7 L 25 -9 Q 45 -11 54 -21 L 55 -17 Q 49 -5 40 1 Q 18 8 -28 6 Q -46 5 -56 -6 Z",Umber,Ink,1.25f);
            g.Fill("M -53 -10 Q -38 -3 -24 -3 L 28 -5 L 48 -12 Q 39 -5 25 -3 Q -5 1 -32 0 Q -45 -2 -53 -7 Z",Brass);
            g.Fill("M -48 -4 Q -34 4 -14 3 Q 22 4 43 -3 L 39 1 Q 13 8 -27 5 Q -42 4 -48 -4 Z",Hex(0x494848));
            g.Stroke("M -44 -1 Q -13 8 34 0",Hex(0xb09772),.78f);
            g.Stroke("M -32 -3 Q -23 -1 -12 -1",Hex(0xcb9e68),.62f);
            g.Stroke("M 6 -4 Q 21 -3 32 -6",Hex(0xc79c69),.65f);
            g.Ellipse(41,-6,2.6f,2.4f,Linen,12);g.Ellipse(41.6f,-6.2f,1.2f,1.28f,Ink,10);
            g.Stroke("M -51 1 Q -44 7 -30 8",Hex(0xe4ddca,.95f),1.12f);
            g.Stroke("M -25 8 Q -12 9 -4 8",Hex(0xc5cfd0,.90f),.85f);
            g.Stroke("M 17 7 Q 38 6 46 1",Hex(0xe6dbca,.90f),.92f);g.Pop();
        }

        static void SilkKite(ValleyIllustration g,bool swallow,Color trim)
        {
            if(swallow){
                g.Shape("M -24 -21 Q -13 -10 -4 -9 L -2 -18 L 1 -23 L 5 -18 L 4 -10 Q 15 -9 27 -21 Q 24 -5 12 4 L 6 6 L 10 21 L 1 14 L -10 22 L -6 7 Q -17 4 -24 -21 Z",IndigoShade,Ink,1.2f);
                g.Fill("M -19 -15 Q -12 -6 -4 -5 L -4 0 Q -13 -1 -19 -15 Z",Linen);
                g.Fill("M 6 -5 Q 16 -7 22 -13 Q 17 -2 6 1 Z",Linen);
                g.Shape("M -4 -8 Q 1 -12 5 -7 Q 6 -2 2 4 L -1 8 L -4 0 Z",Vermilion,Umber,.75f);
                g.Stroke("M -2 10 L -7 17",Honey,.85f);g.Stroke("M 3 10 L 8 16",Honey,.85f);
                g.Ellipse(2,-17,1.1f,1.1f,Linen,10);
                g.Stroke("M -21 -17 Q -13 -11 -7 -9",Brass,.8f);
            }else{
                g.Shape("M -4 -13 Q 5 -19 14 -11 L 19 -8 Q 24 0 20 7 Q 11 17 -1 13 Q -9 12 -12 5 L -22 12 L -25 6 L -21 0 L -26 -9 L -22 -13 L -12 -4 Q -10 -11 -4 -13 Z",Vermilion,Umber,1.25f);
                g.Shape("M -4 -12 Q -8 -20 -3 -21 Q 6 -21 9 -14 Z",Brass,Umber,.8f);
                g.Shape("M -2 12 L -6 20 Q 3 19 6 13 Z",Brass,Umber,.75f);
                g.Fill("M 2 -12 Q 13 -15 17 -8 Q 9 -10 6 -6 Z",Honey);
                g.Stroke("M 8 -10 Q 2 0 8 10",Umber,1.35f);
                g.Stroke("M -6 -6 Q -2 -4 -5 0 Q -1 0 -3 4",Reed,1.1f);
                g.Stroke("M 1 -5 Q 4 -4 1 0 Q 4 0 1 4",Reed,1.1f);
                g.Ellipse(14,-4,3.8f,3.8f,Linen,14);g.Ellipse(15,-3.8f,1.8f,2.2f,Ink,12);
                g.Stroke("M 16 5 Q 19 5 21 3",Umber,.95f);
            }
            g.Stroke("M 0 14 Q -2 24 5 28 Q 9 31 5 36",trim,1.0f);
            g.Shape("M 4 27 L 0 24 L -1 29 L 4 28 L 8 31 L 9 26 Z",trim,Umber,.55f);
        }

        void KitePerformance(ValleyIllustration g,float time,float elapsed)
        {
            float breath=Mathf.Sin(time*1.55f);
            float move=celebrating?Beat(elapsed,.22f,2.3f):0;
            bool high=Chosen("flies"),fish=Chosen("fish_kite");
            bool ready=(high||Chosen("reels")) && (fish||Chosen("swallow_kite"));
            // A willow hoop cradle lets the child see both designs before making a choice.
            g.Push(-88,-1);
            g.Stroke("M -22 -2 L -13 -30 L 5 -2",Umber,2.5f);g.Stroke("M 5 -2 L 15 -29 L 24 -2",Umber,2.4f);
            g.Stroke("M -16 -28 L 18 -30",Brass,2.8f);g.Stroke("M -23 -1 Q 0 -4 25 -1",Reed,1.2f);
            if(!ready||fish){g.Push(-9,-16,.53f,.53f,-14);SilkKite(g,true,Brass);g.Pop();}
            if(!ready||!fish){g.Push(10,-16,.50f,.50f,13);SilkKite(g,false,Reed);g.Pop();}
            g.Pop();

            Shadow(g,-12,1,22,3);
            float forearm=celebrating?Mathf.Lerp(-12,high?-32:3,move):-12;
            g.Push(-13,0,.98f,.98f,move*(high?-2:1.5f));
            Person(g,Resident.Mei,breath,forearm);g.Pop();
            float handX=8,handY=high?-46-move*9:-41+move*3;
            g.Push(handX,handY,1,1,-17+breath*1.6f);
            g.Shape("M -4 -5 L 3 -5 L 5 4 L -3 4 Z",Brass,Umber,.8f);
            g.Stroke("M -5 -5 L 5 -6",Reed,2.25f);g.Stroke("M -5 5 L 7 4",Reed,2.25f);g.Pop();

            if(!ready){
                g.Push(64,-3,1,1,-5);g.Stroke("M 0 0 L 0 -75",Umber,2.3f);
                g.Shape("M 0 -73 Q 11 -73 18 -78 Q 31 -82 40 -79 Q 26 -75 25 -69 Q 13 -64 0 -66 Z",Alpha(Vermilion,.91f),Umber,.85f);
                g.Stroke("M 3 -70 Q 16 -70 26 -75",Reed,1f);g.Pop();return;
            }
            // Letting out string carries the kite skyward. Reeling starts in the air and finishes in reach.
            float fromX=high?28:94,fromY=high?-52:-119;
            float x=Mathf.Lerp(fromX,high?109:25,move)+Mathf.Sin(time*1.24f)*(.7f+move*(high?3.5f:.35f));
            float y=Mathf.Lerp(fromY,high?-138:-52,move)+Mathf.Sin(time*1.42f)*(.5f+move*(high?2.2f:.25f));
            g.Thread(new Vector2(handX+3,handY),new Vector2((handX+x)*.5f,(handY+y)*.5f+11+5*(1-move)),new Vector2(x,y+4),Alpha(Ink,.89f),1.05f);
            g.Push(x,y,.95f,.95f,Mathf.Sin(time*1.1f)*3+Mathf.Sin(move*4.8f)*6);SilkKite(g,!fish,fish?Vermilion:Brass);g.Pop();
        }

        static void Cup(ValleyIllustration g,bool tea,float warmth)
        {
            if(tea){
                g.Shape("M -8 -3 Q -7 2 -4 6 L 4 6 Q 7 3 9 -3 Z",Celadon,Ink,.85f);
                g.Ellipse(.5f,-3.2f,8.5f,2.65f,Linen,18);g.Ellipse(.5f,-3.3f,6.6f,1.7f,Hex(0xb98638),18);
                g.Stroke("M -4 6 L 4 6",Teal,1.35f);
                for(int i=0;i<2;i++){
                    g.Push(-3+i*5,-5-i*1.2f,1,.75f+warmth*.16f);
                    g.Stroke("M 0 0 Q 3 -5 0 -9 Q -2 -12 1 -16",Alpha(Linen,.9f),1.1f);g.Pop();
                }
            }else{
                g.Shape("M -6 -7 Q -1 -9 6 -7 L 5 6 Q 0 8 -5 6 Z",Hex(0xc3dfdb),IndigoShade,.95f);
                g.Fill("M -5 -2 Q 0 -1 5 -2 L 3.8 5 Q 0 6 -3.8 5 Z",Hex(0x82b9c9));
                g.Ellipse(0,-6.7f,5.1f,1.35f,Blue,14);g.Stroke("M -3 -5 L -2 3",Linen,.85f);
            }
        }

        static void Teapot(ValleyIllustration g)
        {
            g.Shape("M -7 -11 Q -19 -17 -19 -6 Q -19 0 -12 0 L -10 -3 Q -15 -3 -16 -7 Q -16 -12 -9 -8 Z",Umber,Ink,.8f);
            g.Shape("M -12 1 Q -16 -6 -10 -12 Q -6 -16 3 -16 Q 10 -15 11 -8 L 16 -12 L 18 -16 L 21 -15 L 19 -7 L 12 -1 Q 11 5 3 6 Q -7 7 -12 1 Z",Hex(0xb26d48),Umber,1.1f);
            g.Ellipse(0,-14,8,2,Brass,16);g.Ellipse(0,-17,2,2,Umber,12);
            g.Shape("M -7 -6 Q -6 -10 -1 -10 Q -2 -7 -7 -6 Z",Reed,Umber,.6f);
            g.Stroke("M -11 1 Q 1 7 9 0",Vermilion,.95f);
        }

        static void TeaStool(ValleyIllustration g,float x,float facing)
        {
            g.Push(x,0,facing,1);
            ContactShade(g,2,6,26,4,Hex(0x302427,.58f));
            g.Fill("M -15 -3 L -12 -3 L -14 5 L -17 5 Z",Hex(0x6d493b));
            g.Fill("M 11 -3 L 14 -3 L 16 4 L 13 4 Z",Hex(0x6d493b));
            g.Stroke("M -13 2 L 14 1",Hex(0x684639),1.75f);
            g.Shape("M -22 -3 L -16 -6 L 15 -7 L 21 -4 L 16 -1 L -16 0 Z",Hex(0xa77b5d),Hex(0x58423a),.8f);
            g.Fill("M -17 0 L 16 -1 L 14 2 L -16 3 Z",Hex(0x774d39));
            g.Shape("M -17 1 L -13 1 L -14 7 L -17 7 Z",Hex(0x95684d),Hex(0x5c4238),.64f);
            g.Shape("M 12 0 L 16 -1 L 17 6 L 14 6 Z",Hex(0x93654d),Hex(0x5c4238),.64f);
            g.Stroke("M -17 0 L -9 .1",Hex(0xc69b71),.78f);g.Pop();
        }

        static void TeaTable(ValleyIllustration g)
        {
            Color edge=Hex(0x573f37),walnut=Hex(0x855640),lightWood=Hex(0xbd8b64);
            // The back feet fall behind the front pair and their stretcher; the apron clears the floor.
            g.Shape("M -54 -18 L -49 -18 L -50 -4 L -55 -4 Z",Hex(0x684b3d),edge,.67f);
            g.Shape("M 48 -18 L 53 -18 L 55 -5 L 51 -4 Z",Hex(0x684b3d),edge,.67f);
            g.Shape("M -62 -15 L -55 -15 L -57 -.4 L -60 3 L -65 3 L -63 0 Z",walnut,edge,.76f);
            g.Shape("M 54 -15 L 60 -15 L 61 -2 L 64 1 L 63 3 L 57 3 Z",walnut,edge,.76f);
            g.Stroke("M -60 -10 L -61 0",lightWood,.91f);
            g.Stroke("M 58 -10 L 59 .3",lightWood,.78f);
            g.Shape("M -73 -19 L -61 -26 L 63 -26 L 75 -19 L 68 -14 L -68 -14 Z",Hex(0xaf7756),edge,.92f);
            g.Fill("M -67 -15 L 68 -15 L 64 -10 L 58 -9 Q 55 -14 50 -11 L 46 -9 L -47 -9 L -52 -12 Q -59 -13 -61 -9 L -65 -10 Z",Hex(0x78503d));
            g.Stroke("M -68 -14.5 L 68 -14.5",Hex(0xc38d62),1.12f);
            g.Stroke("M -60 -21 Q -47 -23 -40 -22",Hex(0xc79570),.72f);
            g.Stroke("M 41 -18 Q 53 -20 65 -20",Hex(0x8e604b),.73f);
            g.Stroke("M -45 -11.2 L 45 -11.2",Hex(0xac7551),.7f);
        }

        void TeaPerformance(ValleyIllustration g,float time,float elapsed)
        {
            bool left=Chosen("to_bo"),tea=Chosen("tea");
            float give=celebrating?Beat(elapsed,.25f,1.6f):0;
            float accept=celebrating?Beat(elapsed,1.45f,.68f):0;
            float direction=left?-1:1,breath=Mathf.Sin(time*1.42f);
            // Indigo Bo always sits left and red-clad Mei right. No seat swaps between attempts.
            float anX=direction*give*26;
            ContactShade(g,4,1,77,8,Hex(0x362329,.54f));
            ContactShade(g,-62,3,7,1.8f,Hex(0x362329,.58f));
            ContactShade(g,60,3,7,1.8f,Hex(0x362329,.58f));
            ContactShade(g,anX,-3,20,2.4f,Hex(0x42322e,.55f));
            TeaStool(g,-87,1);TeaStool(g,89,-1);
            g.Push(-87,0,.77f,.77f,accept*(left?4:0));Person(g,Resident.Bo,breath,left?-22*accept:-2,true);g.Pop();
            g.Push(89,0,-.8f,.8f,-accept*(!left?4:0));Person(g,Resident.Mei,-breath,left?-3:-24*accept,true);g.Pop();
            g.Push(anX,-4,(Chosen("to_bo")||Chosen("to_mei"))?direction*.94f:.94f,.94f);
            Person(g,Resident.An,breath,-18*give);g.Pop();
            TeaTable(g);
            g.Shape("M -18 -25 L 19 -25 L 26 -19 L -23 -19 Z",Teal,Ink,.75f);
            g.Stroke("M -16 -23 L 19 -23",Celadon,.75f);g.Push(0,-27,.73f,.73f);Teapot(g);g.Pop();
            if(!celebrating&&(tea||Chosen("water"))){
                g.Push(tea?-33:32,-17);
                g.Ellipse(0,0,13,2.5f,Brass,22);g.Ellipse(0,-.8f,10,1.3f,Linen,22);g.Pop();
            }
            if(!celebrating||!tea){g.Push(-33,-23,.84f,.84f);Cup(g,true,breath);g.Pop();}
            if(!celebrating||tea){g.Push(32,-24,.87f,.87f);Cup(g,false,breath);g.Pop();}
            if(celebrating){
                float lift=Beat(elapsed,0,.65f),pass=Beat(elapsed,.35f,1.35f);
                float origin=tea?-33:32;
                float x=Mathf.Lerp(origin,direction*69,pass);
                float y=-23-14*lift-8*Mathf.Sin(pass*Mathf.PI)+3*accept;
                g.Push(x,y,.93f,.93f);Cup(g,tea,breath);g.Pop();
            }
        }

        static readonly Vector2[] DipperStars={
            new Vector2(-30,7),new Vector2(-19,-1),new Vector2(-8,-2),
            new Vector2(1,-11),new Vector2(18,-12),new Vector2(15,2),new Vector2(3,3)
        };
        static void Star(ValleyIllustration g,float x,float y,float radius,Color color)
        {
            g.Push(x,y,radius,radius);
            g.Fill("M 0 -1 L .22 -.24 L 1 0 L .22 .24 L 0 1 L -.22 .24 L -1 0 L -.22 -.24 Z",color);g.Pop();
        }
        static void Dipper(ValleyIllustration g,float reveal,float light,Color ink)
        {
            for(int i=0;i<7;i++){
                float t=Mathf.Clamp01(reveal*7-i);
                Vector2 a=DipperStars[i];
                if(i>0&&t>0){
                    Vector2 b=DipperStars[i-1],dest=Vector2.Lerp(b,a,t);
                    g.Thread(b,(b+dest)*.5f,dest,Alpha(ink,.75f),.95f,2);
                }
                if(t<=0)continue;
                g.Glow(a.x,a.y,5.5f*t,Alpha(ink,.45f));
                Star(g,a.x,a.y,(2.3f+.3f*light)*t,ink);
            }
            if(reveal>.9f){
                Vector2 a=DipperStars[6],b=Vector2.Lerp(a,DipperStars[3],Mathf.Clamp01((reveal-.9f)*10));
                g.Thread(a,(a+b)*.5f,b,Alpha(ink,.75f),.95f,2);
            }
        }

        static void Footbridge(ValleyIllustration g)
        {
            Color mortar=Hex(0x2d3650), stone=Hex(0x5c6781),cutEdge=Hex(0x838ca2),shade=Hex(0x192139,.64f);
            ContactShade(g,-75,26,34,6,shade);ContactShade(g,76,21,30,5,shade);
            ContactShade(g,0,25,84,8,Hex(0x222944,.31f));
            // An open arch lets the original flagstone brushwork continue beneath the span.
            g.Shape("M -94 5 Q -58 -1 -26 -12 Q 1 -21 26 -15 Q 61 -6 89 0 L 91 19 L 73 21 Q 59 19 46 8 Q 36 -1 16 -4 Q -10 -10 -31 2 Q -50 12 -61 24 L -82 27 L -95 23 Z",stone,mortar,1.05f);
            g.Fill("M -94 7 L -81 10 L -81 26 L -94 23 Z",Hex(0x414c69));
            g.Fill("M -80 18 L -67 15 L -63 19 L -69 23 L -80 25 Z",Hex(0x56617c));
            g.Fill("M 71 8 L 88 4 L 90 18 L 76 20 Z",Hex(0x4c5975));
            g.Fill("M -94 5 Q -55 -2 -25 -12 Q 3 -20 27 -14 Q 62 -5 89 0 L 85 5 Q 49 -1 25 -9 Q -1 -15 -25 -7 Q -60 6 -94 11 Z",Hex(0x747f98));
            g.Stroke("M -91 6 Q -57 0 -29 -9",Hex(0x9499a7),.76f);
            g.Stroke("M 20 -13 Q 49 -6 76 -.8",Hex(0x9194a2),.72f);
            g.Stroke("M -61 23 Q -36 -5 -12 -7 Q 17 -16 47 7 Q 61 19 73 20",cutEdge,1.45f);
            g.Stroke("M -64 17 L -69 12",mortar,.80f);g.Stroke("M -48 5 L -52 0",mortar,.82f);
            g.Stroke("M -29 -3 L -30 -9",mortar,.78f);g.Stroke("M -9 -8 L -9 -14",mortar,.80f);
            g.Stroke("M 12 -8 L 13 -15",mortar,.79f);g.Stroke("M 30 -4 L 34 -9",mortar,.80f);
            g.Stroke("M 48 5 L 54 0",mortar,.84f);g.Stroke("M 62 13 L 67 8",mortar,.82f);
            g.Stroke("M -79 16 L -73 15 L -70 15",Hex(0x8c8d99),.65f);
            g.Stroke("M 71 9 L 77 9 L 83 7",Hex(0x777e91),.73f);
            for(int i=-3;i<=3;i++){
                float x=i*27,y=-15+Mathf.Abs(i)*5;
                g.Push(x,y);
                g.Shape("M -3 0 L -3 -2 L -2 -3 L -2 -16 L -3 -18 L -3 -20 L 2 -21 L 4 -19 L 2 -17 L 2 -3 L 3 -2 L 3 0 Z",Hex(0x727c94),mortar,.71f);
                g.Stroke("M -.5 -15 L -.5 -3",Hex(0x9297a5),.72f);
                g.Shape("M -3 -21 L -3 -23 L 0 -25 L 2 -24 L 3 -22 L 1 -20 Z",Hex(0x8d90a0),mortar,.64f);g.Pop();
            }
            g.Stroke("M -84 -17 Q -42 -30 -2 -33 Q 23 -34 51 -24 L 83 -18",Hex(0x878ea3),2.1f);
            g.Stroke("M -85 -14 Q -42 -27 -2 -30 Q 24 -31 51 -21 L 83 -15",Hex(0x495470),1.2f);
        }

        static void Rooftop(ValleyIllustration g)
        {
            Color dark=Hex(0x293449),mortar=Hex(0x414b67),edge=Hex(0x8c91a3);
            ContactShade(g,-3,27,93,9,Hex(0x19203a,.57f));
            ContactShade(g,57,23,26,5,Hex(0x1b2743,.48f));
            g.Shape("M -85 4 L -75 -9 L 57 -13 L 76 -3 L 79 24 L -73 30 Z",Hex(0x525b75),dark,1.10f);
            g.Fill("M -85 4 L -73 10 L -72 29 L -80 25 Z",Hex(0x38445f));
            g.Fill("M -66 12 L 72 3 L 74 9 L -66 18 Z",Hex(0x3c465e));
            g.Fill("M -59 17 L -48 16 L -46 28 L -60 29 Z",Hex(0x2b354d));
            g.Fill("M 40 14 L 54 13 L 56 24 L 40 26 Z",Hex(0x2b354d));
            g.Stroke("M -40 22 L -9 20 L -7 25",mortar,.80f);
            g.Stroke("M 3 23 L 29 22 L 30 18",mortar,.80f);
            g.Stroke("M -63 28 L -48 27",Hex(0x777c91),.70f);
            g.Shape("M -81 -7 L -58 -17 L 67 -21 L 80 -13 L 72 -5 L -67 3 Z",Hex(0x747e97),mortar,1);
            g.Stroke("M -53 -10 L -33 -11 L -27 -15",Hex(0x5e6880),.78f);
            g.Stroke("M 10 -15 L 39 -16",Hex(0x9596a0),.72f);
            g.Shape("M -99 1 Q -88 6 -71 -4 L 73 -12 Q 86 -10 95 -20 L 94 -12 Q 85 -2 74 1 L -69 12 Q -87 15 -99 4 Z",Hex(0x424e6b),dark,.95f);
            g.Stroke("M -96 3 Q -87 10 -71 2 L 74 -8 Q 85 -8 94 -16",edge,1.1f);
            for(int i=0;i<13;i++){
                g.Push(-68+i*11,2-i*.78f);
                g.Stroke("M 0 0 L -2 6",Hex(0x717c96),1.45f);
                g.Ellipse(-2,6,2.1f,1.35f,Hex(0x7d859a),10);g.Pop();
            }
            for(int i=0;i<5;i++){
                g.Push(-62+i*30,-16-i*.8f);
                g.Shape("M -2 0 L -2 -14 L -4 -15 L -3 -18 L 3 -18 L 4 -16 L 2 -14 L 2 0 Z",Hex(0x69728a),mortar,.75f);
                g.Ellipse(0,-19.5f,1.9f,1.9f,Hex(0x95909a),10);g.Pop();
            }
            g.Stroke("M -65 -29 L 60 -34",edge,1.75f);
        }
        static void StarDesk(ValleyIllustration g,bool moon,bool dipper)
        {
            g.Push(-66,0);
            Shadow(g,0,0,32,3);
            g.Stroke("M -21 0 L -17 -31",Umber,3.8f);g.Stroke("M 23 -1 L 17 -34",Umber,3.8f);
            g.Shape("M -32 -31 L 24 -36 L 37 -30 L -21 -24 Z",Umber,IndigoShade,1.05f);
            g.Shape("M -29 -33 Q -12 -39 -2 -35 Q 8 -40 25 -39 L 32 -33 Q 8 -30 0 -29 Q -10 -32 -22 -28 Z",Linen,Brass,.9f);
            g.Stroke("M -3 -35 L 0 -29",Umber,.85f);g.Stroke("M -22 -33 L -10 -35",Brass,.75f);
            if(moon)g.Shape("M 12 -37 Q 8 -34 14 -33 Q 9 -31 7 -34 Q 6 -37 12 -37 Z",IndigoShade,Umber,.55f);
            else if(dipper){g.Push(14,-35,.22f,.13f);Dipper(g,1,0,IndigoShade);g.Pop();}
            else g.Stroke("M 4 -33 L 8 -35 L 11 -34 L 18 -37",Indigo,.75f);
            g.Pop();
        }

        void ObservatoryPerformance(ValleyIllustration g,float time,float elapsed)
        {
            bool bridge=Chosen("bridge"),moon=Chosen("moon");
            float walk=celebrating?Beat(elapsed,.08f,1.35f):0;
            float look=celebrating?Beat(elapsed,.95f,.65f):0;
            float reveal=celebrating?Beat(elapsed,1.4f,1.18f):0;
            float side=bridge?-1:1;
            if(!celebrating)StarDesk(g,moon,Chosen("dipper"));
            else{
                float unfold=Beat(elapsed,.06f,.8f);
                if(unfold>.005f){
                    g.Push(side*(bridge?65:66),4,unfold,unfold);
                    if(bridge)Footbridge(g);else Rooftop(g);
                    g.Pop();
                }
            }
            float x=Mathf.Lerp(0,side*(bridge?66:65),walk);
            float foot=-(bridge?12:10)*walk-3*Mathf.Abs(Mathf.Sin(walk*3*Mathf.PI));
            Shadow(g,x,foot+1,19,2.4f);
            g.Push(x,foot,side*.84f,.84f);
            Person(g,Resident.Yue,Mathf.Sin(time*1.2f),-6-look*43);
            if(look>.01f){
                g.Push(12,-54-look*18,1,1,-23-look*14);
                g.Shape("M 0 -2 L 6 -2.5 L 7 -4 L 29 -5 L 32 -6 L 33 4 L 8 4 L 7 2 L 0 2 Z",Brass,IndigoShade,1);
                g.Stroke("M 10 -3 L 29 -4",Honey,1.1f);g.Stroke("M 31 -5 L 32 4",Celadon,2);
                g.Pop();
            }
            g.Pop();
            if(reveal<=0)return;
            float celestialX=side*(bridge?114:111);
            g.Push(celestialX,-158,1,1);
            if(moon){
                g.Glow(0,0,31*reveal,Alpha(Honey,.37f*reveal));
                g.Push(0,0,reveal,reveal,-14);
                g.Shape("M 4 -18 Q -14 -14 -15 1 Q -14 14 -2 18 Q 10 22 19 11 Q 5 16 -2 6 Q -10 -5 4 -18 Z",Linen,Honey,1);
                g.Stroke("M -11 6 Q -7 16 3 16",Brass,.8f);g.Pop();
                Star(g,17,-11,2.1f*reveal,Honey);
            }else Dipper(g,reveal,Mathf.Sin(time*1.6f),Linen);
            g.Pop();
        }
    }
}
