/* The cube's plastic: a toy under studio lights. The lights stand still beside the camera, so the cube turns under them
   as it would in a hand. Colours stay close to their own (a child has to tell orange from red at a glance); the shine is
   what makes it look like a thing. */
Shader "Cubewise/Toy"
{
    Properties
    {
        _BaseColor ("Colour", Color) = (1, 1, 1, 1)
        _Gloss ("Gloss", Range(0, 1)) = 0.7
        _Glow ("Glow", Range(0, 1)) = 0
        _Dome ("Dome", Range(0, 2)) = 0
        _Mark ("Mark", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _BaseColor;
            half _Gloss;
            half _Glow;
            half _Dome;
            half _Mark;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalOS : TEXCOORD0;
                float3 positionVS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionVS = TransformWorldToView(positionWS);
                output.positionCS = TransformWViewToHClip(output.positionVS);
                output.normalOS = input.normalOS;
                output.positionOS = input.positionOS.xyz;
                return output;
            }

            /* a soft lamp seen in the plastic: 1 where the mirrored view looks straight at it */
            half Lamp(half3 mirrored, half3 towards, half wide)
            {
                return smoothstep(1 - wide, 1, dot(mirrored, normalize(towards)));
            }

            /* A sign on a tile for whoever can't tell its colour: 1 a disc (yellow), 2 a ring (orange), 3 a diamond (green),
               5 a plus (red), 6 four dots (blue); white has none. Each looks the same whichever way up the tile is. */
            half Sign(float2 place, half which)
            {
                float2 folded = abs(place);
                float edge = 1;
                if (which < 1.5) edge = length(place) - 0.42;
                else if (which < 2.5) edge = abs(length(place) - 0.36) - 0.1;
                else if (which < 3.5) edge = folded.x + folded.y - 0.52;
                else if (which < 4.5) edge = 1;
                else if (which < 5.5) edge = min(max(folded.x - 0.5, folded.y - 0.14), max(folded.x - 0.14, folded.y - 0.5));
                else edge = length(folded - 0.27) - 0.15;
                return saturate(0.5 - edge / max(fwidth(edge), 0.0001));
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                /* seen from the camera: x right, y up, z towards the eye */
                /* a tile bulges a little, more towards its edges: worked out here, point by point, so it's smooth */
                float3 bulged = normalize(input.normalOS) + _Dome * float3(input.positionOS.x, 0, input.positionOS.z);
                half3 normal = TransformWorldToViewDir(TransformObjectToWorldNormal(bulged), true);
                half3 view = normalize(-input.positionVS);
                half3 key = normalize(half3(-0.45, 0.8, 0.4));
                half lit = saturate(dot(normal, key) * 0.5 + 0.5);
                half3 colour = _BaseColor.rgb * (0.68 + 0.3 * lit);
                if (_Mark > 0.5) colour *= 1 - 0.34 * Sign(input.positionOS.xz / 0.39, _Mark);

                half3 mirrored = reflect(-view, normal);
                /* a big lamp above and behind, one low on the left, one behind on the right: each side in sight has its own */
                half shine = Lamp(mirrored, half3(-0.3, 0.75, -0.6), 0.5) * 0.2
                    + Lamp(mirrored, half3(-0.85, -0.3, 0.25), 0.22) * 0.07
                    + Lamp(mirrored, half3(0.85, 0.05, -0.5), 0.22) * 0.08;
                half rim = pow(1 - saturate(dot(normal, view)), 4);
                /* the shine takes some of the plastic's own colour, so a lit green is still plainly green */
                colour += _Gloss * (shine + rim * 0.18) * lerp(_BaseColor.rgb, half3(1, 1, 1), 0.4);
                colour += _BaseColor.rgb * _Glow;
                return half4(colour, 1);
            }
            ENDHLSL
        }
    }
}
