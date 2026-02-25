using UnityEngine;

public class MapGen : MonoBehaviour
{
    private Terrain terrain;

    
    void Awake()
    {
        terrain = GetComponent<Terrain>();
    }

    
    void Start()
    {
        SetRadicalGradientTerrain(terrain);
    }

    
    void Update()
    {
        SetPerlinNoiseTerrain(terrain, 5f);
    }


    public void SetLinearGradientTerrain(Terrain terrain)
    {
        int res = terrain.terrainData.heightmapResolution;
        float[,] heights = new float[res, res];

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                heights[x, y] = (float)x / (res - 1);
            }
        }

        terrain.terrainData.SetHeights(0, 0, heights);
    }
    public void SetRadicalGradientTerrain(Terrain terrain)
    {
        int res = terrain.terrainData.heightmapResolution;
        float[,] heights = new float[res, res];
        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float dx = (float)(x - res / 2) / (res / 2);
                float dy = (float)(y - res / 2) / (res / 2);
                heights[x, y] = 1/Mathf.Sqrt(dx * dx + dy * dy);
            }
        }
        terrain.terrainData.SetHeights(0, 0, heights);
    }
    public void SetPerlinNoiseTerrain(Terrain terrain, float scale)
    {
        int res = terrain.terrainData.heightmapResolution;
        float[,] heights = new float[res, res];
        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float xCoord = (float)x / res * scale;
                float yCoord = (float)y / res * scale;
                heights[x, y] = Mathf.PerlinNoise(xCoord, yCoord);
            }
        }
        terrain.terrainData.SetHeights(0, 0, heights);
    }
    public void SetVoronoiTerrain(Terrain terrain, int numPoints)
    {
        int res = terrain.terrainData.heightmapResolution;

        float[,] heights = new float[res, res];
        Vector2[] seeds = new Vector2[numPoints];
        float[] heightsAtPoints = new float[numPoints];

        for (int i = 0; i < numPoints; i++)
        {
            seeds[i] = new Vector2(
                UnityEngine.Random.Range(0, res),
                UnityEngine.Random.Range(0, res)
            );

            heightsAtPoints[i] = UnityEngine.Random.Range(0.0f, 1f);
        }

        for (int x = 0; x < res; x++)
        {
            for (int y = 0; y < res; y++)
            {
                float minDistance = float.MaxValue;
                int closestPoint = 0;

                for (int i = 0; i < numPoints; i++)
                {
                    float distance = Vector2.Distance(
                        new Vector2(x, y),
                        seeds[i]
                    );

                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestPoint = i;
                    }
                }

                heights[x, y] = heightsAtPoints[closestPoint];
            }
        }

        terrain.terrainData.SetHeights(0, 0, heights);
    }
   
}
