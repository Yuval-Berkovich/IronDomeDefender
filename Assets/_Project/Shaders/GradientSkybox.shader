Shader "IronDome/GradientSkybox"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.4, 0.6, 0.9, 1)
        _HorizonColor ("Horizon Color", Color) = (0.95, 0.85, 0.7, 1)
        _BottomColor ("Bottom Color", Color) = (0.8, 0.75, 0.65, 1)
        _HorizonSharpness ("Horizon Sharpness", Range(0.1, 10)) = 2.0
        _HorizonOffset ("Horizon Offset", Range(-0.5, 0.5)) = 0.0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _TopColor;
                float4 _HorizonColor;
                float4 _BottomColor;
                float _HorizonSharpness;
                float _HorizonOffset;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 viewDir : TEXCOORD0;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.viewDir = input.positionOS.xyz;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 dir = normalize(input.viewDir);
                float y = dir.y + _HorizonOffset;

                float topBlend = saturate(pow(saturate(y), 1.0 / _HorizonSharpness));
                float bottomBlend = saturate(pow(saturate(-y), 1.0 / _HorizonSharpness));
                float horizonBlend = 1.0 - topBlend - bottomBlend;

                float4 color = _TopColor * topBlend + _HorizonColor * horizonBlend + _BottomColor * bottomBlend;
                return color;
            }
            ENDHLSL
        }
    }
}
