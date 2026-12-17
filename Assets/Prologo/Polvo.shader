Shader "Umbral/Polvo"
{
    Properties { _Color ("Luz", Color)=(.65,.8,1,.24) }
    SubShader {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass {
            ZWrite Off Cull Off Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half4 _Color;
            struct V {float4 pos:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0;};
            V vert(float3 pos:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR) {
                V o;o.pos=TransformObjectToHClip(pos);o.uv=uv;o.color=c;return o;
            }
            half4 frag(V i):SV_Target {
                float2 p=i.uv*2-1;
                half a=saturate(1-dot(p,p));
                return half4(_Color.rgb*i.color.rgb,_Color.a*a*a*a*i.color.a);
            }
            ENDHLSL
        }
    }
}
