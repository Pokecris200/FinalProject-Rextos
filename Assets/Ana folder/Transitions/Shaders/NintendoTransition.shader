
Shader "Custom/NintendoTransition"
{
    Properties
    {
        _P ("Progress", Range(0,1)) = 1
        _MaxPixelSize ("Max Pixel Size", Range(1,300)) = 150
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Name "NintendoTransition"

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _P;
                float _MaxPixelSize;
            CBUFFER_END

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float p = saturate(_P);

                float pixelSize = lerp(
                    1.0,
                    _MaxPixelSize,
                    pow(1.0 - p, 2.0)
                );

                float2 resolution = _BlitTexture_TexelSize.zw;

                float2 uv = (
                    floor(input.texcoord * resolution / pixelSize)
                    + 0.5
                ) * pixelSize / resolution;

                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_PointClamp,
                    saturate(uv)
                );

                color.rgb *= saturate(3.0 * p);

                return color;
            }

            ENDHLSL
        }
    }

    Fallback Off
}
