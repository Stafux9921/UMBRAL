Shader "Umbral/Parpados"
{
    Properties { _Apertura("Apertura",Range(0,1))=0 }
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Overlay" "RenderType"="Transparent"}
        Pass {
            Cull Off ZWrite Off ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Apertura;
            struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            V vert(float3 p:POSITION,float2 uv:TEXCOORD0) {
                V o;o.pos=TransformObjectToHClip(p);o.uv=uv;return o;
            }
            half4 frag(V i):SV_Target {
                float2 p=i.uv*2-1;
                float d=abs(p.y-.04+.13*p.x*p.x)+.28*p.x*p.x;
                return half4(0,0,0,smoothstep(-.22,.11,d-1.94*_Apertura+.14));
            }
            ENDHLSL
        }
    }
}
