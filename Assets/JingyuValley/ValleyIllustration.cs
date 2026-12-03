using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace Jingyu
{
    // Small retained paths for the paper puppets. All curves are sampled once, in art units.
    internal sealed class ValleyIllustration
    {
        sealed class Silhouette
        {
            public readonly List<Vector2> points = new List<Vector2>();
            public readonly List<int> triangles = new List<int>();
            public bool closed;
            public Vector2[] miters;
            public float winding;
        }

        static readonly Dictionary<string, Silhouette> paths = new Dictionary<string, Silhouette>();
        readonly Stack<Matrix4x4> poses = new Stack<Matrix4x4>(8);
        readonly VertexHelper mesh;
        Matrix4x4 pose;
        readonly float pixelsPerUnit;

        public ValleyIllustration(VertexHelper mesh, Matrix4x4 pose, float pixelsPerUnit)
        {
            this.mesh = mesh;
            this.pose = pose;
            this.pixelsPerUnit = Mathf.Max(.05f, pixelsPerUnit);
        }
        // uGUI overlay geometry does not receive camera MSAA. A subpixel fringe preserves brush edges at small card sizes.
        float Feather {
            get {
                float x=Mathf.Sqrt(pose.m00*pose.m00+pose.m10*pose.m10);
                float y=Mathf.Sqrt(pose.m01*pose.m01+pose.m11*pose.m11);
                return .85f / Mathf.Max(.05f, pixelsPerUnit * (x+y)*.5f);
            }
        }
        public static Color Hex(int rgb, float alpha = 1f) => new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, alpha);
        public static Color Alpha(Color c,float a) { c.a *= a; return c; }
        public void Push(float x, float y, float sx=1, float sy=1, float angle=0)
        {
            poses.Push(pose);
            pose = pose * Matrix4x4.TRS(new Vector3(x,y,0), Quaternion.Euler(0,0,angle), new Vector3(sx,sy,1));
        }
        public void Pop() { pose = poses.Pop(); }
        public float Opacity { get; set; } = 1f;
        public bool LiveStage { get; set; }
        public bool PaintingFigure { get; set; }
        public bool HasPigment => LiveStage && PaintingFigure;
        void Vertex(Vector2 p, Color col)
        {
            Vector3 position = pose.MultiplyPoint3x4(p);
            col.a *= Opacity;
            // Grain stays on the original shape when the actor or its joint moves.
            Vector2 uv = HasPigment ? p * .0049f + new Vector2(.51f,.53f) : Vector2.zero;
            mesh.AddVert(position, (Color32)col, uv);
        }
        static float Cross(Vector2 a,Vector2 b) => a.x*b.y-a.y*b.x;
        static Silhouette Parse(string data)
        {
            if(paths.TryGetValue(data,out var cached)) return cached;
            var shape = new Silhouette();
            var seq = data.Split(new[]{' ',','}, StringSplitOptions.RemoveEmptyEntries);
            int j=0;
            Vector2 Point() => new Vector2(float.Parse(seq[j++],CultureInfo.InvariantCulture),float.Parse(seq[j++],CultureInfo.InvariantCulture));
            void Add(Vector2 p) { if(shape.points.Count==0 || (shape.points[shape.points.Count-1]-p).sqrMagnitude>.00001f) shape.points.Add(p); }
            while(j<seq.Length)
            {
                string op = seq[j++];
                if(op=="M" || op=="L") { Add(Point()); continue; }
                if(op=="Z") { shape.closed=true; continue; }
                Vector2 a=shape.points[shape.points.Count-1], b=Point(), c=Point();
                if(op=="Q")
                {
                    int steps=Mathf.Clamp(Mathf.CeilToInt((Vector2.Distance(a,b)+Vector2.Distance(b,c))/7),3,14);
                    for(int i=1;i<=steps;i++){ float t=(float)i/steps,s=1-t; Add(s*s*a+2*s*t*b+t*t*c); }
                }
                else if(op=="C")
                {
                    Vector2 d=Point(); int steps=Mathf.Clamp(Mathf.CeilToInt((Vector2.Distance(a,b)+Vector2.Distance(b,c)+Vector2.Distance(c,d))/7),4,18);
                    for(int i=1;i<=steps;i++){ float t=(float)i/steps,s=1-t; Add(s*s*s*a+3*s*s*t*b+3*s*t*t*c+t*t*t*d); }
                }
                else throw new FormatException("Unknown valley art command " + op);
            }
            var p=shape.points;
            if(p.Count>2 && (p[p.Count-1]-p[0]).sqrMagnitude<.00001f) {p.RemoveAt(p.Count-1);shape.closed=true;}
            if(shape.closed && p.Count>2)
            {
                var indices=new List<int>(p.Count);
                float area=0;
                for(int i=0;i<p.Count;i++) area+=Cross(p[i],p[(i+1)%p.Count]);
                shape.winding=Mathf.Sign(area);
                for(int i=0;i<p.Count;i++) indices.Add(area>0?i:p.Count-1-i);
                int guard=p.Count*p.Count;
                while(indices.Count>2 && guard-->0)
                {
                    bool found=false;
                    for(int i=0;i<indices.Count;i++)
                    {
                        int ia=indices[(i+indices.Count-1)%indices.Count],ib=indices[i],ic=indices[(i+1)%indices.Count];
                        Vector2 a=p[ia],b=p[ib],c=p[ic];
                        float elbow=Cross(b-a,c-a);
                        if(Mathf.Abs(elbow)<.00001f){indices.RemoveAt(i);found=true;break;}
                        if(elbow<0) continue;
                        bool clear=true;
                        for(int k=0;k<indices.Count && clear;k++)
                        {
                            int f=indices[k];if(f==ia||f==ib||f==ic) continue;
                            var q=p[f];
                            if(Cross(b-a,q-a)>.00001f && Cross(c-b,q-b)>.00001f && Cross(a-c,q-c)>.00001f) clear=false;
                        }
                        if(!clear) continue;
                        shape.triangles.Add(ia);shape.triangles.Add(ib);shape.triangles.Add(ic);indices.RemoveAt(i);found=true;break;
                    }
                    if(!found) break;
                }
            }
            int count=p.Count;
            shape.miters=new Vector2[count];
            for(int i=0;i<count;i++)
            {
                Vector2 a=Left(p[i]-p[(i+count-1)%count]), b=Left(p[(i+1)%count]-p[i]);
                if(!shape.closed && i==0) a=b;
                if(!shape.closed && i==count-1) b=a;
                Vector2 n=(a+b).normalized;
                shape.miters[i]=n/Mathf.Max(.53f,Vector2.Dot(n,b));
            }
            paths[data]=shape;return shape;
        }
        public void Fill(string path, Color c)
        {
            var s=Parse(path);int offset=mesh.currentVertCount;
            for(int i=0;i<s.points.Count;i++) Vertex(s.points[i],c);
            for(int i=0;i<s.triangles.Count;i+=3) mesh.AddTriangle(offset+s.triangles[i],offset+s.triangles[i+1],offset+s.triangles[i+2]);
            int count=s.points.Count;
            if(!s.closed || count<3) return;
            Color fade=Alpha(c,0);float expansion=-s.winding*Feather*.71f;
            for(int i=0;i<count;i++) Vertex(s.points[i]+s.miters[i]*expansion,fade);
            for(int i=0;i<count;i++)
            {
                int a=offset+i,b=offset+(i+1)%count;
                mesh.AddTriangle(a,b,a+count);mesh.AddTriangle(b,b+count,a+count);
            }
        }
        static Vector2 Left(Vector2 v) { float length=v.magnitude;return length<.00001f ? Vector2.zero : new Vector2(-v.y/length,v.x/length); }
        public void Stroke(string path, Color c, float width=1.5f)
        {
            var shape=Parse(path);var p=shape.points;int count=p.Count;if(count<2) return;
            int start=mesh.currentVertCount;
            float feather=Feather,inner=Mathf.Max(.025f,width*.5f-feather*.25f),outer=width*.5f+feather*.55f;
            var fade=Alpha(c,0);
            for(int i=0;i<count;i++)
            {
                Vector2 n=shape.miters[i];
                Vertex(p[i]-n*outer,fade);Vertex(p[i]-n*inner,c);
                Vertex(p[i]+n*inner,c);Vertex(p[i]+n*outer,fade);
            }
            for(int i=0;i<(shape.closed?count:count-1);i++)
            {
                int a=start+i*4,b=start+((i+1)%count)*4;
                for(int strip=0;strip<3;strip++) {
                    mesh.AddTriangle(a+strip,b+strip,a+strip+1);
                    mesh.AddTriangle(b+strip,b+strip+1,a+strip+1);
                }
            }
        }
        // A live quadratic for a kite string, wake, or sightline. Animated coordinates never
        // enter the cache of immutable, authored paths.
        public void Thread(Vector2 from,Vector2 bend,Vector2 to,Color ink,float width,int steps=12)
        {
            if(ink.a<=0 || width<=0)return;
            int start=mesh.currentVertCount; float feather=Feather;
            float inner=Mathf.Max(.025f,width*.5f-feather*.25f),outer=width*.5f+feather*.55f;
            Color fade=Alpha(ink,0);
            for(int i=0;i<=steps;i++){
                float t=i/(float)steps,s=1-t;
                Vector2 pos=s*s*from+2*s*t*bend+t*t*to;
                Vector2 normal=Left(s*(bend-from)+t*(to-bend));
                Vertex(pos-normal*outer,fade);Vertex(pos-normal*inner,ink);
                Vertex(pos+normal*inner,ink);Vertex(pos+normal*outer,fade);
                if(i==0)continue;
                int a=start+4*(i-1),b=a+4;
                for(int j=0;j<3;j++){
                    mesh.AddTriangle(a+j,b+j,a+j+1);mesh.AddTriangle(b+j,b+j+1,a+j+1);
                }
            }
        }
        public void Shape(string path,Color fill,Color edge,float width=1.15f){ Fill(path,fill);Stroke(path,edge,width); }
        public void Ellipse(float x,float y,float rx,float ry,Color col,int steps=20)
        {
            if(rx<=0||ry<=0||col.a<=0) return;int start=mesh.currentVertCount;Vertex(new Vector2(x,y),col);
            for(int i=0;i<steps;i++){float a=i*(Mathf.PI*2/steps);Vertex(new Vector2(x+Mathf.Cos(a)*rx,y+Mathf.Sin(a)*ry),col);}
            for(int i=0;i<steps;i++)mesh.AddTriangle(start,start+i+1,start+(i+1)%steps+1);
            float feather=Feather*.68f;var fade=Alpha(col,0);
            for(int i=0;i<steps;i++) {float a=i*(Mathf.PI*2/steps);Vertex(new Vector2(x+Mathf.Cos(a)*(rx+feather),y+Mathf.Sin(a)*(ry+feather)),fade);}
            for(int i=0;i<steps;i++) {
                int a=start+1+i,b=start+1+(i+1)%steps;
                mesh.AddTriangle(a,b,a+steps);mesh.AddTriangle(b,b+steps,a+steps);
            }
        }
        public void Glow(float x,float y,float r,Color color)
        {
            if(color.a<=0 || r<=0) return;int start=mesh.currentVertCount;Vertex(new Vector2(x,y),color);
            Color rim=Alpha(color,0);const int n=24;
            for(int i=0;i<n;i++){float a=i*(Mathf.PI*2/n);Vertex(new Vector2(x+r*Mathf.Cos(a),y+r*Mathf.Sin(a)),rim);}
            for(int i=0;i<n;i++) mesh.AddTriangle(start,start+1+i,start+1+(i+1)%n);
        }
        public void Quad(float x,float y,float w,float h,Color c)
        {
            int n=mesh.currentVertCount; Vertex(new Vector2(x,y),c);Vertex(new Vector2(x+w,y),c);Vertex(new Vector2(x+w,y+h),c);Vertex(new Vector2(x,y+h),c);
            mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
        }
    }
}
