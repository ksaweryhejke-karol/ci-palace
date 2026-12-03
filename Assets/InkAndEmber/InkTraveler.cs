using Jingyu;
using UnityEngine;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        struct TravelerPose
        {
            public Vector2 FarBoot,NearBoot;
            public float Effort,BodyY,Motion,Lift,Lean,Stretch,Cloth,Landing;
            public bool Rear,FollowView,Hop;
        }

        internal int Avatar=-1;
        internal Vector2Int AvatarFacing;

        void DrawTraveler(ValleyIllustration g)
        {
            float phase=Progress(),walk=WalkPhase(phase);
            float bumpWeight=Mathf.Sin(BumpProgress()*Mathf.PI);
            float time=still?0:Time.unscaledTime;
            Vector2 ground=KeeperPosition();
            float fade=1;
            bool followView=follow!=null;
            float scale=TravelerScale;
            float facing=followView?1:walkFacing;
            Vector2 spanOnScreen=StrideSpan();
            InkAvatarView avatarView=InkAvatarView.Side;
            if(Avatar>=0)
            {
                Vector2 direction=ViewAvatarDirection();
                avatarView=direction.y>.68f?InkAvatarView.Front:
                    direction.y<-.68f?InkAvatarView.Back:InkAvatarView.Side;
                facing=avatarView==InkAvatarView.Side && direction.x<0?-1:1;
            }
            float turn=followView?spanOnScreen.normalized.x:facing;
            var pose=new TravelerPose{Rear=followView || heading.y<-.14f,FollowView=followView};
            if(jumping && mirrorEntry<0 && !still && phase<1)
            {
                pose.Hop=true;
                HopPose(ref pose,phase,followView?turn:1,stepCount%2==0);
            }
            else if(walk<1 && !still)
            {
                var span=spanOnScreen/Mathf.Max(.01f,scale);
                span.x*=facing;
                bool nearLeads=stepCount%2==0;
                pose.NearBoot=SwingBoot(span,walk,nearLeads);
                pose.FarBoot=SwingBoot(span,walk,!nearLeads);
                pose.Motion=Mathf.Sin(walk*Mathf.PI);
                float bounce=joinedStride?1.8f:2.4f,contact=joinedStride?.88f:1.42f;
                pose.BodyY=-bounce*pose.Motion+contact*(Contact(walk,.67f)+Contact(walk,.94f,.06f));
                pose.Effort=pushing?Ease(0,.19f,walk)*(1-Ease(.69f,1,walk)):0;
                pose.Lean=(followView?turn:1)*(3.1f*pose.Motion+8*pose.Effort);
                pose.BodyY+=2.9f*pose.Effort;
                pose.Cloth=pose.Motion*.36f;
                if(!followView)
                {
                    float footX=nearLeads?6:-5;
                    Vector2 touch=strideEnd+new Vector2(walkFacing*footX,14)*scale;
                    Footfall(g,touch,(walk-.67f)/.33f);
                }
            }
            if(bumpWeight>.001f)
            {
                ground+=blockedHeading*(3.3f*bumpWeight);
                pose.BodyY+=2.3f*bumpWeight;
                pose.Lean+=5.2f*bumpWeight;
            }
            if(mirrorEntry>=0 && !still && phase<1)
            {
                MirrorTransfer(g,At(mirrorEntry),At(state.Player),phase);
                if(phase<.55f)
                {
                    pose.BodyY+=4*Contact(phase,.26f,.07f);
                    pose.Lift=20*Ease(.24f,.43f,phase);
                    pose.Motion=Mathf.Max(pose.Motion,pose.Lift/24);
                    fade=1-Ease(.32f,.48f,phase);
                }
                else
                {
                    pose.Lift=26*(1-Ease(.55f,.81f,phase));
                    pose.BodyY=5*Contact(phase,.83f,.11f);
                    pose.Motion=.58f*(1-Ease(.73f,1,phase));
                    fade=Ease(.55f,.71f,phase);
                    Footfall(g,ground+new Vector2(0,14),Mathf.InverseLerp(.80f,1,phase));
                }
            }
            bool handingOver=state.Solved && !still;
            if(state.Solved)
            {
                float handoverAge=time-restored;
                float bow=still?0:Contact(handoverAge,.30f,.15f);
                float stepBack=still?1:Ease(.37f,.70f,handoverAge);
                ground+=new Vector2(-walkFacing*21,-12)*(stepBack*scale);
                pose.Lean+=10*bow;
                pose.BodyY+=4*bow-Mathf.Sin(stepBack*Mathf.PI)*2.1f;
            }
            g.Opacity=fade;
            // The perspective body starts above the projected paving so its soles meet the route.
            g.Push(ground.x,ground.y-(followView?18*scale:2),facing*scale,scale);
            if(pose.Hop)JumpDust(g,pose.Landing);
            bool lit=state.HasEmber && (still || time>=collected) &&
                (!state.Solved || handingOver && time-restored<.31f);
            if(Avatar>=0)DrawAvatar(g,pose,avatarView,Avatar,lit,time);
            else DrawKeeper(g,pose,lit,time);
            g.Pop();
            g.Opacity=1;
        }

        Vector2 ViewAvatarDirection()
        {
            Vector2 direction=AvatarFacing;
            if(direction==Vector2.zero)return follow!=null?Vector2.down:Vector2.up;
            if(follow!=null)
            {
                float yaw=follow.Yaw*Mathf.Deg2Rad;
                var ahead=new Vector2(Mathf.Sin(yaw),-Mathf.Cos(yaw));
                var right=new Vector2(-ahead.y,ahead.x);
                return new Vector2(Vector2.Dot(direction,right),-Vector2.Dot(direction,ahead)).normalized;
            }
            return projection.Angled?new Vector2(direction.x-direction.y,direction.x+direction.y).normalized:direction.normalized;
        }

        Vector2 SwingBoot(Vector2 span,float phase,bool lead)
        {
            float p=Mathf.InverseLerp(lead?.02f:.27f,lead?.67f:.94f,phase);
            var offset=Vector2.ClampMagnitude(span*(Ease(0,1,p)-StrideEase(phase)),18);
            offset.y-=Mathf.Sin(p*Mathf.PI)*(lead?7.2f:5.7f);
            return offset;
        }

        static float Contact(float phase,float center,float width=.11f)
            =>1-Ease(0,width,Mathf.Abs(phase-center));

        static void HopPose(ref TravelerPose pose,float phase,float direction,bool nearLeads)
        {
            float gather=Ease(0,.15f,phase)*(1-Ease(.15f,.23f,phase));
            float lift=JumpLift(phase);
            float arc=lift/26;
            float contact=Contact(phase,.76f,.092f);
            float rebound=Contact(phase,.90f,.082f);
            float tuck=Mathf.Sin(Mathf.PI*Mathf.InverseLerp(.21f,.70f,phase));
            pose.Lift=lift;
            pose.Stretch=.044f*arc-.082f*gather-.096f*contact+.040f*rebound;
            pose.BodyY=4.2f*gather+4.9f*contact-1.6f*rebound;
            pose.Motion=.67f*arc+.20f*contact;
            pose.Lean=direction*(1.9f*gather+6.6f*arc+3.1f*contact-1.5f*rebound);
            pose.Cloth=.84f*arc+.68f*Contact(phase,.72f,.22f)-.33f*rebound;
            pose.Landing=Mathf.InverseLerp(.70f,.995f,phase);

            var lead=new Vector2(direction*3.1f*arc,-3.3f*tuck);
            var trail=new Vector2(-direction*3.3f*arc,-6.8f*tuck);
            pose.NearBoot=nearLeads?lead:trail;
            pose.FarBoot=nearLeads?trail:lead;
        }

        static void JumpDust(ValleyIllustration g,float progress)
        {
            if(progress<=0 || progress>=1)return;
            float fade=Ease(0,.15f,progress)*(1-Ease(.28f,1,progress));
            float drift=Ease(0,1,progress);
            for(int i=0;i<4;i++)
            {
                float side=i%2==0?-1:1;
                float x=side*(4+i*2.1f+drift*(14+i*1.8f));
                float y=17-(2+i*.9f)*Mathf.Sin(drift*Mathf.PI*.78f);
                g.Ellipse(x,y,1.3f+drift*1.4f,.87f+drift*.38f,Alpha(Hex("BEA27A"),.40f*fade),10);
            }
            g.Ellipse(1,18,15+drift*11,2.4f+drift,Alpha(Hex("917A62"),.17f*fade),18);
        }

        static void DrawKeeper(ValleyIllustration g,TravelerPose pose,bool lit,float time)
        {
            float shade=1-Mathf.Clamp01(pose.Lift*(pose.Hop?.021f:.034f));
            float spread=pose.Hop?pose.Lift*.045f:0;
            g.Ellipse(pose.FollowView?3:9,18,26+pose.Lift*.18f,6.6f+spread,Alpha(Night,.21f*shade),23);
            g.Ellipse(2,17,14+spread,4.2f,Alpha(Night,.48f*shade),20);
            if(lit)g.Glow(17,9-pose.Lift,40,Alpha(Gold,.34f));
            float body=pose.BodyY+Mathf.Sin(time*2.35f)*.65f;
            g.Push(0,-pose.Lift);
            float bootSpread=pose.FollowView?1.32f:1;
            DrawBoot(g,new Vector2(-5*bootSpread,5+body),new Vector2(-5*bootSpread,16)+pose.FarBoot,
                Blue,pose.FarBoot.y,pose.FollowView);
            DrawBoot(g,new Vector2(6*bootSpread,5+body),new Vector2(6*bootSpread,16)+pose.NearBoot,
                Hex("4F737A"),pose.NearBoot.y,pose.FollowView);
            g.Push(pose.Effort*2,body,1-pose.Stretch*.55f,1+pose.Stretch,pose.Lean);
            if(pose.FollowView)DrawBack(g,pose,lit,time);
            else DrawFrontOrSide(g,pose,lit,time);
            g.Pop();
            g.Pop();
        }

        static void DrawFrontOrSide(ValleyIllustration g,TravelerPose pose,bool lit,float time)
        {
            DrawScarf(g,time,pose.Motion+(pose.Hop?pose.Cloth*.48f:0),pose.Rear);
            g.Shape("M -14 11 Q -15 4 -12 -3 Q -8 -13 1 -12 Q 13 -12 15 1 L 16 9 Q 5 16 -14 11 Z",
                Hex("9A433D"),Night,1.05f);
            g.Fill("M 1 -11 Q 11 -10 14 -1 L 16 9 Q 8 13 0 14 Q 3 3 1 -11 Z",Hex("C06A4E"));
            g.Fill("M -12 1 Q -5 5 -3 13 L -14 11 Z",Hex("7D403C"));
            g.Stroke("M -11 8 Q 0 13 12 7",Hex("DB9C66"),1.1f);
            g.Stroke("M -10 6 Q 1 11 11 5",Alpha(Pale,.44f),.55f);
            g.Stroke("M 2 -7 Q 0 -1 0 8",Alpha(Night,.35f),.75f);
            g.Ellipse(-2,-9,11.7f,9.3f,pose.Rear?Hex("674D43"):Hex("CE9A78"),19);
            if(!pose.Rear)
            {
                g.Fill("M 0 -9 Q 9 -9 11 -5 Q 11 1 5 1 Q -2 -1 -4 -6 Z",Alpha(Hex("F5C394"),.67f));
                float blink=Mathf.Repeat(time+.8f,4.6f);
                g.Ellipse(6.7f,-7,1.5f,blink<.11f?.55f:1.55f,Night,10);
                g.Ellipse(8,-3.9f,1.85f,.85f,Alpha(Rust,.48f),9);
            }
            DrawHat(g,pose.Rear);
            DrawSleeve(g,pose,time,lit);
        }

        static void DrawBack(ValleyIllustration g,TravelerPose pose,bool lit,float time)
        {
            float gait=pose.NearBoot.y-pose.FarBoot.y;
            DrawBackSleeve(g,-1,gait*.83f-pose.Cloth*3,false,time);
            DrawBackSleeve(g,1,-gait*.76f+pose.Cloth*2,lit,time);

            g.Shape("M -15 -3 Q -11 -12 0 -12 Q 11 -12 16 -3 L 17 10 Q 9 14 2 14 L 0 12 L -2 14 Q -11 14 -16 10 Z",
                Hex("9C453B"),Hex("372B28"),1.05f);
            g.Fill("M 0 -11 Q 11 -11 16 -3 L 17 10 Q 11 13 3 14 L 1 11 Q 5 4 0 -11 Z",Hex("BD6049"));
            g.Fill("M -15 -3 Q -7 -5 -6 0 L -9 11 Q -12 12 -16 10 Z",Hex("783D35"));
            g.Stroke("M -12 8 Q -6 11 -2 11 L 0 9 L 3 11 Q 10 11 14 8",Hex("E1A16A"),1.13f);
            g.Stroke("M -12 6 Q -5 9 -1 9",Alpha(Hex("F5C589"),.61f),.65f);
            g.Stroke("M 2 9 Q 8 9 13 6",Alpha(Hex("F5C589"),.64f),.65f);
            g.Stroke("M 1 -4 Q 0 3 1 11",Hex("7D493B"),.68f);
            g.Stroke("M -11 -2 Q -8 -5 -5 -4",Alpha(Hex("EDAB78"),.52f),.61f);
            g.Stroke("M 7 -4 Q 12 -4 13 -1",Alpha(Hex("ECA775"),.68f),.61f);
            g.Stroke("M -13 3 Q -10 3 -8 2",Alpha(Hex("653931"),.57f),.83f);
            g.Stroke("M 12 3 Q 10 4 9 6",Alpha(Hex("763E37"),.63f),.71f);

            g.Shape("M -10 -12 Q -11 -18 -6 -21 Q 4 -24 10 -16 L 10 -9 Q 7 -5 1 -6 L -7 -7 Z",
                Hex("4C4239"),Hex("302D2A"),.79f);
            g.Fill("M -7 -12 Q -3 -12 0 -9 L 4 -10 L 5 -7 Q 2 -4 -4 -6 L -7 -7 Z",Hex("BD8A6A"));
            g.Ellipse(-9.7f,-10.9f,1.52f,2.1f,Hex("BC8F6E"),11);
            g.Ellipse(9.7f,-10.9f,1.45f,1.84f,Hex("C99670"),11);
            g.Stroke("M -6 -7 Q 1 -2 7 -7",Alpha(Hex("473934"),.77f),.76f);
            DrawRearKnot(g,pose.Cloth,time);
            DrawRearHat(g,pose.Cloth);
        }

        static void DrawBackSleeve(ValleyIllustration g,float side,float angle,bool lit,float time)
        {
            g.Push(side*11,-2,side,1,side*angle);
            g.Shape("M -3 -3 Q 2 -5 5 -2 Q 8 0 8 5 L 7 9 L 2 9 Q 0 7 0 4 L -4 1 Z",
                side<0?Hex("874039"):Hex("A85042"),Hex("392E2A"),.86f);
            g.Fill("M 0 -3 Q 4 -4 5 -1 L 7 4 Q 6 3 4 3 Z",Alpha(Hex("D68C5E"),.51f));
            g.Stroke("M 2 7 Q 5 8 7 6",Hex("D9A46C"),1.05f);
            g.Ellipse(5,9.30f,2.30f,1.77f,Hex("D19B73"),12);
            if(lit)
            {
                g.Push(5,9,1,1,Mathf.Sin(time*4.2f)*5-angle*.47f);
                g.Stroke("M 0 0 L 0 6",Hex("E2B577"),1.02f);
                g.Shape("M -4 6 L 0 5 L 4 6 L 4 13 L -4 13 Z",Hex("A67443"),Night,.78f);
                g.Stroke("M -2 7 L -2 12",Alpha(Pale,.62f),.66f);
                Ember(g,0,9,true,time,.36f);
                g.Pop();
            }
            g.Pop();
        }

        static void DrawRearKnot(ValleyIllustration g,float cloth,float time)
        {
            g.Shape("M -9 -9 Q -5 -11 0 -8 Q 6 -10 9 -8 L 8 -5 Q 3 -2 0 -3 Q -5 -3 -9 -5 Z",
                Hex("428278"),Hex("2B514E"),.65f);
            g.Push(-1,-5,1,1,Mathf.Sin(time*2.7f)*4.0f+cloth*20);
            g.Shape("M 2 -2 Q -3 -2 -8 1 Q -12 3 -18 1 Q -21 -1 -26 0 L -23 3 L -25 6 Q -20 4 -16 7 Q -12 10 -6 5 Q -1 2 2 2 Z",
                Hex("3A8178"),Hex("294F4B"),.62f);
            g.Fill("M -24 1 Q -21 0 -17 3 Q -12 5 -7 2 Q -4 0 0 -1 L 0 1 Q -6 2 -8 4 Q -13 9 -18 5 Q -22 3 -24 5 Z",
                Hex("68AA95"));
            g.Stroke("M -21 2 Q -15 5 -11 4 Q -6 1 -2 0",Alpha(Pale,.56f),.76f);
            g.Pop();
            g.Push(1,-5,1,1,-6+Mathf.Sin(time*2.7f+.55f)*3.3f-cloth*12);
            g.Fill("M -1 -1 Q 2 0 4 4 Q 8 8 11 6 L 9 10 Q 6 10 4 8 Q 1 4 -2 2 Z",Hex("327F74"));
            g.Stroke("M 1 0 Q 3 3 6 6",Alpha(Pale,.48f),.62f);
            g.Pop();
            g.Shape("M -4 -6 Q -2 -8 1 -7 Q 4 -6 4 -4 Q 1 -2 -3 -3 Z",Hex("6AAC98"),Hex("345D54"),.61f);
            g.Stroke("M -2 -6 Q 0 -5 2 -5",Alpha(Pale,.70f),.63f);
        }

        static void DrawRearHat(ValleyIllustration g,float cloth)
        {
            g.Push(0,-12,1,1,-cloth*1.7f);
            g.Shape("M -25 0 Q -11 7 0 7 Q 12 6 25 0 Q 17 6 8 7 Q -8 9 -25 0 Z",
                Hex("5F4639"),Hex("342B29"),1.04f);
            g.Shape("M -25 0 Q -17 -3 -12 -10 Q -5 -19 0 -21 Q 4 -23 10 -16 Q 17 -8 25 0 Q 10 5 0 5 Q -13 5 -25 0 Z",
                Hex("EDCF98"),Hex("45362E"),1.17f);
            g.Fill("M -25 0 Q -16 -4 -12 -10 Q -5 -18 0 -21 Q 0 -23 3 -21 Q -1 -13 1 -6 Q 0 0 3 5 Q -11 7 -25 0 Z",
                Hex("C9A273"));
            g.Fill("M 5 -18 Q 11 -13 16 -7 Q 19 -3 24 0 Q 16 3 12 3 Q 10 -3 7 -6 Q 4 -13 5 -18 Z",
                Alpha(Hex("F8E3B2"),.84f));
            g.Stroke("M -23 0 Q -11 3 0 4 Q 11 4 24 0",Hex("98694B"),1.29f);
            g.Stroke("M -20 -1 Q -9 2 0 2 Q 11 2 21 -1",Hex("D8AD75"),.74f);
            g.Stroke("M -16 -5 Q -8 -2 0 -2 Q 9 -2 16 -5",Alpha(Hex("976746"),.41f),.67f);
            g.Stroke("M -12 -9 Q -6 -6 0 -6 Q 6 -6 11 -9",Alpha(Hex("976746"),.41f),.63f);
            g.Stroke("M -8 -13 Q -4 -11 1 -11 Q 6 -11 7 -13",Alpha(Hex("976746"),.42f),.62f);
            g.Stroke("M -15 -1 Q -9 -7 -4 -15",Alpha(Hex("F7DEAD"),.54f),.54f);
            g.Stroke("M -7 1 Q -4 -7 -2 -18",Alpha(Hex("9E7554"),.59f),.66f);
            g.Stroke("M 7 1 Q 6 -8 2 -19",Alpha(Hex("A87850"),.42f),.62f);
            g.Stroke("M 15 0 Q 11 -7 6 -14",Alpha(Hex("F9E6B9"),.77f),.70f);
            g.Stroke("M -3 -17 Q 1 -21 5 -18",Alpha(Pale,.79f),.96f);
            g.Ellipse(1.0f,-20.4f,1.7f,.80f,Hex("D6AA74"),11);
            g.Pop();
        }

        static void DrawBoot(ValleyIllustration g,Vector2 hip,Vector2 foot,Color fabric,float lift,bool rear)
        {
            var knee=Vector2.Lerp(hip,foot,.54f)+new Vector2(2.6f,-.5f);
            g.Thread(hip,knee,foot,Night,7.3f,7);
            g.Thread(hip,knee,foot,fabric,5.2f,7);
            g.Push(foot.x,foot.y,1,1,Mathf.Clamp(lift*2,-20,12));
            if(rear)
            {
                g.Shape("M -3 -5 Q 0 -7 4 -4 L 4 2 Q 4 5 0 5 Q -5 5 -5 2 Z",Hex("253A42"),Night,.82f);
                g.Fill("M -3 -5 L 3 -5 L 3 -2 L -4 -1 Z",Hex("496163"));
                g.Stroke("M -4 2 Q 0 3 4 2",Alpha(Pale,.44f),.68f);
                g.Stroke("M 0 -4 L 0 1",Alpha(Night,.57f),.65f);
            }
            else
            {
                g.Shape("M -4 -3 L 2 -3 Q 4 0 6 1 L 7 3 Q 3 5 -5 3 Z",Hex("263E47"),Night,.8f);
                g.Stroke("M -4 3 Q 2 4 6 2",Alpha(Pale,.48f),.65f);
            }
            g.Pop();
        }

        static void DrawScarf(ValleyIllustration g,float time,float motion,bool rear)
        {
            g.Push(rear?-2:-8,-6,1,1,Mathf.Sin(time*3.1f)*7+motion*16);
            g.Fill("M 4 0 Q -7 2 -16 -2 Q -23 -6 -31 -1 L -28 3 L -30 5 Q -23 2 -16 7 Q -8 12 4 5 Z",Hex("347970"));
            g.Fill("M 3 0 Q -8 4 -16 0 Q -24 -3 -28 0 Q -22 -1 -15 5 Q -6 9 2 5 Z",Hex("62A595"));
            g.Stroke("M -27 1 Q -21 0 -15 3 Q -6 8 1 5",Alpha(Pale,.56f),.8f);
            g.Ellipse(-2,3,3.8f,3.3f,Hex("519889"),12);
            g.Pop();
        }

        static void DrawHat(ValleyIllustration g,bool rear)
        {
            g.Ellipse(0,-12,21,5,Hex("554944"),24);
            g.Shape("M -25 -13 Q -15 -19 -7 -28 Q 0 -35 10 -27 Q 16 -19 25 -14 Q 6 -4 -25 -13 Z",
                Hex("F3D6A4"),Night,1.08f);
            g.Fill("M -24 -13 Q -15 -17 -5 -29 Q -1 -33 2 -31 Q -1 -27 0 -22 Q 2 -14 1 -11 Q -10 -10 -24 -13 Z",
                rear?Hex("B78B6A"):Hex("CEAA7B"));
            g.Stroke("M -21 -14 Q 5 -8 22 -14",Hex("A66B50"),1.32f);
            g.Stroke("M -14 -17 Q -7 -22 -4 -27",Alpha(Pale,.55f),.72f);
            g.Stroke("M 14 -16 Q 9 -21 7 -25",Alpha(Hex("906B4E"),.51f),.66f);
            g.Stroke("M -6 -18 Q -3 -21 -1 -25",Alpha(Hex("906B4E"),.44f),.61f);
            g.Stroke("M 0 -29 Q 4 -30 8 -25",Alpha(Pale,.90f),1.1f);
        }

        static void DrawSleeve(ValleyIllustration g,TravelerPose pose,float time,bool lit)
        {
            g.Push(8+pose.Effort*3,-2,1,1,lit?-7+5*pose.Motion:9+8*pose.Motion-44*pose.Effort);
            g.Shape("M -4 -3 Q 3 -3 8 0 L 12 1 L 12 5 L 7 6 L -3 3 Z",Hex("A44E42"),Night,.8f);
            g.Stroke("M 7 1 L 9 5",Hex("DE9B63"),1.1f);
            g.Ellipse(12,3,2.1f,1.75f,Hex("D5A27F"),10);
            if(lit)
            {
                g.Push(13,3,1,1,Mathf.Sin(time*4.2f)*5+pose.Motion*7);
                g.Stroke("M 0 0 L 0 8",Hex("D1A265"),1.05f);
                g.Shape("M -5 8 L 0 6 L 5 8 L 4 15 L -4 15 Z",Hex("986146"),Night,.8f);
                Ember(g,0,10,true,time,.37f);
                g.Pop();
            }
            g.Pop();
        }
    }
}
