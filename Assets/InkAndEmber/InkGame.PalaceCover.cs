using System.IO;
using Jingyu;
using UnityEngine;
using UnityEngine.UI;
using static Jingyu.ValleyCanvas;

namespace InkEmber
{
    public sealed partial class InkGame
    {
        Texture2D palaceCover;

        void DrawPalaceCover()
        {
            var painting=PalaceCoverPainting();
            if(painting)
            {
                var art=Box(page,"Lanterns over Jingyu Valley",0,0,W,H).gameObject.AddComponent<RawImage>();
                art.texture=painting;
                art.raycastTarget=false;
            }
            else
                InkArt.Mount(Box(page,"Sunrise over Jingyu Valley",-360,-360,W+720,H+720),
                    null,1,0,false,true,still);

            var design=Box(page,"Ci Palace cover ornament",0,0,W,H).gameObject.AddComponent<InkPalaceCover>();
            design.raycastTarget=false;
            Type(page,"Ci Palace",80,202,651,130,116,Hex("FFF0D7"),TextAnchor.MiddleLeft,true);
            Type(page,"词宫",85,327,420,104,75,Hex("EAC285"));
            Type(page,"Build Mandarin sentences in Jingyu Valley.",87,444,604,66,26,Hex("F3E2C8"));
        }

        Texture2D PalaceCoverPainting()
        {
            if(palaceCover)return palaceCover;
            palaceCover=Resources.Load<Texture2D>("Jingyu/Art/title");
            if(palaceCover)return palaceCover;
            string path=Path.Combine(Application.streamingAssetsPath,"CiPalace","cover.jpg");
            if(!File.Exists(path))return null;
            try
            {
                var pixels=File.ReadAllBytes(path);
                var painting=new Texture2D(2,2,TextureFormat.RGB24,false) {
                    wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear,name="Jingyu Valley at dusk"
                };
                if(painting.LoadImage(pixels,true))
                {
                    palaceCover=painting;
                    return palaceCover;
                }
                Destroy(painting);
            }
            catch(IOException)
            {
                // The procedural cover also works when the standalone illustration is unavailable.
            }
            return null;
        }
    }

    internal sealed class InkPalaceCover : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect=rectTransform.rect;
            var draw=new ValleyIllustration(mesh,Matrix4x4.TRS(new Vector3(rect.xMin,rect.yMax,0),
                Quaternion.identity,new Vector3(1,-1,1)),Mathf.Abs(rectTransform.lossyScale.x));
            var brass=Hex("E7BB77");
            var wine=Hex("361820");
            int offset=mesh.currentVertCount;
            AddWashColumn(mesh,rect,0,Alpha(wine,.92f));
            AddWashColumn(mesh,rect,rect.width*.31f,Alpha(wine,.82f));
            AddWashColumn(mesh,rect,rect.width*.50f,Alpha(wine,.28f));
            AddWashColumn(mesh,rect,rect.width*.70f,Alpha(wine,0));
            for(int i=0;i<3;i++)
            {
                int left=offset+i*2,right=left+2;
                mesh.AddTriangle(left,left+1,right);
                mesh.AddTriangle(left+1,right+1,right);
            }

            draw.Quad(0,0,rect.width,rect.height,Alpha(Hex("160F16"),.13f));
            draw.Stroke("M 28 28 L 1412 28 L 1412 782 L 28 782 Z",Alpha(brass,.36f),1.1f);
            draw.Stroke("M 36 36 L 1404 36 L 1404 774 L 36 774 Z",Alpha(brass,.13f),.8f);
            Corner(draw,28,28,1,1,brass);
            Corner(draw,1412,28,-1,1,brass);
            Corner(draw,28,782,1,-1,brass);
            Corner(draw,1412,782,-1,-1,brass);

            draw.Push(109,166);
            draw.Shape("M -21 -16 L -16 -21 L 16 -21 L 21 -16 L 21 16 L 16 21 L -16 21 L -21 16 Z",
                Alpha(Hex("8F3F36"),.91f),Alpha(brass,.81f),1.1f);
            draw.Stroke("M -13 -1 Q -5 -5 0 -12 Q 5 -5 13 -1 L -13 -1",brass,1.25f);
            draw.Stroke("M -8 2 L -8 11 L 8 11 L 8 2",Alpha(brass,.87f),1.4f);
            draw.Stroke("M 0 3 L 0 11",brass,1.1f);
            draw.Pop();
            draw.Stroke("M 146 166 L 244 166",Alpha(brass,.54f),1.1f);
            draw.Fill("M 247 166 L 252 162 L 257 166 L 252 170 Z",Alpha(brass,.75f));
        }

        static void AddWashColumn(VertexHelper mesh,Rect rect,float x,Color ink)
        {
            mesh.AddVert(new Vector2(rect.xMin+x,rect.yMin),ink,Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin+x,rect.yMax),ink,Vector2.zero);
        }

        static void Corner(ValleyIllustration draw,float x,float y,float sx,float sy,Color brass)
        {
            draw.Push(x,y,sx,sy);
            draw.Stroke("M 0 49 L 0 0 L 49 0",Alpha(brass,.62f),1.5f);
            draw.Stroke("M 11 34 L 11 11 L 34 11 L 34 24 L 24 24 L 24 11",Alpha(brass,.56f),1.4f);
            draw.Pop();
        }
    }
}
