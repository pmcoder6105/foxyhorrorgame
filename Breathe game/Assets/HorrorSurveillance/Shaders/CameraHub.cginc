

void SampleCameraArray_float(float2 InUV, float2 InGridSize, float InCameraCount, out float2 OutUV, out float Index)
{
    int columns = InGridSize.x;
    int rows = InGridSize.y;

    int indexX = InUV.x / (1.0 / columns);
    int indexY = (1-InUV.y) / (1.0 / rows);
    int index = indexX + indexY * columns;
    
    OutUV = float3(frac(InUV.x * columns), frac(InUV.y * rows), 0);
    
    int count = (columns * rows);
    float indexF = (index + 1) / count;

    Index = index;
}