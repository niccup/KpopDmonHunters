using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 positionOffset;
    [SerializeField] public float smoothTime = 0.2f;
    private Vector3 velocity;
    private void LateUpdate()
    {
        if (player == null) return;
        Vector3 targetPosition = player.position + positionOffset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
    }
}