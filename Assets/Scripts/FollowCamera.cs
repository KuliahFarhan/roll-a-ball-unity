using UnityEngine;

public sealed class FollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField, Range(0f, 1f)] private float followFraction = .22f;

    private Vector3 cameraOrigin;
    private Vector3 playerOrigin;

    private void Start()
    {
        cameraOrigin = transform.position;
        playerOrigin = target.position;
    }

    private void LateUpdate()
    {
        Vector3 travel = target.position - playerOrigin;
        travel.y = 0f;
        transform.position = cameraOrigin + travel * followFraction;
    }
}
