using UnityEngine;

public class CopyRot : MonoBehaviour
{
    public Transform bone1;
    public Transform bone2;

    // Update is called once per frame
    void LateUpdate()
    {
        transform.rotation = Quaternion.Lerp(bone1.rotation, bone2.rotation, .5f);
    }
}
