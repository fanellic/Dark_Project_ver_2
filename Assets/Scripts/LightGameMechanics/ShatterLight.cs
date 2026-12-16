using UnityEngine;
using UnityEngine.InputSystem;

public class ShatterLight : MonoBehaviour
{
    public GameObject wholeObject;
    public Rigidbody[] shards;
    public Transform playerOrigin;
    public float downwardImpulse = 2.5f;
    public float horizontalPush = 0.04f;
    public float maxRange = 20f;
    public float rockSpeed = 28f;

    //public float explosionForce = 100f;
    //public float explosionRadius = 2f;
    //public float YForce = 0.4f;

    private bool hasShattered = false;

    void Start()
    {
        foreach (Rigidbody r in shards)
        {
            r.gameObject.SetActive(false);
            r.isKinematic = true;
        }

        wholeObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (hasShattered) return;
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame) return;
        print("click");

        Camera cam = Camera.main;
        if (cam == null || playerOrigin == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray cameraRay = cam.ScreenPointToRay(mousePos);
        

        if (Physics.Raycast(cameraRay, out RaycastHit mouseHit))
        {
            print("hit");
            // 2. Cast a ray from the player's position toward that clicked point
            Vector3 direction = (mouseHit.point - playerOrigin.position).normalized;
            Ray playerRay = new Ray(playerOrigin.position, direction);

            if (Physics.Raycast(playerRay, out RaycastHit hit, maxRange))
            {
                print("Jenny Hit");
                print(hit.transform.gameObject);
                if (hit.transform.gameObject == wholeObject)
                {
                    Shatter(hit.point, direction * rockSpeed);
                }
            }
        }
    }

    void Shatter(Vector3 hitPoint, Vector3 rockVelocity)
    {
        print("shatter");
        hasShattered = true;
        wholeObject.SetActive(false);

        Vector3 dropImpulse = new Vector3(rockVelocity.x * horizontalPush, -Mathf.Abs(downwardImpulse), rockVelocity.z * horizontalPush);

        foreach (Rigidbody r in shards)
        {
            r.gameObject.SetActive(true);
            r.isKinematic = false;
            r.AddForceAtPosition(dropImpulse, hitPoint, ForceMode.Impulse);
        }
    }
}
