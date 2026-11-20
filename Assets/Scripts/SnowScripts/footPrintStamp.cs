using UnityEngine;
using static SnowFootPrintManager;

public class footPrintStamp : MonoBehaviour
{
    public float pushCooldownTimer;
    private float pushCooldownTime;

    public float moveStepDistance;

    [Header("References")]
    public MeshRenderer footprintRenderer;
    public Transform footprintQuad;
    public Animator JennyAnimator;

    [Header("Raycast")]
    public LayerMask snowLayer;

    [Header("End of Toe")]
    public Transform toe;

    [Header("Settings")]

    private Vector3 lastPosition;

    public float footHitMaxDistance = .5f;
    public float toeHitMaxDistance = .25f;

    private Vector3 prevHitPosition;
    private footPrintData lastFootprint;
    
    void Start()
    {
        prevHitPosition = new Vector3(-999, -999, -999);
        lastPosition = transform.position;
        pushCooldownTime = pushCooldownTimer + .01f;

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

        if (Physics.Raycast(footOrigin, rayDirection, out footHit, footHitMaxDistance, snowLayer) && Physics.Raycast(toeOrigin, rayDirection, out toeHit, toeHitMaxDistance, snowLayer))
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
                    if (prevHitPosition == curHitPos)
                    {
                        //print("Still maintain");
                        lastFootprint.createTime = Time.time;
                    }

                    //Jenny is still but in new location
                    else
                    {
                        //print("Still print new Location");
                        lastFootprint = SnowFootPrintManager.Instance.AddFootprint(newFootStampPos, footprintQuad.localScale, targetRot);
                        prevHitPosition = curHitPos;
                    }

                    //Reset all other time vars that aren't still
                    pushCooldownTime = 0;
                }
                //Jenny is being pushed or moved by something else 
                else
                {
                    if (pushCooldownTime > pushCooldownTimer && (prevHitPosition != newFootStampPos))
                    {
                        //print("Push print");
                        lastFootprint = SnowFootPrintManager.Instance.AddFootprint(newFootStampPos,footprintQuad.localScale,targetRot);
                        prevHitPosition = curHitPos;
                        pushCooldownTime = 0;
                    }
                    else if ((prevHitPosition != curHitPos))
                    {
                        pushCooldownTime += Time.deltaTime;
                    }
                }

            }
            else
            {
                if (Vector3.Distance(newFootStampPos, prevHitPosition) >= moveStepDistance)
                {
                    lastFootprint = SnowFootPrintManager.Instance.AddFootprint(newFootStampPos, footprintQuad.localScale, targetRot);
                    prevHitPosition = curHitPos;
                    pushCooldownTime = 0;
                }

                //Reset all other time vars that aren't still
                pushCooldownTime = 0;
            }
        }
    }
}

