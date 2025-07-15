
float rand(in float2 uv)
{
    float2 noiseUV = uv *float2(1,2)+ _Time.x*1000;
    
#ifdef UNIVERSAL_PIPELINE_CORE_INCLUDED  
    return SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, noiseUV).r;
#else
    return tex2D(_NoiseTex, noiseUV).r;
#endif

}

void ApplyDesaturation_float(float4 inCol, float desaturation, out float4 outCol)
{
    float desaturated = dot(inCol, float3(0.299, 0.587, 0.114));
    outCol = lerp(inCol, float4(desaturated, desaturated, desaturated, 1), desaturation);
}

void ApplyColorAdjustment_float(float4 inCol, float3 tint, float colorAdd, float colorExp, out float4 outCol)
{
    outCol.rgb = pow(inCol.rgb + colorAdd, colorExp) * tint;
    outCol.a = inCol.a;
}

void ApplyNoise_float(float4 inCol, float2 uv, float noise, out float4 outCol) 
{
    outCol = inCol * lerp(1, rand(uv + _Time.x), noise);
}

void ApplyDistortion_float(float2 uv, float power, out float2 outUV)
{
    float2 center_pos = float2(0.5, 0.5);
    
    outUV = uv;

    if (power >= 0.0001)
    {
        float b = sqrt(dot(center_pos, center_pos));
        outUV = center_pos + normalize(uv - center_pos) * tan(distance(center_pos, uv) * power) * b / tan(b * power);
    }
}

float ramp(float y, float start, float end)
{
    float inside = step(start, y) - step(end, y);
    float fact = (y - start) / (end - start) * inside;
    return (1. - fact) * inside;
}

float tvStripes(float2 uv)
{
    float noi = rand(uv * float2(0.5, 1.) + float2(1., 3.));
    return ramp(fmod(uv.y * _TVStripesSize + _Time.y / 2. + sin(_Time.y  + sin(_Time.y * 0.63)), 1.), 0.5, 0.6) * noi;
}

float tvInterlacing(float2 uv)
{
    float flickering = 1;// saturate(abs(sin(_Time.y * _TVFlickeringSpeed)) + 0.85);
    if (_TVInterlacingSize > 0) {
        return ((12.0 + fmod(uv.y * _TVInterlacingSize + _Time.y, 1.)) / 13.0) * flickering;
    }
    else {
        return 1;
    }
}

void ApplyTVGlitches_float(float4 col, float2 uv, out float4 outCol)
{
    outCol = col + tvStripes(uv) * _TVStripesOpacity;
    outCol *= tvInterlacing(uv);
}

void ApplyVignette_float(float4 col, float2 uv, out float4 outCol)
{
    float2 vuv = uv * (1.0 - uv.yx);
    float vig = saturate(_VignetteIntensity > 0 ? pow(vuv.x * vuv.y * _VignetteIntensity, _VignettePow) : 1);
    outCol = col * vig;
}