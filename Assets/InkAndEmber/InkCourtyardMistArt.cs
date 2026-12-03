using System;
using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    internal sealed partial class InkArt
    {
        CourtyardMistField[] courtyardMistFields;
        CourtyardCanal courtyardCanal;
        float[] courtyardInkLoad;

        void PaintCourtyardMist(ValleyIllustration g,VertexHelper mesh)
        {
            if(CourtyardDusk==null)return;
            if(courtyardMistFields==null)
            {
                courtyardInkLoad=new float[CourtyardDusk.Length];
                bool split=projection.Angled && state.Level.Mirrors.Length==2;
                courtyardMistFields=split?new[] {new CourtyardMistField(state.Level,projection,false),
                    new CourtyardMistField(state.Level,projection,true)}:
                    new[] {new CourtyardMistField(state.Level,projection,false)};
                courtyardCanal=new CourtyardCanal(state.Level,projection);
            }
            for(int tile=0;tile<courtyardInkLoad.Length;tile++)
                courtyardInkLoad[tile]=Mathf.Max(RoomDusk(tile),RoomLight(tile)*.26f);

            var deep=Hex("282D41");
            var chalk=Color.Lerp(Hex(StoneTops[theme]),Hex("575B75"),.60f);
            var stone=Color.Lerp(Hex(StoneShade[theme]),deep,.67f);
            var water=Color.Lerp(Slate,theme is 1 or 3 or 7?Hex("497B78"):Hex("36536A"),.58f);
            Rect rect=rectTransform.rect;
            foreach(var field in courtyardMistFields)
                field.Paint(mesh,rect,courtyardInkLoad,stone,chalk,water);

            g.Opacity=1;
            courtyardCanal.Paint(g,mesh,rect,CourtyardLight,CourtyardDusk,stone,chalk,water,theme);
            PaintCourtyardDistantDetails(g,stone,chalk);
        }

        void PaintCourtyardDistantDetails(ValleyIllustration g,Color stone,Color chalk)
        {
            for(int tile=0;tile<CourtyardDusk.Length;tile++)
            {
                float dusk=RoomDusk(tile);
                if(dusk<.10f || state.Level.Floor[tile]!='#' || (tile*7+theme)%17!=0)continue;
                var at=projection.Point(tile);
                float size=unit*.014f;
                if(rectTransform.parent.parent is RectTransform viewport)
                {
                    Rect rect=rectTransform.rect;
                    Vector3 world=rectTransform.TransformPoint(new Vector2(rect.xMin+at.x,rect.yMax-at.y));
                    float headroom=viewport.rect.yMax-viewport.InverseTransformPoint(world).y;
                    dusk*=Mathf.SmoothStep(0,1,Mathf.InverseLerp(30,80,headroom));
                }
                if(dusk<.03f)continue;
                g.Push(at.x,at.y,size,size);
                g.Glow(4,4,34,Alpha(stone,dusk*.24f));
                g.Fill("M -19 0 Q -6 -6 16 -2 L 23 3 Q 17 10 -12 10 Z",Alpha(stone,dusk*.47f));
                g.Fill("M -9 0 L -7 -19 L 10 -19 L 12 0 L 4 5 L -5 5 Z",Alpha(stone,dusk*.95f));
                g.Fill("M -21 -16 Q -9 -20 -6 -31 L 8 -31 Q 15 -20 23 -18 Q 12 -12 -3 -12 Z",
                    Alpha(Color.Lerp(stone,chalk,.29f),dusk*.99f));
                g.Stroke("M -16 -17 Q -4 -15 7 -19 L 19 -18",Alpha(chalk,dusk*.31f),.9f);
                g.Pop();
            }
        }

        static Vector2 CourtyardPlanePoint(InkProjection projection,int width,int anchor,Vector2 origin,float x,float y)
        {
            float dx=x-anchor%width,dy=y-anchor/width;
            if(!projection.Angled)return origin+new Vector2(dx,dy)*projection.Unit;
            float rise=(projection.CourtRise(x)-projection.CourtRise(anchor))*1.95f;
            return origin+new Vector2((dx-dy)*projection.HalfWidth,(dx+dy-rise)*projection.HalfHeight);
        }

        sealed class CourtyardCanal
        {
            const int SamplesPerRow=6;
            static readonly float[] ShoreProfile={-.46f,-.08f,.13f,.46f,.77f,.96f,1.04f,1.13f,1.22f,1.41f,1.80f};
            readonly InkLevel level;
            readonly InkProjection projection;
            readonly (int left,int right,bool farBank)[] sections;
            readonly float[] light,haze;
            readonly int first,last,anchor;
            readonly Vector2 origin;

            internal CourtyardCanal(InkLevel level,InkProjection projection)
            {
                this.level=level;
                this.projection=projection;
                sections=new (int,int,bool)[level.Height];
                light=new float[level.Height];
                haze=new float[level.Height];
                first=level.Height;
                last=-1;
                for(int row=0;row<level.Height;row++)
                {
                    int left=level.Width,right=-1;
                    int rowStart=row*level.Width;
                    for(int x=0;x<level.Width;x++)
                    {
                        if(level.Floor[rowStart+x] is not ('~' or '='))continue;
                        left=Mathf.Min(left,x);
                        right=x;
                    }
                    if(right<left)continue;
                    sections[row]=(left,right,right+1<level.Width && level.Floor[rowStart+right+1]!='_');
                    first=Mathf.Min(first,row);
                    last=row;
                }
                if(last<first)return;
                anchor=first*level.Width+sections[first].left;
                origin=projection.Point(anchor);
            }

            internal void Paint(ValleyIllustration g,VertexHelper mesh,Rect rect,float[] lit,float[] dusk,
                Color stone,Color chalk,Color water,int theme)
            {
                if(last<first)return;
                var openWater=Hex(theme==6?"54869A":"629F96");
                var stoneRim=Color.Lerp(stone,chalk,.48f);
                var shade=Color.Lerp(water,Blue,.45f);
                for(int row=first;row<=last;row++)
                {
                    var (left,right,_)=sections[row];
                    float near=0,far=0;
                    for(int x=left;x<=right;x++)
                    {
                        int tile=row*level.Width+x;
                        near=Mathf.Max(near,lit[tile]);
                        far=Mathf.Max(far,dusk[tile]);
                    }
                    light[row]=near;
                    haze[row]=far;
                }

                int offset=mesh.currentVertCount;
                int bands=ShoreProfile.Length;
                int samples=(last-first+3)*SamplesPerRow;
                for(int row=0;row<=samples;row++)
                {
                    float y=first-1.5f+row/(float)SamplesPerRow;
                    SampleSection(y,out float left,out float right,out float near,out float far,out float bank);
                    float fade=Mathf.SmoothStep(0,1,Mathf.Min(y-first+1.5f,last+1.5f-y)*.77f);
                    float exposure=Mathf.Max(near*.83f,far*.69f)*fade;
                    var face=Color.Lerp(water,openWater,near*.84f);
                    for(int band=0;band<bands;band++)
                    {
                        float x=Mathf.LerpUnclamped(left,right,ShoreProfile[band]);
                        var point=OnGround(x,y);
                        Color tone=band switch
                        {
                            0 or 10=>Alpha(face,0),
                            1=>Alpha(shade,exposure*.82f),
                            2=>Alpha(face,exposure),
                            3=>Alpha(Color.Lerp(face,chalk,.10f),exposure*.97f),
                            4=>Alpha(face,exposure*.95f),
                            5=>Alpha(shade,exposure*.96f),
                            6=>Alpha(Color.Lerp(shade,stone,bank*.79f),exposure*.90f),
                            7=>Alpha(stoneRim,exposure*bank*.65f),
                            8=>Alpha(stone,exposure*bank*.76f),
                            _=>Alpha(stone,exposure*bank*.41f)
                        };
                        mesh.AddVert(new Vector2(rect.xMin+point.x,rect.yMax-point.y),tone,Vector2.zero);
                        if(row==0 || band==0)continue;
                        int cell=offset+row*bands+band;
                        mesh.AddTriangle(cell-bands-1,cell-bands,cell);
                        mesh.AddTriangle(cell-bands-1,cell,cell-1);
                    }
                }

                for(int row=first;row<=last;row++)
                {
                    float y=row-.21f+(row*7%5)*.069f;
                    SampleSection(y,out float left,out float right,out float near,out float far,out float bank);
                    var glint=Color.Lerp(water,Pale,.49f);
                    float shimmer=near*.40f+far*.15f;
                    g.Thread(OnGround(Mathf.Lerp(left,right,.13f),y+.08f),OnGround(Mathf.Lerp(left,right,.49f),y-.07f),
                        OnGround(Mathf.Lerp(left,right,.84f),y+.025f),Alpha(glint,shimmer),projection.Angled?1.1f:1.35f);
                    if(row%3!=1)
                        g.Thread(OnGround(Mathf.Lerp(left,right,.34f),y+.37f),OnGround(Mathf.Lerp(left,right,.51f),y+.30f),
                            OnGround(Mathf.Lerp(left,right,.68f),y+.35f),Alpha(glint,shimmer*.61f),.92f,9);
                    if(row%3==1 && far>.09f && bank>.45f)
                    {
                        var greens=Color.Lerp(stone,Jade,.24f);
                        PaintBankShrub(g,OnGround(right+.43f,y+.14f),projection.Unit*.023f,
                            Alpha(greens,far*.95f),Alpha(stoneRim,far*.72f));
                    }
                }
            }

            void SampleSection(float y,out float left,out float right,out float near,out float far,out float bank)
            {
                float p=Mathf.Clamp(y,first,last);
                int i=Mathf.FloorToInt(p),j=Mathf.Min(last,i+1);
                float t=Mathf.SmoothStep(0,1,p-i);
                float meander=Mathf.Sin(y*1.93f)*.10f;
                left=Mathf.Lerp(sections[i].left,sections[j].left,t)-.53f+meander;
                right=Mathf.Lerp(sections[i].right,sections[j].right,t)+.53f+meander*.69f;
                near=Mathf.Lerp(Blur(light,i),Blur(light,j),t);
                far=Mathf.Lerp(Blur(haze,i),Blur(haze,j),t);
                bank=Mathf.Lerp(sections[i].farBank?1:0,sections[j].farBank?1:0,t);
            }

            float Blur(float[] values,int row)=>.54f*values[row]+.23f*(values[Mathf.Max(first,row-1)]+values[Mathf.Min(last,row+1)]);
            Vector2 OnGround(float x,float y)=>CourtyardPlanePoint(projection,level.Width,anchor,origin,x,y);

            static void PaintBankShrub(ValleyIllustration g,Vector2 at,float scale,Color shade,Color rim)
            {
                g.Push(at.x,at.y,scale,scale);
                g.Fill("M -15 4 Q -18 1 -12 -3 Q -13 -10 -6 -10 Q -3 -20 4 -14 Q 9 -15 12 -9 Q 20 -7 17 2 Q 4 9 -15 4 Z",shade);
                g.Stroke("M -7 3 Q -3 -1 -4 -7",rim,1.06f);
                g.Stroke("M -4 5 Q 4 1 7 -6",rim,1.13f);
                g.Pop();
            }
        }

        // Sampling one continuous pigment field leaves room for broad banks and fog
        // without drawing the socket, paver or wall edges of the inactive court.
        sealed class CourtyardMistField
        {
            const int Subdivisions=4,Margin=6;
            readonly InkLevel level;
            readonly int columns,rows;
            readonly bool[] ground,channel,bank;
            readonly Vector2[] positions;
            readonly float[] opacity,cloud;
            readonly SamplingAxis horizontal,vertical;

            internal CourtyardMistField(InkLevel level,InkProjection projection,bool upper)
            {
                this.level=level;
                columns=level.Width*Subdivisions+Margin*2+1;
                rows=level.Height*Subdivisions+Margin*2+1;
                horizontal=new SamplingAxis(columns);
                vertical=new SamplingAxis(rows);
                ground=new bool[level.Floor.Length];
                channel=new bool[ground.Length];
                bank=new bool[ground.Length];
                positions=new Vector2[columns*rows];
                opacity=new float[positions.Length];
                cloud=new float[positions.Length];
                bool split=projection.Angled && level.Mirrors.Length==2;
                int anchor=Array.FindIndex(level.Floor,mark=>mark!='_');
                for(int tile=ground.Length-1;tile>=0;tile--)
                {
                    char mark=level.Floor[tile];
                    ground[tile]=mark!='_' && (!split || projection.IsUpperTerrace(tile)==upper);
                    channel[tile]=mark is '~' or '=';
                    bank[tile]=mark=='#';
                    if(ground[tile])anchor=tile;
                }
                Vector2 origin=projection.Point(anchor);
                for(int row=0;row<rows;row++)
                for(int col=0;col<columns;col++)
                {
                    int i=row*columns+col;
                    float x=GridCoordinate(col),y=GridCoordinate(row);
                    positions[i]=CourtyardPlanePoint(projection,level.Width,anchor,origin,x,y);
                    cloud[i]=.53f+.29f*Mathf.Sin(x*.79f+y*1.14f)+.12f*Mathf.Sin(x*1.73f-y*.39f);
                }
            }

            internal void Paint(VertexHelper mesh,Rect rect,float[] ink,Color stone,Color chalk,Color water)
            {
                int offset=mesh.currentVertCount;
                for(int row=0;row<rows;row++)
                for(int col=0;col<columns;col++)
                {
                    int i=row*columns+col;
                    Sample(col,row,ink,out float density,out float pool,out float ridge);
                    float wet=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.16f,.74f,pool));
                    float highlight=(.14f+cloud[i]*.32f)*(1-ridge*.56f);
                    var tone=Color.Lerp(Color.Lerp(stone,chalk,highlight),water,wet*.92f);
                    tone.a=opacity[i]=Mathf.SmoothStep(0,.82f,Mathf.InverseLerp(.018f,.66f,density))*(.84f+cloud[i]*.16f);
                    Vector2 p=positions[i];
                    mesh.AddVert(new Vector2(rect.xMin+p.x,rect.yMax-p.y),tone,Vector2.zero);
                }
                for(int row=0;row<rows-1;row++)
                for(int col=0;col<columns-1;col++)
                {
                    int a=row*columns+col,b=a+1,c=a+columns,d=c+1;
                    if(opacity[a]+opacity[b]+opacity[c]+opacity[d]<.008f)continue;
                    mesh.AddTriangle(offset+a,offset+b,offset+d);
                    mesh.AddTriangle(offset+a,offset+d,offset+c);
                }
            }

            void Sample(int col,int row,float[] ink,out float density,out float pool,out float ridge)
            {
                float wet=0,wall=0;
                density=0;
                for(int j=0;j<4;j++)
                {
                    int y=vertical.Base[row]+j;
                    if(y<0 || y>=level.Height)continue;
                    float wy=vertical.Weights[row][j];
                    for(int i=0;i<4;i++)
                    {
                        int x=horizontal.Base[col]+i;
                        if(x<0 || x>=level.Width)continue;
                        int tile=y*level.Width+x;
                        if(!ground[tile])continue;
                        float weight=horizontal.Weights[col][i]*wy*ink[tile];
                        density+=weight;
                        if(channel[tile])wet+=weight;
                        if(bank[tile])wall+=weight;
                    }
                }
                float divisor=Mathf.Max(.008f,density);
                pool=wet/divisor;
                ridge=wall/divisor;
            }

            static float GridCoordinate(int index)=>(index-Margin)/(float)Subdivisions;

            sealed class SamplingAxis
            {
                internal readonly int[] Base;
                internal readonly Vector4[] Weights;

                internal SamplingAxis(int count)
                {
                    Base=new int[count];
                    Weights=new Vector4[count];
                    for(int i=0;i<count;i++)
                    {
                        float position=GridCoordinate(i);
                        int cell=Mathf.FloorToInt(position);
                        Base[i]=cell-1;
                        float t=position-cell,s=1-t;
                        Weights[i]=new Vector4(s*s*s,4-6*t*t+3*t*t*t,4-6*s*s+3*s*s*s,t*t*t)/6;
                    }
                }
            }
        }
    }
}
