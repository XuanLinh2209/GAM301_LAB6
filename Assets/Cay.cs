using UnityEngine;

public class ConditionalTreePlacement : MonoBehaviour
{
    public Terrain terrain;
    public GameObject treePrefab;
    public int treeCount = 100;

    void Start()
    {
        for (int i = 0; i < treeCount; i++)
        {
            AddTree();
        }
    }

    void AddTree()
    {
        TerrainData data = terrain.terrainData;

        float x = Random.Range(0, data.size.x);
        float z = Random.Range(0, data.size.z);

        float y = terrain.SampleHeight(new Vector3(x, 0, z));

        Vector3 position = new Vector3(x, y, z) + terrain.transform.position;

        Vector3 normal = data.GetInterpolatedNormal(
            x / data.size.x,
            z / data.size.z
        );

        float slope = Vector3.Angle(normal, Vector3.up);

        if (slope < 30 && y < 50)
        {
            Instantiate(treePrefab, position, Quaternion.identity);
        }
    }
}
