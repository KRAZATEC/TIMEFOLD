Shader "Aster/Instrument" {
Properties {
    _Core("Core", Float)=0
    _Tint("Tint", Color)=(.1,1,.9,1)
}
SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
    Pass {
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float4 _Tint;
        float _Core;
        CBUFFER_END
        float _AsterWind, _Release;
        struct Interp { float4 vertex:SV_POSITION; float3 pos:TEXCOORD0; float3 normal:TEXCOORD1; };
        Interp vert(float4 v:POSITION, float3 n:NORMAL) {
            Interp i;
            i.vertex=TransformObjectToHClip(v.xyz);
            i.pos=TransformObjectToWorld(v.xyz);
            i.normal=TransformObjectToWorldNormal(n);
            return i;
        }
        half4 frag(Interp i):SV_Target {
            float t=_AsterWind;
            float edge=pow(1-saturate(dot(normalize(i.normal),normalize(_WorldSpaceCameraPos-i.pos))),2);
            float pulse=sin(t*2.2+i.pos.x*4.5+i.pos.z*2.1);
            if(_Core<.5)return half4(_Tint.rgb*(1.17+.38*pulse+edge+1.5*_Release),1);
            float3 n=normalize(i.normal);
            float ring=sin(n.y*37+sin(n.x*4+t*.4)*5+t*.91);
            float bands=smoothstep(.47,.95,ring);
            float3 blue=lerp(float3(.016,.25,.36),float3(.15,.92,.74),.5+.48*pulse);
            float3 result=blue*(.71+.61*bands)+edge*2+pow(saturate(dot(n,normalize(float3(-.38,.53,-1)))),6)*1.67;
            return half4(result,1);
        }
        ENDHLSL
    }
}
}
