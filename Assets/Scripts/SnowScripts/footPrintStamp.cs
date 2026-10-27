using UnityEngine;

public class footPrintStamp : MonoBehaviour
{
    public float pushCooldownTimer;
    public float pushCooldownTime;

    public float stillCooldownTimer;
    public float stillCooldownTime;

    [Header("References")]
    public MeshRenderer footprintRenderer;
    public Transform footprintQuad;
    public Animator JennyAnimator;
    public SnowFootPrintManager footprintManager;

    [Header("Raycast")]
    public LayerMask snowLayer;

    [Header("End of Toe")]
    public Transform toe;

    [Header("Settings")]
    //public float plantVelocityThreshold = 0.02f;

    //public float stampCooldown = 0.25f;

    Vector3 lastPosition;

    

    public float footHitMaxDistance = .5f;
    public float toeHitMaxDistance = .25f;

    public float footRealMaxDistance = .05f;
    public float toeRealMaxDistance = .025f;

    public float velocityCheck = .001f;

    public JennyController jennyController;

    private Vector3 prevHitPosition;

    void Start()
    {
        prevHitPosition = new Vector3(-999,-999,-999);
        lastPosition = transform.position;

        stillCooldownTimer = footprintManager.footprintLifetime * 10;
        stillCooldownTime = stillCooldownTimer + 1;
        pushCooldownTime = pushCooldownTimer + 1;

        footprintRenderer.enabled = false;
    }


    private void Update()
    {
        //Foot Velocity
        Vector3 velocity = (transform.position - lastPosition) / Time.deltaTime;

        lastPosition = transform.position;
        stillCooldownTime++;

        //Set up ray cast variables
        Vector3 rayDirection = Vector3.down;
        RaycastHit footHit;
        Vector3 footOrigin = transform.position;

        RaycastHit toeHit;
        Vector3 toeOrigin = toe.transform.position;

        bool hitSnow = false;
        if (Physics.Raycast(footOrigin, rayDirection, out footHit, footHitMaxDistance, snowLayer) && Physics.Raycast(toeOrigin, rayDirection, out toeHit, toeHitMaxDistance, snowLayer))
        {
            //hit snow
            if (toeHit.distance < toeRealMaxDistance && footHit.distance < footRealMaxDistance)
            {
                Vector3 slopeForward = Vector3.ProjectOnPlane(footprintQuad.transform.forward, footHit.normal);
                Quaternion targetRot = Quaternion.FromToRotation(-footprintQuad.up, footHit.normal) * footprintQuad.rotation;
                Vector3 newFootStampPos = new Vector3(footprintQuad.position.x, footprintQuad.position.y + .4f, footprintQuad.position.z);
                Vector3 curHitPos = footHit.point;

                if (JennyAnimator.GetFloat("Speed") == 0)
                {
                    //Jenny is perfectly still 
                    if (velocity == new Vector3(0, 0, 0))
                    {
                        //Jenny is staying still in same Location

                        ////////////////////////////////////////EVENTUALLY GET RID OF COOL DOWN TIMER FOR STILL AND REPLACE WITH GETTING MOST RECENT FOOTPRINT AND SET AGE = 0 IF STILL IN SAME HIT POSITION
                        if (prevHitPosition == curHitPos & stillCooldownTime > stillCooldownTimer)
                        {
                            print("Still print");
                            SnowFootPrintManager.Instance.AddFootprint(
                                newFootStampPos,
                                footprintQuad.localScale,
                                targetRot
                            );
                            prevHitPosition = curHitPos;
                            stillCooldownTime = 0;
                        }
                        else if (prevHitPosition == curHitPos)
                        {
                            //print("Still Cool");
                            stillCooldownTime += Time.deltaTime;
                        }

                        //Jenny is still but in new location
                        else
                        {
                            print("Sill in new Location");
                            SnowFootPrintManager.Instance.AddFootprint(
                                newFootStampPos,
                                footprintQuad.localScale,
                                targetRot
                            );
                            prevHitPosition = curHitPos;
                            stillCooldownTime = 0;
                        }

                        //Reset all other time vars that aren't still
                        pushCooldownTime = 0;
                    }
                    //Jenny is being pushed or moved by something else 
                    else
                    {
                        if (pushCooldownTime > pushCooldownTimer && (prevHitPosition != newFootStampPos))
                        {
                            print("Push print");
                            SnowFootPrintManager.Instance.AddFootprint(
                                newFootStampPos,
                                footprintQuad.localScale,
                                targetRot
                            );
                            prevHitPosition = curHitPos;
                            pushCooldownTime = 0;
                        }
                        else if ((prevHitPosition != curHitPos))
                        {
                            //print("Push Cool");
                            pushCooldownTime += Time.deltaTime;
                        }

                        //Reset all other time vars that aren't push
                        stillCooldownTime = 0;
                    }
                }
            }
        }








        /*
        if (hitSnow & stillCooldownTime > stillCooldownTimer & JennyAnimator.GetFloat("Speed") == 0 & velocity == new Vector3(0, 0, 0))
        {
            Vector3 slopeForward = Vector3.ProjectOnPlane(footprintQuad.transform.forward, footHit.normal);
            Quaternion targetRot = Quaternion.FromToRotation(-footprintQuad.up, footHit.normal) * footprintQuad.rotation;
            Vector3 newFootStampPos = new Vector3(footprintQuad.position.x, footprintQuad.position.y + .4f, footprintQuad.position.z);

            prevHitPosition = newFootStampPos;

            SnowFootPrintManager.Instance.AddFootprint(
                newFootStampPos,
                footprintQuad.localScale,
                targetRot
            );

            stillCooldownTime = 0;
            pushCooldownTime = pushCooldownTimer;
        }
        else
        {
            if (hitSnow & stillCooldownTime > stillCooldownTimer & JennyAnimator.GetFloat("Speed") == 0)
            {
                Vector3 slopeForward = Vector3.ProjectOnPlane(footprintQuad.transform.forward, footHit.normal);
                Quaternion targetRot = Quaternion.FromToRotation(-footprintQuad.up, footHit.normal) * footprintQuad.rotation;

                Vector3 newFootStampPos = new Vector3(footprintQuad.position.x, footprintQuad.position.y + .4f, footprintQuad.position.z);

                prevHitPosition = newFootStampPos;

                SnowFootPrintManager.Instance.AddFootprint(
                    newFootStampPos,
                    footprintQuad.localScale,
                    targetRot
                );

                stillCooldownTime = 0;
            }
        }

        
        if (hitSnow & prevHitPosition != new Vector3(footprintQuad.position.x, footprintQuad.position.y + .4f, footprintQuad.position.z) & stillCooldownTime > stillCooldownTimer & JennyAnimator.GetFloat("Speed") == 0) //((hitSnow && !planted)|| (velocity.magnitude == velocityCheck && prevVelocityMagnitude != velocityCheck))
        {
            planted = true;

            Vector3 slopeForward = Vector3.ProjectOnPlane(footprintQuad.transform.forward, footHit.normal);
            Quaternion targetRot = Quaternion.FromToRotation(-footprintQuad.up, footHit.normal) * footprintQuad.rotation;

            Vector3 newFootStampPos = new Vector3(footprintQuad.position.x, footprintQuad.position.y + .4f, footprintQuad.position.z);

            prevHitPosition = newFootStampPos;

            SnowFootPrintManager.Instance.AddFootprint(
                newFootStampPos,
                footprintQuad.localScale,
                targetRot
            );

            stillCooldownTime = 0;
        }*/


        // FOOT LIFTED
        if (!hitSnow)
        {
            ;
        }
    }
}
 
