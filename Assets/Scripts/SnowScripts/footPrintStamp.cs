using UnityEngine;

public class footPrintStamp : MonoBehaviour
{

    [Header("References")]
    public MeshRenderer footprintRenderer;
    public Transform footprintQuad;

    [Header("Raycast")]
    public LayerMask snowLayer;

    [Header("End of Toe")]
    public Transform toe;

    [Header("Settings")]
    //public float plantVelocityThreshold = 0.02f;

    //public float stampCooldown = 0.25f;

    Vector3 lastPosition;

    //float cooldownTimer;

    private bool planted;

    private bool standStill;

    private float prevVelocityMagnitude;

    public float footHitMaxDistance = .5f;
    public float toeHitMaxDistance = .25f;

    public float footRealMaxDistance = .05f;
    public float toeRealMaxDistance = .025f;

    public float velocityCheck = .001f;

    public JennyController jennyController;

    void Start()
    {
        prevVelocityMagnitude = 0;
        lastPosition = transform.position;

        footprintRenderer.enabled = false;
    }


    private void Update()
    {
        //Foot Velocity
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;

        lastPosition = transform.position;


        //Set up ray cast variables
        Vector3 rayDirection = Vector3.down;
        RaycastHit footHit;
        Vector3 footOrigin = transform.position;

        RaycastHit toeHit;
        Vector3 toeOrigin = toe.transform.position;

        bool hitSnow = false;
        if (Physics.Raycast(footOrigin, rayDirection, out footHit, footHitMaxDistance, snowLayer) && Physics.Raycast(toeOrigin, rayDirection, out toeHit, toeHitMaxDistance, snowLayer))
        {
            if (toeHit.distance < toeRealMaxDistance && footHit.distance < footRealMaxDistance)
            {
                hitSnow = true;
            }
        }

        if ((hitSnow && !planted)|| (velocity.magnitude == velocityCheck && prevVelocityMagnitude != velocityCheck))
        {
            planted = true;

            Vector3 slopeForward = Vector3.ProjectOnPlane(footprintQuad.transform.forward, footHit.normal);
            Quaternion targetRot = Quaternion.FromToRotation(-footprintQuad.up, footHit.normal) * footprintQuad.rotation;

            Vector3 newFootStampPos = new Vector3(footprintQuad.position.x, footprintQuad.position.y+.4f, footprintQuad.position.z);

            SnowFootPrintManager.Instance.AddFootprint(
                newFootStampPos,
                footprintQuad.localScale,
                targetRot
            );

            
        //SnowFootPrintManager.Instance.AddFootprint(
            //footprintQuad.position,
            //footprintQuad.localScale,
            //footprintQuad.rotation
        //);
        }


        // FOOT LIFTED
        if (!hitSnow)
        {
            planted = false;
        }

        prevVelocityMagnitude = velocity.magnitude;
        //print(velocity.magnitude);
    }
}
 
