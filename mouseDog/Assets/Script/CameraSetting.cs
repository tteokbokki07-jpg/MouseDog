
using UnityEngine;
using Unity.Cinemachine;

public class CameraSetting : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private MouseInteraction mouseInteraction;

    private CinemachineFollow follow;

    [Header("Direction Offset")]
    [SerializeField] private Vector3 normalOffset = new Vector3(0f, 5.4f, -10f);
    [SerializeField] private Vector3 leftOffset = new Vector3(2f, 5.4f, -10f);
    [SerializeField] private Vector3 rightOffset = new Vector3(-2f, 5.4f, -10f);

    [Header("Smooth Settings")]
    [SerializeField] private float smoothSpeed = 5f;

    private Vector3 offsetVelocity;

    private void Awake()
    {
        if (cam == null)
        {
            Debug.LogError("CameraSetting: Camera가 연결되지 않았습니다.");
            return;
        }

        follow = cam.GetComponent<CinemachineFollow>();

        if (follow == null)
        {
            Debug.LogError("CameraSetting: CinemachineFollow가 없습니다.");
        }
    }

    private void LateUpdate()
    {
        if (cam == null || follow == null || mouseInteraction == null)
            return;

        UpdateCamera();
    }

    private void UpdateCamera()
    {
        float direction = mouseInteraction.MoveDirection;

        // 정지 상태 또는 이동이 잠긴 경우
        if (!mouseInteraction.CanMove || direction == 0f)
        {
            ApplyCamera(normalOffset);
            return;
        }

        // 이동 방향에 따른 Offset
        Vector3 targetOffset = normalOffset;

        if (direction < 0f)
        {
            targetOffset = leftOffset;
        }
        else if (direction > 0f)
        {
            targetOffset = rightOffset;
        }

        ApplyCamera(targetOffset);
    }

    private void ApplyCamera(Vector3 targetOffset)
    {
        follow.FollowOffset = Vector3.SmoothDamp(
            follow.FollowOffset,
            targetOffset,
            ref offsetVelocity,
            1f / smoothSpeed
        );
    }
}
