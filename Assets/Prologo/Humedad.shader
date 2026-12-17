Shader "Umbral/Humedad"
{
    Properties { _Piedra ("Piedra",2D)="gray"{} _Grietas("Erosion",2D)="gray"{} }
    SubShader {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" "RenderType"="Transparent" }
        Pass {
            ZWrite Off Offset -1,-1
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_EspejoUmbral); SAMPLER(sampler_EspejoUmbral);
            TEXTURE2D(_Piedra); SAMPLER(sampler_Piedra);
            TEXTURE2D(_Grietas); SAMPLER(sampler_Grietas);
            float4x4 _ProyeccionUmbral;
            struct V {float4 pos:SV_POSITION;float3 mundo:TEXCOORD0;float2 uv:TEXCOORD1;};
            V vert(float3 pos:POSITION,float2 uv:TEXCOORD0) {
                V o; o.mundo=TransformObjectToWorld(pos);o.pos=TransformWorldToHClip(o.mundo);o.uv=uv;return o;
            }
            half4 frag(V i):SV_Target {
                float4 p=mul(_ProyeccionUmbral,float4(i.mundo,1));
                float2 u=.5+.5*p.xy/max(.001,p.w);
                float2 q=i.mundo.xz;
                float3 moteado=SAMPLE_TEXTURE2D(_Grietas,sampler_Grietas,q*.31).rgb;
                float veta=SAMPLE_TEXTURE2D(_Piedra,sampler_Piedra,i.uv).g;
                float liso=smoothstep(.49,.73,moteado.r+veta*.28);
                float linea=min(min(i.uv.x,1-i.uv.x),min(i.uv.y,1-i.uv.y));
                float reflejo=1-saturate(normalize(_WorldSpaceCameraPos-i.mundo).y);
                u.y+= (.39-veta)*(.04-.023*liso)+.011*(moteado.r-.6);
                float borde=saturate(24*min(min(u.x,1-u.x),min(u.y,1-u.y)));
                float blur=.65+1.8*(1-liso)+.52*reflejo;
                half3 c=SAMPLE_TEXTURE2D_LOD(_EspejoUmbral,sampler_EspejoUmbral,u,blur).rgb;
                float peso=(.11+.54*reflejo)*(.3+.7*liso)*smoothstep(.004,.026,linea)*borde;
                return half4(min(c,.54),saturate(peso));
            }
            ENDHLSL
        }
    }
}
