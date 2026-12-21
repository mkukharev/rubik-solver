/* The cube's shadow on the ground it stands on: a square gone soft. Written ready-mixed (colour times how much of it
   there is), as the cube's picture is. */
Shader "Cubewise/Blob"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (0, 0, 0, 0.25)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv * 2 - 1;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 beyond = abs(input.uv) - 0.4;
                float away = length(max(beyond, 0)) + min(max(beyond.x, beyond.y), 0) - 0.1;
                half dark = 1 - smoothstep(-0.12, 0.5, away);
                half much = _BaseColor.a * dark * dark;
                return half4(_BaseColor.rgb * much, much);
            }
            ENDHLSL
        }
    }
}
