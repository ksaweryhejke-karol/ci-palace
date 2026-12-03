using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal enum InkAvatarView { Front, Side, Back }

    internal static class InkAvatars
    {
        internal sealed class Look
        {
            internal readonly string Name,Description,Coat;
            internal readonly Color Skin,Hair,Cloth,Trim,Scarf,Trousers;

            internal Look(string name,string description,string coat,string skin,string hair,string cloth,
                string trim,string scarf,string trousers)
            {
                Name=name;Description=description;Coat=coat;
                Skin=Hex(skin);Hair=Hex(hair);Cloth=Hex(cloth);Trim=Hex(trim);Scarf=Hex(scarf);Trousers=Hex(trousers);
            }
        }

        static readonly Look[] Looks={
            new("Ren","Straw hat and jade scarf","M -14 11 Q -16 3 -12 -5 Q -8 -12 0 -12 Q 12 -12 15 -2 L 17 10 Q 7 15 0 13 Q -7 16 -14 11 Z",
                "D09773","473530","A14D44","E8B379","438B83","456471"),
            new("Mei","Plum blossoms and a silk shawl","M -10 -10 Q 0 -15 10 -10 L 13 0 L 19 13 Q 10 18 2 15 Q -9 18 -18 13 L -12 -1 Z",
                "E1AB90","3F3040","805885","D8A5AD","91C1BB","4B546D"),
            new("Tao","River hood and a travel flask","M -16 -3 Q -11 -14 1 -12 Q 12 -14 17 -4 L 17 8 L 13 14 L 6 12 L 0 15 L -8 12 L -17 13 Z",
                "AB704E","302A2D","306978","A5CCC4","6B9E91","466D76"),
            new("Shu","Scholar’s cap and rolled scrolls","M -10 -11 L 10 -11 Q 15 -6 15 0 L 13 16 Q 9 18 2 17 L 0 15 L -2 17 Q -10 18 -14 16 L -14 0 Q -13 -6 -10 -11 Z",
                "C79171","373139","C6B799","EADDC1","5C7180","64717B"),
            new("Lian","Lacquered braid and seed basket","M -11 -11 Q -2 -16 10 -11 L 13 -2 L 19 10 L 13 11 L 15 15 L 3 17 L 0 13 L -4 17 L -15 15 L -13 11 L -19 11 L -12 -3 Z",
                "BC825D","302934","54765C","BFC58B","D49E57","58726D"),
            new("Feng","Wind-worn cape and a compass","M -14 -9 Q -5 -13 8 -11 L 15 -6 L 15 3 L 19 12 L 7 10 L 3 15 L -5 12 L -17 14 L -16 0 Z",
                "CA896A","624136","775044","DC9A66","71969D","5E626F")
        };

        internal static int Count=>Looks.Length;
        internal static string Name(int avatar)=>At(avatar).Name;
        internal static string Description(int avatar)=>At(avatar).Description;
        internal static Look At(int avatar)=>Looks[Mathf.Clamp(avatar,0,Looks.Length-1)];
    }

    internal sealed class InkAvatarPreview : MaskableGraphic
    {
        int avatar;
        InkAvatarView orientation;
        bool still,walking;
        float refreshed;

        internal void Initialize(int selected,bool quiet,int view)
        {
            still=quiet;
            avatar=Mathf.Clamp(selected,0,InkAvatars.Count-1);
            orientation=(InkAvatarView)Mathf.Clamp(view,0,2);
            raycastTarget=false;
        }

        internal void SetView(int view)
        {
            var next=(InkAvatarView)Mathf.Clamp(view,0,2);
            if(next==orientation)return;
            orientation=next;
            SetVerticesDirty();
        }

        internal void SetAvatar(int selected)
        {
            int next=Mathf.Clamp(selected,0,InkAvatars.Count-1);
            if(next==avatar)return;
            avatar=next;
            SetVerticesDirty();
        }

        internal void SetWalking(bool moving)
        {
            if(walking==moving)return;
            walking=moving;
            SetVerticesDirty();
        }

        void Update()
        {
            if(still || Time.unscaledTime-refreshed<1f/24)return;
            refreshed=Time.unscaledTime;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect=rectTransform.rect;
            var matrix=Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),Quaternion.identity,new Vector3(1,-1,1));
            var g=new ValleyIllustration(mesh,matrix,Mathf.Abs(rectTransform.lossyScale.x));
            float scale=Mathf.Min(rect.width/78,rect.height/71);
            g.Push(rect.width*.5f,rect.height*.5f+10*scale,scale,scale);
            InkArt.PaintAvatarPreview(g,avatar,orientation,still?0:Time.unscaledTime,walking && !still);
            g.Pop();
        }
    }

    internal sealed partial class InkArt
    {
        internal static InkAvatarPreview MountAvatarPreview(RectTransform host,int avatar,bool still,int orientation=0)
        {
            var preview=host.gameObject.AddComponent<InkAvatarPreview>();
            preview.Initialize(avatar,still,orientation);
            return preview;
        }

        internal static void PaintAvatarPreview(ValleyIllustration g,int avatar,InkAvatarView view,float time,bool walking)
        {
            var pose=new TravelerPose();
            if(walking)
            {
                float swing=Mathf.Sin(time*10.4f);
                float stride=view==InkAvatarView.Side?4.8f:1.75f;
                pose.NearBoot=new Vector2(swing*stride,-Mathf.Max(0,swing)*4.5f);
                pose.FarBoot=new Vector2(-swing*stride,-Mathf.Max(0,-swing)*4.5f);
                pose.BodyY=-Mathf.Abs(swing)*1.70f;
                pose.Motion=Mathf.Abs(swing)*.74f;
                pose.Cloth=pose.Motion*.41f;
                pose.Lean=view==InkAvatarView.Side?2.8f*pose.Motion:swing*1.6f;
            }
            DrawAvatar(g,pose,view,avatar,false,time);
        }

        static void DrawAvatar(ValleyIllustration g,TravelerPose pose,InkAvatarView view,int avatar,bool lit,float time)
        {
            var look=InkAvatars.At(avatar);
            bool side=view==InkAvatarView.Side;
            float breathe=Mathf.Sin(time*2.35f)*.51f;
            float body=pose.BodyY+breathe;
            float spread=side?5.7f:7.8f;
            float shade=1-Mathf.Clamp01(pose.Lift*.026f);
            var contour=Color.Lerp(Night,look.Hair,.25f);
            g.Ellipse(side?3:1.3f,18,24+pose.Lift*.19f,6.1f,Alpha(Night,.21f*shade),24);
            g.Ellipse(1.6f,17.6f,14.7f,3.8f,Alpha(Night,.43f*shade),20);
            if(lit)g.Glow(17,7-pose.Lift,37,Alpha(Gold,.34f));
            g.Push(0,-pose.Lift);
            DrawAvatarBoot(g,new Vector2(-spread,6+body),new Vector2(-spread,16)+pose.FarBoot,
                look,contour,view,false);
            DrawAvatarBoot(g,new Vector2(spread*.90f,6+body),new Vector2(spread*.90f,16)+pose.NearBoot,
                look,contour,view,true);
            g.Push(pose.Effort*2,body,1-pose.Stretch*.55f,1+pose.Stretch,pose.Lean);
            DrawAvatarCloth(g,look,avatar,view,pose.Cloth,pose.Motion,time,contour);
            float swing=pose.NearBoot.y-pose.FarBoot.y;
            DrawAvatarSleeve(g,-1,view,look,contour,swing*.8f-pose.Cloth*4,false,time);
            g.Push(0,0,side?.89f:1,1);
            DrawAvatarCoat(g,look,avatar,view,contour);
            DrawAvatarEquipment(g,look,avatar,view,contour);
            g.Pop();
            DrawAvatarFace(g,look,avatar,view,pose.Cloth,time,contour);
            DrawAvatarSleeve(g,1,view,look,contour,-swing*1.1f+pose.Cloth*3-pose.Effort*29,lit,time);
            g.Pop();
            g.Pop();
        }

        static void DrawAvatarBoot(ValleyIllustration g,Vector2 hip,Vector2 foot,InkAvatars.Look look,Color contour,
            InkAvatarView view,bool near)
        {
            float side=view==InkAvatarView.Side?2.5f:near?.7f:-.7f;
            Vector2 knee=Vector2.Lerp(hip,foot,.54f)+new Vector2(side,-.4f);
            g.Thread(hip,knee,foot,contour,7.5f,8);
            g.Thread(hip,knee,foot,Color.Lerp(look.Trousers,contour,near?.12f:.32f),5.4f,8);
            g.Push(foot.x,foot.y,1,1,view==InkAvatarView.Side?Mathf.Clamp((foot.y-16)*2,-18,12):0);
            var leather=Color.Lerp(look.Hair,look.Trousers,near?.31f:.20f);
            string shape=view==InkAvatarView.Side?"M -4 -4 L 2 -4 Q 4 -1 7 0 L 8 3 Q 5 5 -5 3 Z":
                "M -4 -4 Q 0 -6 4 -4 L 4.5 0 Q 7 4 0 4 Q -6 4 -5 1 Z";
            g.Shape(shape,leather,contour,.82f);
            g.Stroke(view==InkAvatarView.Side?"M -4 2 Q 1 4 7 2":"M -4 1 Q 0 3 4 1",Alpha(look.Trim,.65f),.72f);
            if(view==InkAvatarView.Front)g.Stroke("M -2 -2 L 2 -2",Alpha(Pale,.57f),.64f);
            g.Pop();
        }

        static void DrawAvatarCloth(ValleyIllustration g,InkAvatars.Look look,int avatar,InkAvatarView view,
            float cloth,float motion,float time,Color contour)
        {
            bool broad=avatar is 1 or 5;
            float flutter=Mathf.Sin(time*3.2f+avatar*.49f)*5+cloth*24+motion*9;
            float shoulder=view==InkAvatarView.Side?-7:-3;
            g.Push(shoulder,-9,1,1,flutter);
            string sweep=broad?"M 6 0 Q -7 -2 -16 -1 Q -24 0 -31 6 L -26 9 L -26 15 Q -19 11 -14 12 Q -4 15 4 8 Z":
                "M 4 0 Q -7 2 -15 -3 Q -24 -8 -31 -2 L -28 2 L -30 5 Q -22 2 -16 6 Q -5 9 4 5 Z";
            g.Shape(sweep,Color.Lerp(look.Scarf,contour,.22f),contour,.68f);
            g.Stroke(broad?"M -28 7 Q -23 2 -15 4 Q -4 6 2 3":"M -28 -1 Q -21 -3 -15 1 Q -6 5 3 2",
                Alpha(Color.Lerp(look.Scarf,Pale,.48f),.85f),1.08f);
            g.Pop();
            if(view!=InkAvatarView.Front)
            {
                g.Push(-2,-6,1,1,-flutter*.63f+11);
                g.Shape("M 1 -2 Q 5 -1 6 4 Q 11 8 16 6 L 13 12 Q 6 12 3 8 L -1 3 Z",look.Scarf,contour,.66f);
                g.Stroke("M 2 0 Q 6 6 11 8",Alpha(Pale,.50f),.69f);
                g.Pop();
            }
        }

        static void DrawAvatarCoat(ValleyIllustration g,InkAvatars.Look look,int avatar,InkAvatarView view,Color contour)
        {
            var dark=Color.Lerp(look.Cloth,contour,.37f);
            var light=Color.Lerp(look.Cloth,look.Trim,.43f);
            g.Shape(look.Coat,look.Cloth,contour,1.12f);
            g.Fill("M -11 -6 Q -5 -9 -4 -4 Q -3 3 -6 11 L -13 12 Q -16 5 -11 -6 Z",Alpha(dark,.73f));
            g.Fill("M 3 -9 Q 10 -9 12 -4 L 15 10 Q 9 13 4 12 Q 8 3 3 -9 Z",Alpha(light,.68f));
            g.Stroke("M -11 8 Q -5 12 -1 11 Q 6 13 12 8",look.Trim,1.26f);
            g.Stroke("M -11 6 Q -6 9 -1 9 Q 6 10 11 6",Alpha(Pale,.42f),.59f);
            if(view==InkAvatarView.Back)
            {
                g.Shape("M -10 -9 Q 0 -13 10 -9 L 7 -4 Q 2 -2 -2 -4 L -8 -5 Z",look.Scarf,contour,.66f);
                g.Stroke("M 0 -3 L 1 11",Alpha(contour,.56f),.82f);
            }
            else
            {
                g.Fill("M -8 -9 L -2 -5 L 6 -10 L 9 -6 L 0 1 L -4 -1 L -11 -6 Z",look.Scarf);
                g.Stroke("M -8 -8 L -2 -4 L 6 -8",Alpha(Pale,.60f),.85f);
                g.Stroke("M 1 0 Q 2 5 0 10",Alpha(contour,.50f),.8f);
                g.Ellipse(3,3,1.6f,1.3f,look.Trim,10);
            }
            if(avatar is 1 or 4)
            {
                g.Stroke("M -11 3 Q -7 6 -5 5",Alpha(light,.85f),.82f);
                g.Stroke("M 7 3 Q 10 7 14 6",Alpha(Pale,.52f),.78f);
            }
        }

        static void DrawAvatarSleeve(ValleyIllustration g,int side,InkAvatarView view,InkAvatars.Look look,
            Color contour,float swing,bool lit,float time)
        {
            bool profile=view==InkAvatarView.Side;
            float shoulder=profile?side*8.6f:side*12f;
            g.Push(shoulder,-5,side,1,side*swing+(profile?side*-14:0));
            var sleeve=Color.Lerp(look.Cloth,contour,side<0?.29f:.13f);
            g.Shape("M -4 -2 Q 2 -5 5 -1 Q 8 2 8 8 L 6 11 L 0 10 L -1 6 L -5 3 Z",sleeve,contour,.90f);
            g.Fill("M 1 -2 Q 4 -2 5.2 .6 L 7 6 Q 4 4 2 3 Z",Alpha(Color.Lerp(sleeve,look.Trim,.44f),.75f));
            g.Stroke("M 1 8 Q 4 9 7 7",look.Trim,1.08f);
            g.Ellipse(3.8f,10.6f,2.38f,1.96f,look.Skin,13);
            if(lit)
            {
                g.Push(4,11,1,1,Mathf.Sin(time*4.2f)*5-swing*.47f);
                g.Stroke("M 0 0 L 0 6",Hex("E2B577"),1.02f);
                g.Shape("M -4 6 L 0 5 L 4 6 L 4 13 L -4 13 Z",Hex("A67443"),contour,.78f);
                g.Stroke("M -2 7 L -2 12",Alpha(Pale,.62f),.66f);
                Ember(g,0,9,true,time,.36f);
                g.Pop();
            }
            g.Pop();
        }

        static void DrawAvatarEquipment(ValleyIllustration g,InkAvatars.Look look,int avatar,InkAvatarView view,Color contour)
        {
            bool rear=view==InkAvatarView.Back,side=view==InkAvatarView.Side;
            float x=rear?3:side?-11:-8;
            var leather=Color.Lerp(Hex("875D4D"),look.Hair,.37f);
            if(avatar==0)
            {
                g.Stroke("M -11 1 Q 1 4 11 1",Color.Lerp(contour,look.Trim,.40f),2.1f);
                if(rear)
                {
                    g.Shape("M -5 -8 L -1 -10 L 4 -8 L 2 -4 L -4 -4 Z",look.Scarf,contour,.78f);
                    g.Stroke("M -2 -8 L 2 -7",Alpha(Pale,.64f),.65f);
                }
                else g.Shape("M -3 2 L 0 0 L 3 2 L 1 5 L -2 5 Z",look.Trim,contour,.67f);
                return;
            }
            if(avatar==1)
            {
                g.Stroke(rear?"M -11 -8 Q -7 0 4 4":"M 10 -7 Q 2 0 -7 4",look.Trim,1.58f);
                g.Push(x,rear?3:6,1,1,side?12:-9);
                g.Shape("M -5 -5 L 6 -4 L 5 5 L -6 5 Z",Hex("B58590"),contour,.80f);
                g.Shape("M -5 -5 L 6 -4 L 0 1 Z",look.Trim,contour,.54f);
                g.Ellipse(0,1.3f,1.25f,1.15f,Pale,9);
                g.Pop();
                return;
            }
            if(avatar==2)
            {
                g.Stroke(rear?"M -10 -8 L 10 5":"M 10 -9 L -9 5",leather,2.4f);
                g.Push(x+(rear?6:0),4,1,1,rear?-12:15);
                g.Shape("M -1 -7 L 3 -7 L 3 -3 Q 7 -1 6 4 Q 4 9 -1 8 Q -7 8 -7 4 Q -7 0 -2 -3 Z",
                    Hex("77AFA5"),contour,.86f);
                g.Stroke("M -3 5 Q -5 1 -2 -1",Alpha(Pale,.75f),.93f);
                g.Stroke("M -1 -7 L 3 -7",look.Trim,1.42f);
                g.Pop();
                return;
            }
            if(avatar==3)
            {
                g.Stroke(rear?"M 10 -8 L -7 10":"M -8 -9 Q -1 -4 10 3",Hex("677780"),2.57f);
                g.Push(x+(rear?3:0),rear?0:4,1,1,rear?-29:side?-18:18);
                g.Shape("M -3 -12 Q 1 -14 4 -11 L 4 12 Q 0 15 -4 12 Z",Hex("D9C69E"),contour,.9f);
                g.Ellipse(0,-11,3.8f,1.9f,look.Trim,13);
                g.Stroke("M -1 -9 L -1 10",Alpha(Pale,.81f),.93f);
                g.Stroke("M -4 -1 L 4 -1",Hex("926A62"),2.1f);
                g.Pop();
                return;
            }
            if(avatar==4)
            {
                g.Stroke(rear?"M -10 -7 Q -8 -1 -4 7":"M 9 -8 Q 7 0 -6 7",Hex("B18B58"),2.16f);
                g.Push(x,rear?3:6,1,1,side?-12:rear?-6:11);
                g.Shape("M -8 -3 Q 0 -6 8 -3 L 7 6 Q 0 9 -7 6 Z",Hex("96704C"),contour,.82f);
                g.Fill("M -6 -3 Q 0 -5 6 -3 Q 0 0 -6 -3 Z",contour);
                g.Fill("M -3 -3 Q -8 -9 -6 -11 Q -2 -12 0 -5 Q 1 -12 7 -12 Q 7 -6 2 -3 Z",look.Trim);
                g.Stroke("M -7 1 Q 0 4 8 0",Hex("C0A06D"),.78f);
                g.Stroke("M -5 3 Q 0 6 6 3",Hex("C0A06D"),.69f);
                g.Pop();
                return;
            }

            if(rear)
            {
                g.Shape("M -9 -6 Q -5 -10 4 -9 Q 10 -8 10 -3 L 9 10 Q 3 13 -6 10 L -10 5 Z",
                    leather,contour,.88f);
                g.Fill("M -9 -5 Q -4 -8 5 -7 L 9 -4 L 6 1 Q 1 3 -8 0 Z",Hex("A97654"));
                g.Stroke("M -5 -6 L -5 7",look.Trim,.76f);
                g.Stroke("M 6 -6 L 6 7",look.Trim,.76f);
                g.Ellipse(0,5,2.2f,1.7f,look.Trim,11);
            }
            else
            {
                g.Stroke("M -9 -8 Q -4 -6 -1 -2 L 5 1",look.Trim,1.10f);
                g.Ellipse(6,4,4,3.7f,contour,15);
                g.Ellipse(6,4,3.0f,2.64f,look.Trim,15);
                g.Fill("M 4 6 L 6 2 L 8 3 L 7.5 5 Z",Hex("615052"));
            }
        }

        static void DrawAvatarFace(ValleyIllustration g,InkAvatars.Look look,int avatar,InkAvatarView view,
            float motion,float time,Color contour)
        {
            bool rear=view==InkAvatarView.Back,side=view==InkAvatarView.Side;
            float lean=motion*(avatar==0?-1.4f:2);
            g.Push(side?1.4f:0,-1,avatar==3?.94f:1,1,lean);
            var mild=Color.Lerp(look.Skin,Hex("7D5549"),.30f);
            var shine=Color.Lerp(look.Skin,Hex("F9D8AF"),.42f);
            var hairlight=Color.Lerp(look.Hair,look.Trim,.25f);
            if(avatar==2)
            {
                g.Shape("M -15 -10 Q -20 -21 -12 -30 Q -6 -36 2 -34 Q 14 -33 17 -24 Q 20 -15 14 -8 Q 0 -4 -15 -10 Z",
                    look.Cloth,contour,1.19f);
                g.Stroke("M -12 -28 Q -1 -36 12 -27",Alpha(look.Trim,.73f),1.25f);
            }
            else
            {
                g.Shape(side?"M -14 -13 Q -15 -25 -7 -28 Q 3 -32 11 -24 L 12 -17 L 10 -8 L -6 -7 Q -12 -7 -14 -13 Z":
                    "M -13 -14 Q -15 -26 -7 -29 Q 1 -32 10 -27 Q 15 -23 14 -14 L 9 -7 L -8 -7 Z",look.Hair,contour,.95f);
            }
            if(rear)
            {
                g.Ellipse(-12,-14,2.0f,3.0f,mild,14);
                g.Ellipse(12,-14,2.0f,3.0f,look.Skin,14);
                g.Fill("M -6 -12 Q -2 -8 6 -12 L 6 -6 Q 0 -3 -5 -6 Z",look.Skin);
                if(avatar==2)
                {
                    g.Fill("M -14 -24 Q -6 -34 0 -32 Q -2 -18 3 -7 Q -7 -6 -12 -10 Z",Color.Lerp(look.Cloth,contour,.24f));
                    g.Stroke("M 1 -32 Q -2 -20 2 -9",Alpha(look.Trim,.69f),.90f);
                    g.Stroke("M -11 -11 Q -1 -7 12 -12",Alpha(look.Trim,.51f),1.16f);
                }
                else DrawHairAtNape(g,look,avatar,hairlight,contour);
            }
            else if(side)
            {
                g.Shape("M -11 -15 Q -11 -25 -1 -26 Q 9 -29 12 -20 L 13 -17 L 16 -15 L 13 -13 Q 13 -8 8 -6 Q 0 -4 -8 -9 Z",
                    look.Skin,contour,.77f);
                g.Fill("M 1 -24 Q 10 -25 11 -20 L 10 -17 Q 7 -16 8 -12 Q 2 -11 -3 -14 L -4 -18 Z",Alpha(shine,.76f));
                g.Ellipse(-7.3f,-13.7f,2.3f,3.3f,look.Skin,13);
                g.Stroke("M -7 -15 Q -5 -13 -7 -12",mild,.86f);
                g.Stroke("M 5 -20 Q 7 -21 10 -20",look.Hair,.78f);
                DrawAvatarEye(g,8.2f,-16.9f,time,avatar,contour);
                g.Ellipse(9.4f,-12.1f,2.05f,.98f,Alpha(Hex("AC5C57"),.45f),11);
                g.Stroke("M 10 -9.7 Q 11 -9 12 -10",mild,.76f);
            }
            else
            {
                g.Ellipse(-11.2f,-14.2f,2.2f,3.0f,mild,14);
                g.Ellipse(11.6f,-14.2f,2.3f,2.8f,look.Skin,14);
                g.Shape("M -11 -18 Q -10 -27 1 -27 Q 11 -27 12 -19 L 10 -10 Q 6 -5 0 -5 Q -8 -6 -10 -11 Z",
                    look.Skin,contour,.74f);
                g.Fill("M -8 -18 Q -8 -25 1 -26 Q 7 -26 9 -23 Q 10 -20 7 -16 Q 0 -13 -5 -15 Z",Alpha(shine,.74f));
                g.Stroke("M -7 -20 Q -5 -21 -3 -20",look.Hair,.77f);
                g.Stroke("M 3 -20 Q 5 -21 7 -20",look.Hair,.77f);
                DrawAvatarEye(g,-4.7f,-16.8f,time,avatar,contour);
                DrawAvatarEye(g,4.9f,-16.8f,time,avatar,contour);
                g.Stroke("M 0 -17 Q -1 -13 1 -13",mild,.73f);
                g.Stroke("M -2.5 -10 Q 0 -8 2.8 -10",mild,.92f);
                var rosy=Alpha(Hex("AE6259"),.53f);
                g.Ellipse(-6.9f,-12.4f,1.74f,.79f,rosy,10);
                g.Ellipse(7.5f,-12.4f,1.74f,.79f,rosy,10);
            }
            DrawAvatarHeadgear(g,look,avatar,view,hairlight,contour);
            g.Pop();
        }

        static void DrawAvatarEye(ValleyIllustration g,float x,float y,float time,int avatar,Color contour)
        {
            float blink=Mathf.Repeat(time+.8f+avatar*.38f,4.4f);
            g.Ellipse(x,y,1.12f,blink<.115f?.44f:1.55f,contour,12);
            if(blink>=.115f)g.Ellipse(x+.27f,y-.40f,.35f,.48f,Pale,8);
        }

        static void DrawHairAtNape(ValleyIllustration g,InkAvatars.Look look,int avatar,Color light,Color contour)
        {
            g.Shape(avatar is 1 or 4?"M -11 -24 Q 0 -33 11 -24 L 12 -13 L 8 -7 L 3 -9 L -1 -7 L -5 -10 L -11 -7 Z":
                "M -11 -24 Q 0 -33 11 -24 L 10 -13 L 6 -9 L 3 -10 L 1 -9 L -3 -11 L -7 -10 L -11 -13 Z",look.Hair,contour,.79f);
            g.Stroke("M -8 -22 Q -5 -25 0 -27",Alpha(light,.76f),.97f);
            g.Stroke("M 4 -24 Q 9 -19 8 -14",Alpha(light,.57f),.75f);
        }

        static void DrawAvatarHeadgear(ValleyIllustration g,InkAvatars.Look look,int avatar,InkAvatarView view,
            Color hairlight,Color contour)
        {
            bool rear=view==InkAvatarView.Back,side=view==InkAvatarView.Side;
            if(avatar==0)
            {
                g.Push(side?-.9f:0,-4.4f,.91f,.92f);
                if(rear)DrawRearHat(g,0);
                else DrawHat(g,false);
                g.Pop();
                return;
            }
            if(avatar==1)
            {
                g.Ellipse(-10.2f,-28.9f,5.3f,5.95f,contour,16);
                g.Ellipse(-9.6f,-29.4f,4.36f,5.03f,look.Hair,16);
                if(!side)
                {
                    g.Ellipse(10.3f,-28.9f,5.3f,5.95f,contour,16);
                    g.Ellipse(9.8f,-29.3f,4.38f,5.04f,look.Hair,16);
                    g.Stroke("M 8 -33 Q 11 -33 13 -30",Alpha(hairlight,.87f),.76f);
                }
                if(!rear)
                    g.Shape("M -12 -22 Q -11 -31 -1 -31 Q 8 -33 13 -24 L 11 -20 Q 8 -21 4 -26 Q -1 -20 -9 -19 Z",
                        look.Hair,contour,.79f);
                g.Stroke("M -9 -28 Q -4 -30 2 -29",Alpha(hairlight,.84f),.85f);
                g.Push(side?-.8f:rear?9.5f:-9,-26.7f);
                DrawAvatarBlossom(g,look.Trim);
                g.Pop();
                return;
            }
            if(avatar==2)
            {
                if(!rear)
                {
                    g.Fill("M -15 -13 Q -16 -22 -12 -27 Q -8 -30 1 -31 Q 11 -31 15 -23 L 14 -19 Q 10 -24 7 -26 Q 1 -23 -6 -25 Q -9 -25 -11 -20 L -11 -12 Z",look.Cloth);
                    g.Stroke("M -12 -13 Q -15 -18 -11 -24 Q -7 -29 1 -28 Q 10 -29 14 -21",look.Trim,1.23f);
                }
                g.Shape("M -4 -30 L 1 -35 L 5 -30 L 1 -27 Z",Color.Lerp(look.Cloth,look.Trim,.55f),contour,.75f);
                g.Stroke("M -10 -11 Q -2 -7 10 -10",Alpha(look.Trim,.56f),.79f);
                return;
            }
            if(avatar==3)
            {
                g.Shape("M -14 -25 Q -10 -29 -9 -35 Q -4 -39 1 -36 Q 6 -39 10 -35 Q 10 -29 15 -25 L 13 -21 L -14 -21 Z",
                    Hex("53667A"),contour,1.06f);
                g.Fill("M -12 -25 Q -10 -29 -8 -35 Q -4 -37 1 -35 L 0 -22 L -13 -22 Z",Hex("697C8A"));
                g.Stroke("M -13 -23 Q 1 -22 14 -24",look.Trim,1.08f);
                g.Stroke("M -7 -34 Q -5 -36 -2 -34",Alpha(Pale,.59f),.79f);
                if(rear)g.Stroke("M 1 -35 L 1 -24",Alpha(look.Trim,.57f),.79f);
                else g.Shape("M -3 -25 L 0 -28 L 3 -25 L 0 -23 Z",look.Trim,contour,.68f);
                return;
            }
            if(avatar==4)
            {
                if(!rear)
                    g.Shape("M -13 -23 Q -11 -29 -4 -30 Q 5 -32 12 -26 L 12 -22 Q 7 -21 3 -25 Q -3 -19 -12 -19 Z",
                        look.Hair,contour,.81f);
                g.Stroke("M -12 -23 Q -6 -29 8 -28 L 12 -25",look.Scarf,2.31f);
                g.Push(side?-11:rear?9:-9,rear?-15.4f:-17.6f,1,1,side?17:rear?-16:13);
                g.Shape("M -2 -1 Q 3 0 4 4 Q 2 7 4 9 Q 3 14 0 16 Q -4 14 -4 10 Q -5 7 -3 4 Q -6 1 -2 -1 Z",
                    look.Hair,contour,.81f);
                g.Stroke("M -3 2 L 3 4 L -3 7 L 3 9 L -3 12",Alpha(hairlight,.77f),.74f);
                g.Stroke("M -3 12 L 2 13",look.Scarf,1.49f);
                g.Pop();
                g.Fill("M 4 -28 Q 3 -34 10 -34 Q 10 -29 6 -27 Z",look.Trim);
                return;
            }

            g.Shape(rear?"M -12 -24 L -15 -29 L -9 -28 L -9 -34 L -3 -32 Q 2 -36 8 -32 L 9 -34 L 16 -29 L 11 -23 L 5 -21 L -6 -23 Z":
                "M -12 -23 L -15 -29 L -9 -28 L -9 -34 L -3 -32 Q 2 -36 8 -32 L 9 -34 L 16 -29 L 12 -26 L 8 -21 L 5 -26 L 1 -22 L -4 -24 L -8 -21 Z",
                look.Hair,contour,.90f);
            g.Stroke("M -9 -29 Q -3 -31 3 -30",Alpha(hairlight,.87f),.98f);
            g.Stroke("M -12 -23 Q 0 -25 13 -23",look.Trim,1.85f);
            g.Stroke("M -12 -22 Q -1 -24 11 -22",Alpha(Pale,.51f),.59f);
            if(rear)g.Shape("M -2 -23 L 2 -24 L 5 -22 L 3 -19 L -1 -20 Z",look.Trim,contour,.58f);
            if(side)g.Ellipse(-7,-12.4f,.9f,.93f,look.Trim,8);
        }

        static void DrawAvatarBlossom(ValleyIllustration g,Color petal)
        {
            for(int i=0;i<5;i++)
            {
                float a=i*Mathf.PI*.4f;
                g.Ellipse(Mathf.Cos(a)*2.1f,Mathf.Sin(a)*2.1f,1.55f,1.45f,petal,9);
            }
            g.Ellipse(0,0,1.03f,.91f,Gold,9);
        }
    }
}
