using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class JennyCurTerrainChunk : MonoBehaviour
{
    public Transform jenny;
    public float maxDistance = 50f;
    public float speed = 5.0f;
    void Update()
    {
        Vector3 origin = jenny.transform.position;
        Vector3 direction = Vector3.down;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance))
        {
            Vector3 meshCenter = hit.collider.bounds.center;
            transform.position = meshCenter;
            //transform.position = Vector3.MoveTowards(transform.position, meshCenter, speed * Time.deltaTime);
        }

    }
}
