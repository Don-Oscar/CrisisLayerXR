Shader "CrisisLayer/FlameFlow"
{
 Properties {
    [NoScaleOffset] _Flow ("Remolinos", 2D) = "gray" {}
    _Heat ("Intensidad",Range(0,1)) = 0
    _Seed ("Variación",Float)=0
    _Speed ("Velocidad",Range(.2,2))=1
    _Edge ("Llama exterior",Color)=(1,.29,.025,1)
    _Heart ("Centro",Color)=(1,.9,.48,1)
    _Glow ("Halo",Range(0,1))=0
 }
 SubShader {
    Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+6" "RenderType"="Transparent" }
    Pass {
      Blend One OneMinusSrcAlpha
      ZWrite Off Cull Off
      HLSLPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #pragma multi_compile_fog
      #pragma multi_compile_instancing
      #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
      TEXTURE2D(_Flow); SAMPLER(sampler_Flow);
      CBUFFER_START(UnityPerMaterial)
      float _Heat, _Seed, _Speed, _Glow;
      half4 _Edge, _Heart;
      CBUFFER_END
      struct In {float4 p:POSITION;float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID};
      struct Out {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half fog:TEXCOORD1;half facing:TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO};
      Out vert(In v) {
        Out o;
        UNITY_SETUP_INSTANCE_ID(v);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
        float h=v.uv.y;
        float time=_Time.y*_Speed+_Seed*9;
        v.p.y*=lerp(.10,1,sqrt(_Heat))*(.91+.075*sin(time*6.1)+.05*sin(time*11.2));
        v.p.x*=.45+.55*sqrt(_Heat);
        v.p.x+=h*(.155*sin(time*5.5-h*12)+.14*cos(time*3.5-h*7));
        o.p=TransformObjectToHClip(v.p.xyz);
        o.fog=ComputeFogFactor(o.p.z);
        float3 axis=TransformObjectToWorldDir(float3(0,0,1));
        float3 dir=GetWorldSpaceNormalizeViewDir(TransformObjectToWorld(v.p.xyz));
        o.facing=smoothstep(.055,.34,abs(dot(axis,dir)));
        o.uv=v.uv;
        return o;
      }
      half4 frag(Out i):SV_Target {
        float2 uv=i.uv;
        float t=_Time.y*_Speed;
        float y=uv.y;
        float2 n=SAMPLE_TEXTURE2D(_Flow,sampler_Flow,float2(uv.x*.28+_Seed, y*.74-t*.39+_Seed)).rg-.5;
        float2 f=SAMPLE_TEXTURE2D(_Flow,sampler_Flow,float2(uv.x*.58-_Seed,y*.93-t*.62)+n*.18).rg-.5;
        float x=(uv.x-.5)*2;
        float w=x+(n.x*1.15+f.y*.45)*(.42+y);
        float taper=.56*(1-y*y)-.335*y+.32*n.y+.42*f.x;
        float shape=taper-abs(w);
        float mask=smoothstep(0,.09,y)*(1-smoothstep(.66,1,y+.42*n.y))*(1-smoothstep(.78,1,abs(x)));
        float rim=exp2(-abs(shape-.03)*13);
        float core=smoothstep(.045,.395,shape+.18*f.y-.19*y);
        float body=smoothstep(-.083,.067,shape);
        float aura=exp2(-abs(shape)*5);
        float flicker=.87+.28*f.x;
        half3 rgb=_Edge.rgb*(.26*aura+body*(.94+.33*f.y)) + half3(1,.31,.009)*rim*.98+_Heart.rgb*core*1.14;
        float alpha=body*(.47+.43*core)+rim*.15;
        if(_Glow>.5) {
           float r=length(float2(x,(y-.42)*2.07));
           mask=pow(saturate(1-r),2.45);
           rgb=half3(.72,.105,.005);
           alpha=.035;
        }
        float energy=i.facing*mask*saturate(_Heat*3.1)*flicker;
        return half4(MixFogColor(rgb*energy,half3(0,0,0),i.fog),saturate(alpha*energy));
      }
      ENDHLSL
    }
 }
}
