
using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;

public class CameraSetting : MonoBehaviour
{
    [System.Serializable]
    public class CameraPoint
    {
        public float speed = 2f;
        public float zoom = 5f;
    }

    [Header("Camera Settings")]
    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private MouseInteraction mouseInteraction;

    private CinemachineFollow follow;

    [Header("Direction Offset")]
    [SerializeField] private Vector3 normalOffset = new Vector3(0f, 5.4f, -10f);
    [SerializeField] private Vector3 leftOffset = new Vector3(2f, 5.4f, -10f);
    [SerializeField] private Vector3 rightOffset = new Vector3(-2f, 5.4f, -10f);

    [Header("Camera Points")]
    [SerializeField]
    private List<CameraPoint> cameraPoints =
        new List<CameraPoint>()
    {
    new CameraPoint { speed = 0f, zoom = 6.5f },
    new CameraPoint { speed = 2f, zoom = 6.75f },
    new CameraPoint { speed = 4f, zoom = 7f },
    new CameraPoint { speed = 8f, zoom = 7.25f },
    new CameraPoint { speed = 12f, zoom = 7.5f },
    new CameraPoint { speed = 16f, zoom = 8.25f },
    new CameraPoint { speed = 20f, zoom = 9f }
    };

    [Header("Smooth Settings")]
    [SerializeField] private float smoothSpeed = 5f;

    private Vector3 offsetVelocity;
    private float zoomVelocity;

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

        // 정지 상태
        if (direction == 0f)
        {
            ApplyCamera(normalOffset, GetDefaultZoom());
            return;
        }

        if (cameraPoints == null || cameraPoints.Count == 0)
            return;

        float speed = mouseInteraction.CurrentMoveSpeed;

        CameraPoint lower = cameraPoints[0];
        CameraPoint upper = cameraPoints[0];

        if (speed <= cameraPoints[0].speed)
        {
            lower = upper = cameraPoints[0];
        }
        else
        {
            for (int i = 0; i < cameraPoints.Count - 1; i++)
            {
                if (speed <= cameraPoints[i + 1].speed)
                {
                    lower = cameraPoints[i];
                    upper = cameraPoints[i + 1];
                    break;
                }

                lower = upper = cameraPoints[cameraPoints.Count - 1];
            }
        }

        float t = Mathf.Approximately(lower.speed, upper.speed)
            ? 0f
            : Mathf.InverseLerp(lower.speed, upper.speed, speed);

        float targetZoom = Mathf.Lerp(lower.zoom, upper.zoom, t);

        // 이동 방향에 따른 Offset
        Vector3 targetOffset = normalOffset;

        if (direction < 0f)
            targetOffset = leftOffset;
        else if (direction > 0f)
            targetOffset = rightOffset;

        ApplyCamera(targetOffset, targetZoom);
    }

    private void ApplyCamera(Vector3 targetOffset, float targetZoom)
    {
        follow.FollowOffset = Vector3.SmoothDamp(
            follow.FollowOffset,
            targetOffset,
            ref offsetVelocity,
            1f / smoothSpeed
        );

        var lens = cam.Lens;

        lens.OrthographicSize = Mathf.SmoothDamp(
            lens.OrthographicSize,
            targetZoom,
            ref zoomVelocity,
            1f / smoothSpeed
        );

        cam.Lens = lens;
    }

    private float GetDefaultZoom()
    {
        if (cameraPoints == null || cameraPoints.Count == 0)
            return cam.Lens.OrthographicSize;

        return cameraPoints[0].zoom;
    }
}
