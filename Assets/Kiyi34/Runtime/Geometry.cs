using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static System.Math;

namespace Kiyi
{
    // A district is baked into a single indexed mesh. uv.x carries a surface ID.
    // No renderer, material or collider per window, spoke or road stripe.
    public sealed class Geometry
    {
        public enum Surface { Matte, Paint, Glass, Lamp, Window, Asphalt, Sea, Sidewalk, Shade, Rubber, Metal, Signal, Wake }
        public const int Ink=0x172135, Glass=0x203849, Steel=0x5a6070, Ivory=0xffefd1, Gold=0xffbe32,
            Orange=0xff5b2e, Red=0xd52636, Mint=0x48ffcb, Blue=0x2399ff, Tire=0x151725;
        public readonly List<Vector3> Vertices=new List<Vector3>(1024);
        public readonly List<Vector3> Normals=new List<Vector3>(1024);
        public readonly List<Vector2> UV=new List<Vector2>(1024);
        public readonly List<Color32> Colors=new List<Color32>(1024);
        public readonly List<int> Indices=new List<int>(1536);
        public int Count=>Vertices.Count;
        public static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        public static Color32 RGB(int code)=>new Color32((byte)(code>>16),(byte)(code>>8),(byte)code,255);
        public static int Tone(int code,float f) => Min(255,(int)((code>>16)*f))<<16|Min(255,(int)((code>>8&255)*f))<<8|Min(255,(int)((code&255)*f));
        static Vector3 Unit(Vector3 p){
            float l=(float)Sqrt(p.x*p.x+p.y*p.y+p.z*p.z);
            return l<.000001f?Vector3.up:p/l;
        }
        void Add(Vector3 p,Vector3 n,Color32 color,Surface surface,float edge){
            Vertices.Add(p);Normals.Add(n);Colors.Add(color);UV.Add(new Vector2((int)surface,edge));
        }
        public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int tint,Surface type=Surface.Matte){
            int i=Count;
            var normal=Unit(Vector3.Cross(b-a,c-a));var rgb=RGB(tint);
            Add(a,normal,rgb,type,0);Add(b,normal,rgb,type,0);
            Add(c,normal,rgb,type,1);Add(d,normal,rgb,type,1);
            Indices.Add(i);Indices.Add(i+1);Indices.Add(i+2);
            Indices.Add(i);Indices.Add(i+2);Indices.Add(i+3);
        }
        public void Tri(Vector3 a,Vector3 b,Vector3 c,int tint,Surface type=Surface.Matte){
            int i=Count;var normal=Unit(Vector3.Cross(b-a,c-a));var rgb=RGB(tint);
            Add(a,normal,rgb,type,0);Add(b,normal,rgb,type,0);Add(c,normal,rgb,type,1);
            Indices.Add(i);Indices.Add(i+1);Indices.Add(i+2);
        }
        public void Floor(float x,float y,float z,float w,float d,int col,Surface type=Surface.Matte,float rise=0){
            float a=x-w*.5f,b=x+w*.5f,f=z-d*.5f,g=z+d*.5f;
            Quad(V(a,y-rise,f),V(a,y-rise,g),V(b,y+rise,g),V(b,y+rise,f),col,type);
        }
        public void Panel(float x,float y,float z,float w,float h,int col,Surface type=Surface.Matte){
            float a=x-w*.5f,b=x+w*.5f;
            Quad(V(b,y,z),V(a,y,z),V(a,y+h,z),V(b,y+h,z),col,type);
        }
        public void Box(float x,float y,float z,float w,float h,float d,int col,Surface type=Surface.Matte,bool bottom=false){
            float a=x-w*.5f,b=x+w*.5f,f=z-d*.5f,g=z+d*.5f,t=y+h;
            Quad(V(a,y,f),V(a,y,g),V(a,t,g),V(a,t,f),col,type);
            Quad(V(b,y,g),V(b,y,f),V(b,t,f),V(b,t,g),col,type);
            Quad(V(a,y,g),V(b,y,g),V(b,t,g),V(a,t,g),col,type);
            Quad(V(b,y,f),V(a,y,f),V(a,t,f),V(b,t,f),col,type);
            Floor(x,t,z,w,d,col,type);
            if(bottom)Quad(V(a,y,f),V(b,y,f),V(b,y,g),V(a,y,g),col,type);
        }
        public void Tube(float x,float y,float z,float r,float h,int color,int sides=10,float top=-1,Surface type=Surface.Matte){
            if(top<0)top=r;
            var lo=V(x,y,z);var hi=V(x,y+h,z);
            for(int i=0;i<sides;i++){
                double a=i*PI*2/sides,b=(i+1)*PI*2/sides;
                var u=V((float)Sin(a),0,(float)Cos(a));var v=V((float)Sin(b),0,(float)Cos(b));
                if(top>0){
                    Quad(lo+r*u,lo+r*v,hi+top*v,hi+top*u,color,type);
                    Tri(hi,hi+top*u,hi+top*v,color,type);
                }else Tri(lo+r*u,lo+r*v,hi,color,type);
            }
        }
        public void Strut(Vector3 a,Vector3 b,float r,float t,int color,int sides=6,Surface type=Surface.Matte){
            var dir=Unit(b-a);
            var right=Unit(Vector3.Cross(dir,Abs(dir.y)<.96f?Vector3.up:Vector3.right));
            var up=Vector3.Cross(dir,right);
            for(int i=0;i<sides;i++){
                double u=i*2*PI/sides,v=(i+1)*2*PI/sides;
                var p=right*(float)Cos(u)+up*(float)Sin(u);
                var q=right*(float)Cos(v)+up*(float)Sin(v);
                Quad(a+p*r,a+q*r,b+q*t,b+p*t,color,type);
                Tri(b,b+p*t,b+q*t,color,type);
            }
        }
        public void Rotate(int start,float angle,float x=0,float y=0,float z=0){
            float s=(float)Sin(angle),c=(float)Cos(angle);
            for(int i=start;i<Count;i++){
                var v=Vertices[i];var n=Normals[i];
                Vertices[i]=V(x+v.x*c+v.z*s,y+v.y,z+v.z*c-v.x*s);
                Normals[i]=V(n.x*c+n.z*s,n.y,n.z*c-n.x*s);
            }
        }
        public void Pitch(int start,float angle,Vector3 pivot){
            float s=(float)Sin(angle),c=(float)Cos(angle);
            for(int i=start;i<Count;i++){
                var v=Vertices[i]-pivot;var n=Normals[i];
                Vertices[i]=V(v.x,v.y*c-v.z*s,v.y*s+v.z*c)+pivot;
                Normals[i]=V(n.x,n.y*c-n.z*s,n.y*s+n.z*c);
            }
        }
        public void Ellipse(float x,float y,float z,float w,float d,int color,int sides=14,Surface type=Surface.Shade){
            for(int i=0;i<sides;i++){
                double a=i*2*PI/sides,b=(i+1)*2*PI/sides;
                Tri(V(x,y,z),V(x+w*(float)Sin(a),y,z+d*(float)Cos(a)),
                    V(x+w*(float)Sin(b),y,z+d*(float)Cos(b)),color,type);
            }
        }
        public Mesh Bake(string name){
            var mesh=new Mesh{name=name};
            if(Count>65534)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(Vertices);mesh.SetNormals(Normals);mesh.SetColors(Colors);
            mesh.SetUVs(0,UV);mesh.SetTriangles(Indices,0,true);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }

    public sealed class MeshKit : IDisposable
    {
        readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
        public readonly Material Lit;
        public int Vertices { get;private set; }
        public int Count=>meshes.Count;
        public MeshKit(){
            var shader=Resources.Load<Shader>("KiyiLit");
            if(shader==null||!shader.isSupported)shader=Shader.Find("Standard");
            Lit=new Material(shader){name="Kıyı • ortak yüzey",enableInstancing=true};
        }
        public Mesh Cache(string id,Func<Geometry> build){
            if(!meshes.TryGetValue(id,out var mesh)){
                var g=build();Vertices+=g.Count;
                mesh=g.Bake(id);meshes.Add(id,mesh);
            }
            return mesh;
        }
        public Transform Spawn(Transform parent,Mesh mesh,Vector3 local,bool shadows=true){
            var go=new GameObject(mesh.name);
            go.transform.SetParent(parent,false);go.transform.localPosition=local;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=Lit;
            renderer.shadowCastingMode=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            return go.transform;
        }
        public void Dispose(){
            foreach(var m in meshes.Values)UnityEngine.Object.Destroy(m);
            UnityEngine.Object.Destroy(Lit);
        }
    }
}
