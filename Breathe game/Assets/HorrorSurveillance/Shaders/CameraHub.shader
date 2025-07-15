Shader "Custom/CameraHub"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Emission("Emission", float) = 0
        _CameraArray("Camera Thumbnails", 2DArray) = "" {}

        _Rows("Rows", Range(1,10)) = 3
        _Columns("Colums", Range(1,10)) = 3

        _NoiseTex("NoiseTexture", 2D) = "white" {}

        [Space(10)]
        [Toggle(ENABLE_NOISE)] _NoiseEnabled("Enable Color Noise", Float) = 0
        _Noise("Noise", Range(0.0, 1.0)) = 0

        [Space(10)]
        [Toggle(ENABLE_COLORADJUSTMENT)] _ColorAdjustEnabled("Enable Color Adjustment", Float) = 0
        _Color("Color", Color) = (1,1,1,1)
        _ColorAdd("ColorAdd", Float) = 0
        _ColorExp("ColorExp", Float) = 1
        _Desaturation("Desaturation", Range(0.0, 1.0)) = 0

        [Space(10)]
        [Toggle(ENABLE_VIGNETTE)] _VignetteEnabled("Enable Vignette", Float) = 0
        _VignetteIntensity("VignetteIntensity", Float) = 0
        _VignettePow("VignettePow", Float) = 0.25

        [Space(10)]
        [Toggle(ENABLE_DISTORTION)] _DistortionEnabled("Enable Distortion", Float) = 0
        _Distortion("Distortion", Float) = 0

        [Space(10)]
        [Toggle(ENABLE_TVGLITCHES)] _TVEffectsEnabled("Enable TV Glitches", Float) = 0
        _TVInterlacingSize("TV Interlacing Size", Float) = 50
        _TVFlickeringSpeed("TV Interlacing Flickering Speed", Float) = 50
        _TVStripesOpacity("TV Stripes Opacity", Range(0.0, 1.0)) = 1
        _TVStripesSize("TV Stripes Size", Float) = 1

        
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Standard fullforwardshadows

        #pragma multi_compile __ ENABLE_TVGLITCHES
        #pragma multi_compile __ ENABLE_VIGNETTE
        #pragma multi_compile __ ENABLE_DISTORTION
        #pragma multi_compile __ ENABLE_NOISE
        #pragma multi_compile __ ENABLE_COLORADJUSTMENT

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _NoiseTex;
        sampler2D _MainTex;

        half _Glossiness;
        half _Metallic;
        float _Columns;
        float _Rows;
        float _Emission;
        float _CameraCount;

        float4 _Color;
        float _Desaturation;
        float _Noise;
        float _ColorAdd;
        float _ColorExp;

        float _VignetteIntensity;
        float _VignettePow;
        float _Distortion;

        float _TVInterlacingSize;
        float _TVFlickeringSpeed;
        float _TVStripesOpacity;
        float _TVStripesSize;


        #include "CameraEffect.cginc"

        struct Input
        {
            float2 uv_MainTex;
        };


        UNITY_DECLARE_TEX2DARRAY(_CameraArray);

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            int indexX = IN.uv_MainTex.x / (1.0 / _Columns);
            int indexY = (1-IN.uv_MainTex.y) / (1.0 / _Rows);
            int index = indexX + indexY * _Columns;
            
            float3 uv = float3(frac(IN.uv_MainTex.x * _Columns), frac(IN.uv_MainTex.y * _Rows), 0);
            // Albedo comes from a texture tinted by color
            
            int count = (_Columns * _Rows);
            float indexF = (index + 1) / count;
            o.Albedo = indexF;

            float2 originalUV = uv;
            uv.z = index; // reverse order
            
#if ENABLE_DISTORTION
            ApplyDistortion_float(uv.rg, _Distortion, uv.rg);
#endif
            float4 col = (uv.z > _CameraCount -1) ? 0 : UNITY_SAMPLE_TEX2DARRAY(_CameraArray, uv);
            
#if ENABLE_TVGLITCHES
            ApplyTVGlitches_float(col, IN.uv_MainTex.xy, col);
#endif

#if ENABLE_COLORADJUSTMENT
            ApplyColorAdjustment_float(col, _Color, _ColorAdd, _ColorExp, col);
            ApplyDesaturation_float(col, _Desaturation, col);
#endif

#if ENABLE_NOISE
            ApplyNoise_float(col, originalUV.xy, _Noise, col);
#endif


#ifdef ENABLE_VIGNETTE
            ApplyVignette_float(col, IN.uv_MainTex.xy, col);
            ApplyVignette_float(col, originalUV.xy, col);
#endif

            o.Albedo = col;

            // Metallic and smoothness come from slider variables
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = 1;
            o.Emission = o.Albedo * _Emission;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
