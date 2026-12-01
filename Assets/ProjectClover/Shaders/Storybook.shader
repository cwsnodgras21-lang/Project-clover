Shader "Project Clover/Storybook"
{
    Properties { _BaseMap("Base", 2D) = "white" {} _BaseColor("Tint", Color) = (1,1,1,1) _Cutoff("Cutoff", Float) = 0.5 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor; float4 _BaseMap_ST; float _Cutoff;
            CBUFFER_END
            struct A { float4 p:POSITION; float3 n:NORMAL; half4 c:COLOR; };
            struct V { float4 p:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half4 color:COLOR; half fog:TEXCOORD2; };
            V Vert(A a) { V o; o.world=TransformObjectToWorld(a.p.xyz); o.p=TransformWorldToHClip(o.world); o.normal=TransformObjectToWorldNormal(a.n); o.color=a.c*_BaseColor; o.fog=ComputeFogFactor(o.p.z); return o; }
            half4 Frag(V i):SV_Target
            {
                half3 n=normalize(i.normal);
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
                half diffuse=saturate(dot(n,sun.direction));
                half3 ambient=lerp(half3(.29,.26,.23),half3(.57,.64,.65),n.y*.5+.5);
                half3 lit=i.color.rgb*(ambient+sun.color*diffuse*lerp(.32,1,sun.shadowAttenuation)*.68);
                half3 view=SafeNormalize(GetWorldSpaceViewDir(i.world));
                half gloss=pow(saturate(dot(n,SafeNormalize(sun.direction+view))),40)*.045*sun.shadowAttenuation;
                return half4(MixFog(lit+gloss,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
