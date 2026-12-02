Shader "Custom/Toon Halftone Lit"
{
    Properties
    {
        [MainTexture] _BaseMap ("Base Map", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        _ShadowTint ("Shadow Tint", Color) = (0.28, 0.30, 0.42, 1)
        _MidTint ("Midtone Tint", Color) = (0.88, 0.82, 0.76, 1)
        _HighlightTint ("Highlight Tint", Color) = (1, 0.94, 0.82, 1)
        _ShadowThreshold ("Shadow Threshold", Range(0, 1)) = 0.28
        _HighlightThreshold ("Highlight Threshold", Range(0, 1)) = 0.72
        _BandFeather ("Band Feather", Range(0.001, 0.25)) = 0.035
        _HalftoneColor ("Halftone Ink", Color) = (0.12, 0.10, 0.16, 1)
        _HalftoneScale ("Halftone Scale", Range(8, 128)) = 48
        _DotSize ("Dot Size", Range(0.02, 0.48)) = 0.16
        _HalftoneStrength ("Halftone Strength", Range(0, 1)) = 0.35
        _AmbientContribution ("Ambient Contribution", Range(0, 1)) = 0.28
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            Blend One Zero

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex ToonVertex
            #pragma fragment ToonFragment
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _ShadowTint;
                half4 _MidTint;
                half4 _HighlightTint;
                half _ShadowThreshold;
                half _HighlightThreshold;
                half _BandFeather;
                half4 _HalftoneColor;
                half _HalftoneScale;
                half _DotSize;
                half _HalftoneStrength;
                half _AmbientContribution;
            CBUFFER_END

            struct ToonAttributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct ToonVaryings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float4 shadowCoord : TEXCOORD3;
                float4 screenPos : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            ToonVaryings ToonVertex(ToonAttributes input)
            {
                ToonVaryings output = (ToonVaryings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                VertexPositionInputs positionInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normalInputs = GetVertexNormalInputs(input.normalOS);
                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS = NormalizeNormalPerVertex(normalInputs.normalWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                output.shadowCoord = GetShadowCoord(positionInputs);
                output.screenPos = ComputeScreenPos(positionInputs.positionCS);
                return output;
            }

            half4 ToonFragment(ToonVaryings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4 baseSample = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv) * _BaseColor;
                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);
                Light mainLight = GetMainLight(input.shadowCoord);

                half nDotL = saturate(dot(normalWS, mainLight.direction));
                half directLight = nDotL * mainLight.shadowAttenuation;
                half3 ambientSH = max(SampleSH(normalWS), 0.0h);
                half ambientLight = dot(ambientSH, half3(0.2126h, 0.7152h, 0.0722h));
                half brightness = saturate(directLight + ambientLight * _AmbientContribution);

                half feather = max(_BandFeather, 0.001h);
                half midBand = smoothstep(_ShadowThreshold - feather, _ShadowThreshold + feather, brightness);
                half highBand = smoothstep(_HighlightThreshold - feather, _HighlightThreshold + feather, brightness);
                half3 toonTint = lerp(_ShadowTint.rgb, _MidTint.rgb, midBand);
                toonTint = lerp(toonTint, _HighlightTint.rgb, highBand);
                half3 toonColor = baseSample.rgb * toonTint * mainLight.color;

                float2 screenUV = input.screenPos.xy / max(input.screenPos.w, 1e-4);
                float2 dotCell = frac(screenUV * _HalftoneScale) - 0.5;
                float dotDistance = length(dotCell);
                float dotEdge = max(fwidth(dotDistance), 0.001);
                half dotMask = 1.0h - smoothstep(_DotSize, _DotSize + dotEdge, dotDistance);
                half shadowAmount = 1.0h - saturate(brightness);
                half inkAmount = saturate(dotMask * shadowAmount * _HalftoneStrength);
                toonColor = lerp(toonColor, toonColor * _HalftoneColor.rgb, inkAmount);

                half fogFactor = ComputeFogFactor(input.positionCS.z);
                toonColor = MixFog(toonColor, fogFactor);
                return half4(toonColor, baseSample.a);
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }

    FallBack "Universal Render Pipeline/Lit"
}
