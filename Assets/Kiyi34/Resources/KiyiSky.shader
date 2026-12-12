Shader "Kiyi/Sky" {
 SubShader {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float4 _Harbour, _Horizon, _KiyiSun;
   struct skyOut { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
   skyOut vert(float4 vertex:POSITION){
    skyOut o; o.pos=UnityObjectToClipPos(vertex);o.ray=vertex.xyz;return o;
   }
   float hash(float2 a) {return frac(sin(dot(a,float2(14.17,35.633)))*7281.95);}
   float noise(float2 a){
    float2 f=frac(a),p=floor(a);f=f*f*(3-2*f);
    return lerp(lerp(hash(p),hash(p+float2(1,0)),f.x),
       lerp(hash(p+float2(0,1)),hash(p+1),f.x),f.y);
   }
   float4 frag(skyOut i):SV_Target {
    float3 d=normalize(i.ray);
    float h=saturate(d.y);
    float night=_Harbour.x, rain=_Harbour.y;
    float3 zenith=lerp(float3(.10,.43,.77),float3(.025,.042,.13),night);
    float3 sky=lerp(_Horizon.rgb,zenith,saturate(pow(h,.65)*1.34));
    float glow=saturate(dot(d,_KiyiSun.xyz));
    sky+=float3(1,.52,.17)*pow(glow,17)*.38*(1-rain);
    sky+=float3(1,.82,.60)*smoothstep(.99937,.99944,glow);
    float2 p=d.xz/(h+.09)*2;
    float2 st=p*39;
    sky+=night*step(.995,hash(floor(st)))*smoothstep(.14,.01,length(frac(st)-.5))*saturate(h*2);
    p.x+=_Harbour.z*.011;
    float cloud=noise(p)*.55+noise(p*2.1)*.28+noise(p*5)*.13+noise(p*11)*.04;
    float3 cloudColor=lerp(float3(1,.94,.87),float3(.27,.28,.42),night)*(1-rain*.41);
    sky=lerp(sky,cloudColor,smoothstep(.48-rain*.34,.77,cloud)*saturate(h*7)*.87);
    return float4(sky,1);
   }
   ENDCG
  }
 }
}
