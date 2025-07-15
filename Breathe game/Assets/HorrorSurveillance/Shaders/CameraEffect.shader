Shader "HorrorSurveillance/CameraEffect"
{
    Properties
    {
        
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
        [Toggle(ENABLE_DISTORTION)] _DistortionEnabled ("Enable Distortion", Float) = 0
        _Distortion("Distortion", Float) = 0

        [Space(10)]
        [Toggle(ENABLE_TVGLITCHES)] _TVEffectsEnabled("Enable TV Glitches", Float) = 0
        _TVInterlacingSize("TV Interlacing Size", Float) = 50
        _TVFlickeringSpeed("TV Interlacing Flickering Speed", Float) = 50
        _TVStripesOpacity("TV Stripes Opacity", Range(0.0, 1.0)) = 1
        _TVStripesSize("TV Stripes Size", Float) = 1

        _NoiseTex ("NoiseTexture", 2D) = "white" {}

        _MainTex ("Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile __ ENABLE_TVGLITCHES
            #pragma multi_compile __ ENABLE_VIGNETTE
            #pragma multi_compile __ ENABLE_DISTORTION
            #pragma multi_compile __ ENABLE_NOISE
            #pragma multi_compile __ ENABLE_COLORADJUSTMENT
        
#ifdef UNIVERSAL_PIPELINE_CORE_INCLUDED  
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_NoiseTex);
            SAMPLER(sampler_NoiseTex);
#else
            #include "UnityCG.cginc"

            sampler2D _NoiseTex;
            float4 _NoiseTex_ST;
#endif
            
            sampler2D _MainTex;
            float4 _MainTex_ST;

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

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };


            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);

                return o;
            }


            fixed4 frag(v2f i) : SV_Target
            {
     
                float2 mainUV = i.uv;

#if ENABLE_DISTORTION
                ApplyDistortion_float(i.uv, _Distortion, mainUV);
#endif

                fixed4 col = tex2D(_MainTex, mainUV);

#if ENABLE_TVGLITCHES
                ApplyTVGlitches_float(col, i.uv, col);
#endif

#if ENABLE_COLORADJUSTMENT
                ApplyColorAdjustment_float(col, _Color, _ColorAdd, _ColorExp, col);
                ApplyDesaturation_float(col, _Desaturation, col);
#endif

#if ENABLE_NOISE
                ApplyNoise_float(col, i.uv, _Noise, col);
#endif

#if ENABLE_VIGNETTE
                ApplyVignette_float(col, i.uv, col);
#endif

                col.a = 1;

                //return length(distortion);// float4(distortion.x, distortion.y, 0, 1);
                return col;
            }
            ENDCG
        }
    }
}
