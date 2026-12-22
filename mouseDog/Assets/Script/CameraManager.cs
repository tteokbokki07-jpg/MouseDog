
using UnityEngine;
using Unity.Cinemachine;

public class CameraManager : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private MouseInteraction mouseInteraction;

    private CinemachineFollow follow;

    [Header("Offset Settings")]
    [SerializeField] private Vector3 defaultOffset = new Vector3(0f, 0.4f, -10f);
    [SerializeField] private Vector3 leftMoveOffset = new Vector3(1f, 0.4f, -10f);
    [SerializeField] private Vector3 rightMoveOffset = new Vector3(-1f, 0.4f, -10f);

    [Tooltip("이동속도에 따라 좌우 오프셋을 추가할지 설정")]
    [SerializeField] private bool useSpeedBasedOffset = true;

    [Tooltip("이동속도에 따른 좌우 오프셋 배율")]
    [SerializeField] private float speedOffsetMultiplier = 0.5f;

    [Header("Zoom Settings")]
    [SerializeField] private float defaultZoom = 5f;
    [SerializeField] private float maxZoom = 7f;

    [SerializeField] private float minMoveSpeed = 2f;
    [SerializeField] private float maxMoveSpeed = 20f;

    [Header("Smooth Settings")]
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float zoomSmoothSpeed = 2f;

    private Vector3 offsetVelocity;
    private float zoomVelocity;

    private void Awake()
    {
        if (cam == null)
            return;

        follow = cam.GetComponent<CinemachineFollow>();

        if (follow == null)
            Debug.LogError("CinemachineFollow 컴포넌트를 찾을 수 없습니다.");

        // 초기 카메라 설정
        if (follow != null)
            follow.FollowOffset = defaultOffset;

        SetZoom(defaultZoom);
    }

    private void LateUpdate()
    {
        if (cam == null || follow == null || mouseInteraction == null)
            return;

        UpdateCameraOffset();
        UpdateCameraZoom();
    }

    // 좌우 카메라 이동
    private void UpdateCameraOffset()
    {
        float direction = mouseInteraction.MoveDirection;

        // 이동하지 않을 때는 캐릭터가 바라보는 방향 사용
        if (direction == 0f)
        {
            if (mouseInteraction.visual != null)
            {
                direction = Mathf.Sign(
                    mouseInteraction.visual.localScale.x
                );
            }
        }

        Vector3 targetOffset = defaultOffset;

        // 이동 방향에 따른 오프셋 설정
        if (direction < 0f)
        {
            targetOffset = leftMoveOffset;
        }
        else if (direction > 0f)
        {
            targetOffset = rightMoveOffset;
        }

        // 이동속도에 따른 좌우 오프셋 추가
        if (useSpeedBasedOffset && mouseInteraction.MoveDirection != 0f)
        {
            float speed = mouseInteraction.CurrentMoveSpeed;

            float additionalOffset =
                speed * speedOffsetMultiplier;

            // 왼쪽 이동은 카메라 오프셋 +X
            // 오른쪽 이동은 카메라 오프셋 -X
            targetOffset.x += -direction * additionalOffset;
        }

        // 부드러운 카메라 이동
        follow.FollowOffset = Vector3.SmoothDamp(
            follow.FollowOffset,
            targetOffset,
            ref offsetVelocity,
            1f / Mathf.Max(smoothSpeed, 0.01f)
        );
    }

    // 이동속도에 따른 줌 조절
    private void UpdateCameraZoom()
    {
        float speed = mouseInteraction.CurrentMoveSpeed;

        float speedRatio = Mathf.InverseLerp(
            minMoveSpeed,
            maxMoveSpeed,
            speed
        );

        float targetZoom = Mathf.Lerp(
            defaultZoom,
            maxZoom,
            speedRatio
        );

        float currentZoom = cam.Lens.OrthographicSize;

        float newZoom = Mathf.SmoothDamp(
            currentZoom,
            targetZoom,
            ref zoomVelocity,
            1f / Mathf.Max(zoomSmoothSpeed, 0.01f)
        );

        SetZoom(newZoom);
    }

    // 카메라 줌 적용
    private void SetZoom(float zoom)
    {
        if (cam == null)
            return;

        LensSettings lens = cam.Lens;
        lens.OrthographicSize = zoom;
        cam.Lens = lens;
    }
}
