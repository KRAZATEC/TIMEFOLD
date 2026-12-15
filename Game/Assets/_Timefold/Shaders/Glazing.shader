Shader "Aster/Glazing" {
Properties { _Beam ("Sunbeam",Float)=0 }
SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
    Pass {
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
        float _Beam;
        CBUFFER_END
        float _AsterSun, _AsterWind, _ShowBeams;
        struct Interp { float4 vertex:SV_POSITION; float3 local:TEXCOORD0; };
        Interp vert(float4 v:POSITION){
            Interp i;
            i.vertex=TransformObjectToHClip(v.xyz);
            i.local=v.xyz;
            return i;
        }
        half4 frag(Interp i):SV_Target {
            float3 c=lerp(float3(.58,.82,1),float3(1,.86,.56),_AsterSun);
            if(_Beam>.5){
                float a=saturate(1-abs(i.local.x*2));
                float edge=saturate((.5-i.local.y)*6);
                float dust=sin(i.local.x*21+_AsterWind*.25);
                return half4(c,a*edge*(_ShowBeams*.121)*saturate(i.local.y+.5)*(.87+.13*dust));
            }
            float glazeBand=smoothstep(.3,.45,frac(i.local.y*1.62+i.local.z*.74+.21));
            return half4(c,.048+glazeBand*.053);
        }
        ENDHLSL
    }
}
}
