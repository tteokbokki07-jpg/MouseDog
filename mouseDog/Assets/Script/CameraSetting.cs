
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
    [SerializeField] private float airborneOffsetY = 5.4f;

    [Header("Smooth Settings")]
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Jump Charge Zoom")]
    [SerializeField] private RightInteraction rightInteraction;
    [SerializeField] private float zoomOutAmount = 3f;
    [SerializeField] private float zoomSmoothSpeed = 5f;

    private float defaultOrthographicSize;
    private float zoomVelocity;
    private Vector3 offsetVelocity;

    private void Awake()
    {
        if (cam == null)
        {
            Debug.LogError("CameraSetting: Camera가 연결되지 않았습니다.");
            return;
        }

        defaultOrthographicSize = cam.Lens.OrthographicSize;

        if (rightInteraction == null)
            rightInteraction = FindObjectOfType<RightInteraction>();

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
        UpdateZoom();
    }

    private void UpdateZoom()
    {
        if (rightInteraction == null)
            return;

        LensSettings lens = cam.Lens;
        float targetSize = defaultOrthographicSize +
            rightInteraction.JumpChargeAmount * zoomOutAmount;
        lens.OrthographicSize = Mathf.SmoothDamp(
            lens.OrthographicSize,
            targetSize,
            ref zoomVelocity,
            1f / Mathf.Max(0.01f, zoomSmoothSpeed)
        );
        cam.Lens = lens;
    }

    private void UpdateCamera()
    {
        float direction = mouseInteraction.MoveDirection;
        Vector3 targetOffset = normalOffset;

        if (mouseInteraction.CanMove && direction < 0f)
        {
            targetOffset = leftOffset;
        }
        else if (mouseInteraction.CanMove && direction > 0f)
        {
            targetOffset = rightOffset;
        }

        targetOffset.y = mouseInteraction.IsGround ? 5.4f : airborneOffsetY;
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
