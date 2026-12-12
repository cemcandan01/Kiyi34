using System;
using Kiyi;
using static System.Math;

class Models
{
    static int count,triangles;
    static void Verify(string name,Geometry g){
        if(g.Count<3||g.Count!=g.Colors.Count||g.Count!=g.UV.Count||
           g.Count!=g.Normals.Count||g.Indices.Count%3!=0)throw new Exception("Buffers: "+name);
        for(int i=0;i<g.Count;i++){
            float sq=g.Vertices[i].sqrMagnitude;
            if(float.IsNaN(sq)||float.IsInfinity(sq)||Abs(g.Normals[i].sqrMagnitude-1)>.001f)
                throw new Exception("Invalid vertex: "+name+" / "+i);
        }
        foreach(int index in g.Indices)if(index<0||index>=g.Count)throw new Exception("Index: "+name);
        triangles+=g.Indices.Count/3;count++;
    }
    public static void Main(){
        for(int i=0;i<23;i++)for(int j=0;j<3;j++)Verify("Block "+i+" LOD "+j,Quarter.Build(i,j));
        for(int i=0;i<7;i++)for(int j=0;j<(i==0?4:3);j++)Verify("Person "+i,People.Make(i,(People.Part)j));
        for(int i=0;i<13;i++){
            Model model=(Model)i;
            Verify(model.ToString(),Coachwork.Body(model,Spec.All[i].Paint));
            if(i<9){
                Verify("Traffic "+i,Coachwork.Car(model,Spec.All[i].Paint,true,true));
                for(int k=1;k<Spec.Colors.Length;k++)Verify("Paint "+k,Coachwork.Car(model,Spec.Colors[k]));
            }
            if(i<10)for(int w=0;w<(i==9?2:4);w++){
                var centre=Coachwork.Axle(model,w);
                if(Abs(centre.y-Coachwork.Radius(model))>.0001f)throw new Exception("Floating wheel");
            }
        }
        Verify("Wheel",Coachwork.Wheel());Verify("Rim",Coachwork.Wheel(true));Verify("Propeller",Coachwork.Propeller());
        Verify("Airport",StraitScenery.AirportMesh());Verify("Docks",StraitScenery.ContainersMesh());
        Verify("Border",StraitScenery.Boundary());Verify("Water",StraitScenery.Sea());
        Verify("Cart",StraitScenery.FoodCart());Verify("Bridge",StraitScenery.BridgeSpan(Geometry.Red));
        Verify("Quay",StraitScenery.Quay(false));Verify("Link",StraitScenery.Quay(true));
        for(int i=0;i<4;i++)Verify("Port "+i,StraitScenery.Port(i));
        Console.WriteLine("PASS "+count+" meshes / "+triangles+" triangles across all variants");
    }
}
