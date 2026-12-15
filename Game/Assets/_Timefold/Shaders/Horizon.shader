Shader "Aster/Tidal horizon" {
Properties { _Sea ("Water surface",Float)=0 }
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Background+1" }
Pass {
Cull Off ZWrite On
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float _Sea;
CBUFFER_END
float _AsterSun;
float _AsterWind;
struct v2f { float4 pos:SV_POSITION; float3 world:TEXCOORD0; };
v2f vert(float4 v:POSITION) {
    v2f o;o.world=TransformObjectToWorld(v.xyz);
    o.pos=TransformWorldToHClip(o.world);
    return o;
}
float hash21(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float noise(float2 p){
    float2 f=frac(p);f=f*f*(3-2*f);float2 i=floor(p);
    return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
}
half4 frag(v2f i):SV_Target {
    float3 d=normalize(i.world-_WorldSpaceCameraPos);
    float t=_AsterWind;
    float3 horizon=lerp(float3(.65,.82,.92),float3(1.34,.71,.34),_AsterSun);
    float3 zenith=lerp(float3(.032,.18,.38),float3(.16,.38,.61),_AsterSun);
    float3 sk=lerp(horizon,zenith,smoothstep(-.038,.53,d.y));
    float3 sun=normalize(float3(.236,.131,1));
    float a=length(d-sun);
    float3 gold=float3(1,.63,.27);
    if(_Sea<.5){
        float2 p=d.xz/max(.09,d.y+.11)*float2(1.9,2.5)+t*.013;
        float m=noise(p)*.6+noise(p*2.8)*.28+noise(p*8)*.12;
        sk=lerp(sk,horizon*1.44,smoothstep(.51,.74,m)*smoothstep(.015,.18,d.y));
        sk+=gold*(.32*exp(-a*4.8)+.8*exp(-a*18)+3.8*(1-smoothstep(.039,.041,a)));
    }else{
        float2 uv=i.world.xz*float2(.92,4.1);
        float amp=noise(uv+float2(t*.17,t*.77))*.61+noise(uv*2.51-t*.35)*.39;
        float glint=smoothstep(.64,.76,amp);
        float column=exp(-abs(d.x-.23)*16);
        sk=lerp(float3(.013,.13,.18),float3(.08,.45,.49),amp);
        sk+=glint*(float3(.37,.57,.53)+gold*column*3);
        sk=lerp(sk,horizon,saturate(1+d.y*15)*.74);
    }
    return half4(sk,1);
}
ENDHLSL
}
}
}
