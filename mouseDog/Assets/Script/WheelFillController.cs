using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class WheelFillController : MonoBehaviour
{
    [Header("Movement Speed Settings")]
    [SerializeField] private MouseInteraction mouseInteraction;
    [SerializeField] private UImanager uiManager;
    [SerializeField] private float minSpeed = 2f;
    [SerializeField] private float maxSpeed = 20f;
    
    
    [Header("Fill Image")]
    [SerializeField] private Image fillImage;
    [SerializeField] private Image fillbackImage;

    [Header("Fill Settings")]
    [SerializeField] private float fillStep = 0.2f;

    [Header("Color Settings")]
    [SerializeField] private Color[] fillColors = new Color[6];


    private void Awake()
    {
        if (uiManager == null)
            uiManager = FindObjectOfType<UImanager>();
    }

    private void Start()
    {
        UpdateFillVisual();
        UpdateMoveSpeed();
    }

    private void Update()
    {
        if (Mouse.current == null || fillImage == null)
            return;

        if (fillbackImage != null) // 충전 UI 표시 여부 업데이트
        {
            fillbackImage.gameObject.SetActive(
                mouseInteraction != null && mouseInteraction.IsGround
            );
        }

        if ((uiManager != null && !uiManager.canScroll) ||
            mouseInteraction == null || !mouseInteraction.IsGround)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0)
        {
            fillImage.fillAmount += fillStep;
        }
        else if (scroll < 0)
        {
            fillImage.fillAmount -= fillStep;
        }

        // Fill Amount 제한
        fillImage.fillAmount =
            Mathf.Clamp01(fillImage.fillAmount);

        UpdateFillColor();
        UpdateMoveSpeed();
    }

    // Fill Amount에 따른 색상 변경
    private void UpdateFillColor()
    {
        if (fillColors == null || fillColors.Length == 0)
            return;

        int colorIndex = Mathf.Min(
            Mathf.FloorToInt(fillImage.fillAmount * 5f),
            fillColors.Length - 1
        );

        fillImage.color = fillColors[colorIndex];
    }

    // Fill Amount에 따른 이동속도 변경
    private void UpdateMoveSpeed()
    {
        if (fillImage == null || mouseInteraction == null)
            return;

        float currentSpeed = Mathf.Clamp(
            maxSpeed * fillImage.fillAmount,
            minSpeed,
            maxSpeed
        );

        mouseInteraction.SetMoveSpeed(currentSpeed);
        UpdateAnimationSpeed(currentSpeed);
    }

    // 이동속도에 따른 애니메이션 속도 변경
    private void UpdateAnimationSpeed(float currentSpeed)
    {
        if (mouseInteraction.animator == null)
            return;

        float animationSpeed;

        if (currentSpeed <= 4f)
        {
            animationSpeed = Mathf.Lerp(
                0.5f,
                0.75f,
                Mathf.InverseLerp(2f, 4f, currentSpeed)
            );
        }
        else if (currentSpeed <= 8f)
        {
            animationSpeed = Mathf.Lerp(
                0.75f,
                1f,
                Mathf.InverseLerp(4f, 8f, currentSpeed)
            );
        }
        else if (currentSpeed <= 12f)
        {
            animationSpeed = 1f;
        }
        else if (currentSpeed <= 16f)
        {
            animationSpeed = Mathf.Lerp(
                1f,
                1.25f,
                Mathf.InverseLerp(12f, 16f, currentSpeed)
            );
        }
        else
        {
            animationSpeed = Mathf.Lerp(
                1.25f,
                1.5f,
                Mathf.InverseLerp(16f, 20f, currentSpeed)
            );
        }

        mouseInteraction.animator.speed = animationSpeed;
    }

    // 초기 Fill 및 색상 갱신
    private void UpdateFillVisual()
    {
        if (fillImage == null)
            return;

        UpdateFillColor();
    }
}
