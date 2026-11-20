using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using static SnowFootPrintManager;

public class SnowFootPrintManager : MonoBehaviour
{
    public static SnowFootPrintManager Instance;

    public float fadeMultiplier = 1f;

    public float clamp1 = 7f;

    public float clamp2 = 18f;

    public float print_fade = 2f;

    public Transform Jenny;

    [Header("References")]
    public Transform snowCameraFocus;

    [Header("Footprint Rendering")]
    public GameObject footprintPrefab;
    public float localRadius = 12f;
    public int maxVisibleFootprints = 200;

    public float footprintLifetime = 120f;

    [Header("Chunk Settings")]
    public float chunkSize = 16f;

    //World footprints storage
    //List<footPrintData> footprints = new List<footPrintData>();

    //Chunk Storage
    Dictionary<Vector2Int, List<footPrintData>>
    chunks = new Dictionary<Vector2Int, List<footPrintData>>();

    //Active Quads
    List<GameObject> activeQuads = new List<GameObject>();

    // PROPERTY BLOCK
    MaterialPropertyBlock propertyBlock;

    [System.Serializable]
    public class footPrintData
    {
        public Vector3 position;

        public Vector3 scale;

        public Quaternion rotation;

        public float strength;

        public float createTime;
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        propertyBlock = new MaterialPropertyBlock();

        // CREATE POOL
        for (int i = 0; i < maxVisibleFootprints; i++)
        {
            GameObject quad = Instantiate(footprintPrefab);

            quad.SetActive(false);

            activeQuads.Add(quad);
        }

        InvokeRepeating(nameof(CleanupOldFootprints), 1f, 1f);
    }

    void Update()
    {
        DrawNearbyFootprints();
    }

    public footPrintData AddFootprint(Vector3 pos, Vector3 scale, Quaternion rot)
    {
        footPrintData data = new footPrintData();

        data.position = pos;

        data.scale = scale;

        data.rotation = rot;

        data.createTime = Time.time;



        //locate chunk
        Vector2Int coord = GetChunkCoord(pos);

        //create chunk if needed
        if (!chunks.ContainsKey(coord))
        {
            chunks[coord] = new List<footPrintData>();
        }

        chunks[coord].Add(data);
        return data;
    }

    void checkAndDeleteOldestIfNeeded()
    {
            float oldestTime = float.MaxValue;
            Vector2Int targetChunkKey = Vector2Int.zero;
            bool footprintFound = false;

            // STEP 1: Find the absolute oldest footprint across all chunks
            foreach (var pair in chunks)
            {
                List<footPrintData> chunk = pair.Value;

                // Since chunks are chronologically ordered, index 0 is always the oldest in that chunk
                if (chunk.Count > 0)
                {
                    if (chunk[0].createTime < oldestTime)
                    {
                        oldestTime = chunk[0].createTime;
                        targetChunkKey = pair.Key;
                        footprintFound = true;
                    }
                }
            }

            // STEP 2: Delete the oldest footprint and clean up empty chunks
            if (footprintFound)
            {
                // Remove the oldest element from the target chunk
                chunks[targetChunkKey].RemoveAt(0);

                // Check if that specific chunk is now empty and remove it
                if (chunks[targetChunkKey].Count == 0)
                {
                    chunks.Remove(targetChunkKey);
                }
            }
    }

    void CleanupOldFootprints()
    {
        float currentTime =
            Time.time;

        List<Vector2Int> emptyChunks =
            new List<Vector2Int>();

        foreach (var pair in chunks)
        {
            List<footPrintData> chunk = pair.Value;

            while (chunk.Count > 0 && currentTime - chunk[0].createTime > footprintLifetime)
            {
                chunk.RemoveAt(0);
            }

            // MARK EMPTY CHUNKS
            if (chunk.Count == 0)
            {
                emptyChunks.Add(pair.Key);
            }
        }

        // REMOVE EMPTY CHUNKS
        foreach (Vector2Int coord in emptyChunks)
        {
            chunks.Remove(coord);
        }
    }

    void DrawNearbyFootprints()
    {
        // HIDE ALL QUADS FIRST
        foreach (GameObject quad in activeQuads)
        {
            quad.SetActive(false);
        }

        Vector3 center = snowCameraFocus.position;
        float radius = localRadius;

        int chunkRadius = Mathf.CeilToInt(radius / chunkSize);

        Vector2Int centerChunk = GetChunkCoord(center);

        int activeIndex = 0;

        // SEARCH NEARBY CHUNKS
        for (int x = -chunkRadius; x <= chunkRadius; x++)
        {
            for (int z = -chunkRadius; z <= chunkRadius; z++)
            {
                Vector2Int coord = new Vector2Int(centerChunk.x + x, centerChunk.y + z);

                // CHUNK DOESN'T EXIST
                if (!chunks.ContainsKey(coord))
                    continue;

                List<footPrintData> chunk = chunks[coord];

                foreach (footPrintData fp in chunk)
                {
                    // OUT OF QUADS
                    if (activeIndex >= activeQuads.Count)
                    {
                        return;
                    }

                    float dist = Vector3.Distance(center, fp.position);

                    float distJen = Vector3.Distance(Jenny.position, fp.position);

                    // OUTSIDE LOCAL RADIUS
                    if (dist > radius)
                        continue;
                    float border_blur = 1f;


                    if (dist > print_fade)
                    {
                        border_blur = Mathf.Clamp01(Mathf.InverseLerp(clamp1, clamp2, distJen));
                    }

                    GameObject quad = activeQuads[activeIndex];

                    quad.SetActive(true);


                    // FOOTPRINT AGE
                    float age = Time.time - fp.createTime;

                    float age_fade = Mathf.Clamp01(1f - age / footprintLifetime);

                    float fade = Mathf.Min(border_blur, age_fade);

                    //fade *= fp.strength;

                    // TRANSFORM
                    quad.transform.position = new Vector3(fp.position.x, fp.position.y - age * .01f, fp.position.z);//fp.position;

                    quad.transform.rotation = fp.rotation;

                    quad.transform.localScale = fp.scale;

                    // APPLY COLOR
                    MeshRenderer renderer = quad.GetComponent<MeshRenderer>();

                    renderer.GetPropertyBlock(propertyBlock);

                    Color color = new Color(fade, fade, fade, fade);

                    propertyBlock.SetColor("_Color", color);

                    renderer.SetPropertyBlock(propertyBlock);

                    activeIndex++;
                }
            }
        }
    }

    public bool IsTargetInFront(Vector3 centerPosition, Vector3 centerForward, Vector3 targetPosition)
    {
        Vector3 directionToTarget = targetPosition - centerPosition;
        float dotProduct = Vector3.Dot(centerForward, directionToTarget);
        return dotProduct > 0;
    }

    public bool IsTargetInFrontOfLine(Vector3 centerPosition, Vector3 centerForward, Vector3 targetPosition)
    {
        Vector2 vectorPQ = targetPosition - centerPosition;

        float dotResult = Vector2.Dot(vectorPQ, centerForward);

        return (dotResult > 0);
    }

    Vector2Int GetChunkCoord(Vector3 pos)
    {
        return new Vector2Int(Mathf.FloorToInt(pos.x / chunkSize), Mathf.FloorToInt(pos.z / chunkSize));
    }



}
