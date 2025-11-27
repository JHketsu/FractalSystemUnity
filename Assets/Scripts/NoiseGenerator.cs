using UnityEngine;

public static class NoiseGenerator
{
    // 用于生成多八度叠加的 2D Perlin 噪声
    public static float GeneratePerlinNoise(
        float x,
        float y,
        float scale,
        int octaves,
        float persistence,
        float lacunarity,
        Vector2 offset)
    {
        float total = 0;
        float amplitude = 1; // 振幅：控制当前噪声层的影响强度
        float frequency = 1; // 频率：控制当前噪声层的细节大小
        float maxValue = 0;  // 用于最后的归一化

        // 遍历所有八度
        for (int i = 0; i < octaves; i++)
        {
            // 1. 计算当前点的坐标：
            // - scale 决定了整体的缩放，即整体地形的大小。
            // - frequency 决定了当前八度的细节密度（越大的 frequency 越密）。
            // - offset 用于在噪声图中随机移动，获得不同的地形切片。
            float sampleX = (x / scale) * frequency + offset.x;
            float sampleY = (y / scale) * frequency + offset.y;

            // 2. 获取 Unity 内置的 Perlin 噪声：返回 [0, 1] 范围的值
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleY) * 2 - 1; // 映射到 [-1, 1]

            // 3. 叠加到总值上
            total += perlinValue * amplitude;

            // 4. 更新参数，准备下一个八度
            maxValue += amplitude; // 记录理论上的最大值，用于归一化
            amplitude *= persistence; // persistence (持久度) 衰减振幅：值越小，细节越不明显
            frequency *= lacunarity; // lacunarity (间隙度) 增加频率：值越大，细节越密集
        }

        // 5. 归一化：将总值映射回 [-1, 1] 范围
        return total / maxValue;
    }
}