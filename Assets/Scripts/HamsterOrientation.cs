using UnityEngine;

public sealed class HamsterOrientation : MonoBehaviour
{
    private static readonly Quaternion UprightPose =
        Quaternion.LookRotation(new Vector3(0f, .65f, -1f), Vector3.up);

    private void LateUpdate()
    {
        transform.rotation = UprightPose;
    }
}
