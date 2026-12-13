Shader "Kiyi/Harbour"
{
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull Off
  Pass {
   Tags { "LightMode"="ForwardBase" }
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
   #pragma multi_compile_instancing
   #pragma multi_compile_fog
   #include "UnityCG.cginc"
   #include "Lighting.cginc"
   #include "AutoLight.cginc"
   float4 _Harbour; // night, wet, simulation time, detail
   float4 _Horizon;
   float4 _Headlights; // emitter xz, forward xz
   float4 _Beam; // height, pitch, length, strength
   struct app {
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float2 uv : TEXCOORD0;
    float4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
   };
   struct interpolator {
    float4 pos : SV_POSITION;
    float3 world : TEXCOORD0;
    float3 normal : TEXCOORD1;
    float2 uv : TEXCOORD2;
    float4 color : COLOR;
    SHADOW_COORDS(3)
    UNITY_FOG_COORDS(4)
   };
   interpolator vert(app v) {
    UNITY_SETUP_INSTANCE_ID(v);
    interpolator o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.uv=v.uv;
    o.color=v.color;
    TRANSFER_SHADOW(o)
    UNITY_TRANSFER_FOG(o,o.pos);
    return o;
   }
   float hash(float2 p) {
    float3 a=frac(float3(p.xyx)*float3(.1031,.1030,.0973));
    a+=dot(a,a.yzx+33.33);
    return frac((a.x+a.y)*a.z);
   }
   float4 frag(interpolator i, float facing : VFACE) : SV_Target {
    int surface=(int)(i.uv.x+.5);
    float3 n=normalize(i.normal)*(facing>0?1:-1);
    float3 toEye=_WorldSpaceCameraPos-i.world;
    float dist=length(toEye);
    float3 v=toEye/max(.001,dist);
    float3 l=_WorldSpaceLightPos0.xyz;
    float2 p=i.world.xz;
    float3 base=i.color.rgb;
    float night=_Harbour.x, wet=_Harbour.y, t=_Harbour.z;
    float shadow=SHADOW_ATTENUATION(i);
    float gloss=0;
    float3 lit=0;
    float footprint=max(length(ddx(p)),length(ddy(p)));
    if(surface==6){
     float2 a=p+float2(t*.8,t*.39);
     float band=sin(dot(a,float2(.64,3.6))+sin(a.x*2.6));
     float wave=sin(p.y*6.32-t*3.6+sin(a.x*1.9))+band;
     float ripple=1-smoothstep(.14,.88,footprint);
     wave*=ripple;
     float swell=sin(p.y*.72+sin(p.x*.42)+t);
     n=normalize(float3(sin(a.y*2.3+a.x)*.095*ripple,1,wave*.11+swell*.036));
     base=lerp(base,float3(.16,.71,.70),saturate(wave*.15+.32));
     gloss=.68;
     lit+=pow(saturate((wave-1.65)*3),3)*.22*(1-night)*saturate(1-dist*.006);
    }
    if(surface==5 || surface==7) {
     float detail=saturate(1-dist/65)*_Harbour.w;
     float grainFade=1-smoothstep(.008,.053,footprint);
     float grain=hash(floor(p*36))-.5;
     base+=grain*.045*detail*grainFade;
     if(surface==7) {
      float2 uv=frac(p*float2(1.5,2));
      float2 seam=min(uv,1-uv);
      float blur=min(.23,footprint*1.35);
      base*=1-.21*detail*(1-smoothstep(.015,.18,footprint))*(1-smoothstep(.002,.028+blur,min(seam.x,seam.y)));
     } else {
      float patches=saturate(.52+.32*sin(p.y*.87+sin(p.x))+.18*sin(p.x*1.75+p.y*.1));
      gloss=wet*(.23+patches*.62);
      base*=1-.31*wet;
      n=normalize(n+float3(.03*grain*grainFade,0,.025*sin(p.x*5+p.y*2))*wet);
     }
    }
    float fresnel=pow(1-saturate(dot(n,v)),3);
    float3 refl=reflect(-v,n);
    float3 sky=lerp(_Horizon.rgb,float3(.25,.55,.84)*(1-night*.8),saturate(refl.y*1.7));
    sky*=.32+.68*smoothstep(-.2,.08,refl.y);
    float ndl=saturate(dot(n,l))*shadow;
    float3 ambient=lerp(float3(.51,.53,.61),float3(.21,.27,.42),night)*(.78+.22*n.y);
    if(surface==1 || surface==10) gloss=surface==1?.55:.88;
    if(surface==2 || surface==4) {
     gloss=.8;
     base+=.17*saturate(n.y+.45)*sky;
     if(surface==4) {
      float2 grid=float2(i.world.x+i.world.z,i.world.y);
      float glow=step(.54,hash(floor(grid/3.3)));
      lit+=glow*night*float3(1,.67,.30)*(.7+.3*i.uv.y);
     }
    }
    if(surface==3 || surface==12) lit+=base*(.48+night);
    if(surface==11) lit+=base*(.22+1.7*step(0,sin(t*19)*(base.r>base.b?1:-1)));
    float3 c=base*(ambient+_LightColor0.rgb*ndl)+lit;
    if(gloss>.01) {
     float shine=pow(saturate(dot(refl,l)),surface==6?85:52);
     c=lerp(c,sky,gloss*(.23+.69*fresnel))+gloss*shine*shadow*_LightColor0.rgb*1.8;
    }
    if(_Beam.w>.001 && (surface==5||surface==7||surface==0)){
     float2 rel=p-_Headlights.xy;
     float forward=dot(rel,_Headlights.zw);
     float side=abs(dot(rel,float2(-_Headlights.w,_Headlights.z)));
     float edge=abs(side-.72-.035*forward);
     float cone=1-smoothstep(.58,1.0,edge/(1.33+.215*max(0,forward)));
     float fadeIn=smoothstep(-.25,1.9,forward);
     float atten=1-smoothstep(2,_Beam.z,forward);
     float vertical=1-smoothstep(.8,2.35,abs(i.world.y-_Beam.x-forward*_Beam.y));
     c+=float3(.96,.86,.65)*_Beam.w*fadeIn*atten*cone*vertical*(.28+base*.57+wet*.04);
    }
    if(surface==8) c=base*(.92-night*.53);
    UNITY_APPLY_FOG(i.fogCoord,c);
    return float4(c,1);
   }
   ENDCG
  }
  Pass {
   Tags { "LightMode"="ShadowCaster" }
   ZWrite On
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_shadowcaster
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   struct v2f { V2F_SHADOW_CASTER; };
   v2f vert(appdata_base v) {
    UNITY_SETUP_INSTANCE_ID(v);
    v2f o;
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
    return o;
   }
   float4 frag(v2f i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
   ENDCG
  }
 }
 Fallback "VertexLit"
}
