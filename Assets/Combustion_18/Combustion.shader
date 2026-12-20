Shader "CrisisLayer/Combustion"
{
    Properties
    {
        [Enum(Quemadura,0,Hoja,1,Hollin,2)] _Style("Superficie",Float)=0
        _Damage("Desgaste",Range(0,1))=0.45
        _Heat("Brasas",Range(0,1))=0
        _Tint("Papel",Color)=(0.85,0.72,0.48,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-30" }
        Pass
        {
            Cull Off ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Style, _Damage, _Heat;
                half4 _Tint;
            CBUFFER_END
            struct Vertex
            {
                float4 p:POSITION;
                float2 uv:TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varying
            {
                float4 pos:SV_POSITION;
                float2 uv:TEXCOORD0;
                half fog:TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varying vert(Vertex x)
            {
                Varying o;
                UNITY_SETUP_INSTANCE_ID(x);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=TransformObjectToHClip(x.p.xyz);
                o.uv=x.uv;
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            float hash(float2 p)
            {
                float3 q=frac(p.xyx*.1031);
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float noise(float2 p)
            {
                float2 a=floor(p),b=frac(p);
                b=b*b*(3.0-2.0*b);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),
                            lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);
            }
            half4 frag(Varying i):SV_Target
            {
                float2 uv=i.uv;
                float grain=noise(uv*6)*.53+noise(uv*16)*.31+noise(uv*48)*.16;
                float2 p=uv*2-1;
                float d=length(p);
                float n=grain-.5;
                float level=_Damage*.94+.085;
                float alpha;
                half3 col=half3(.013,.007,.005)*(.35+grain*1.65);
                if (_Style>1.5)
                {
                    alpha=(1-smoothstep(.03,level+.14,d+.87*n))*_Damage*.98;
                    alpha*=1-smoothstep(.82,1,d);
                }
                else
                {
                    float edge=d+n*.91-level;
                    if (_Style>.5)
                    {
                        edge=1-uv.y+abs(p.x)*.21+n*.58-level;
                        float rule=step(.86,frac(uv.y*14))*step(abs(p.x),.80);
                        col=lerp(col,_Tint.rgb*(.72+grain*.24)*(1-rule*.61),smoothstep(-.05,.13,edge));
                        float erosion=smoothstep(-.81,-.75,edge+.105*noise(uv*38));
                        alpha=erosion*smoothstep(0,.035,_Damage);
                        col+=half3(1.6,.27,.018)*_Heat*(1-smoothstep(.0,.07,abs(edge+.75)))*erosion;
                        col+=half3(.047,.035,.024)*smoothstep(.48,.75,grain)*(1-smoothstep(-.05,.12,edge));
                    }
                    else alpha=(1-smoothstep(-.03,.12,edge))*(1-smoothstep(.86,1,d));
                    float rim=1-smoothstep(.004,.048,abs(edge+.034));
                    float shimmer=.7+.3*sin(uv.x*12+_Time.y*5);
                    col+=half3(3.45,.61,.018)*(_Heat*rim*shimmer*grain);
                }
                return half4(MixFog(col,i.fog),alpha);
            }
            ENDHLSL
        }
    }
}
