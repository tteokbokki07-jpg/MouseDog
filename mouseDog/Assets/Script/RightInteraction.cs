using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class RightInteraction : MonoBehaviour
{
    [Header("Jump Charge UI")]
    public Image JumpChargebackImage;
    public Image JumpChargeImage;
    public Image JumpChargeOverImage;

    [Header("Player Settings")]
    public Rigidbody2D playerRb;
    public MouseInteraction mouseInteraction;
    [SerializeField] private SpeedAndStemina speedAndStemina;
    [SerializeField] private UImanager uiManager;

    public float JumpCooldown = 0.1f;
    public float CoyoteTime = 0.1f;
    private float jumpCooldownTimer = 0f;
    private float coyoteTimer = 0f;
    private bool hasJumpedSinceLanding = false;

    private float jumpForce = 5f;
    private bool isCharging = false;
    private float fullChargeTimer = 0f;
    private bool isOvercharged = false;
    private bool isWaitingForGround = false;
    public float JumpChargeAmount =>
        JumpChargeImage != null ? JumpChargeImage.fillAmount : 0f;

    private void Awake()
    {
        if (speedAndStemina == null)
            speedAndStemina = FindObjectOfType<SpeedAndStemina>();

        if (uiManager == null)
            uiManager = FindObjectOfType<UImanager>();
    }

    private void Start()
    {
        // 초기 충전량 설정
        if (JumpChargeImage != null)
            JumpChargeImage.fillAmount = 0f;

        if (JumpChargeOverImage != null)
            JumpChargeOverImage.fillAmount = 0f;

        // 충전 UI 숨기기
        if (JumpChargebackImage != null)
            JumpChargebackImage.gameObject.SetActive(false);
    }

    private void Update()
    {
        jumpCooldownTimer = Mathf.Max(
            0f,
            jumpCooldownTimer - Time.deltaTime
        );

        if (mouseInteraction != null && mouseInteraction.IsGround)
        {
            coyoteTimer = CoyoteTime;

            if (playerRb != null && playerRb.linearVelocity.y <= 0f)
                hasJumpedSinceLanding = false;
        }
        else
        {
            coyoteTimer = Mathf.Max(0f, coyoteTimer - Time.deltaTime);
        }

        // 점프 및 낙하 애니메이션 갱신
        UpdateJumpAnimation();

        if (uiManager != null && !uiManager.canJump)
        {
            CancelJumpCharge();
            return;
        }

        if (Mouse.current == null || mouseInteraction == null)
            return;

        // 우클릭을 누른 순간
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            if (!hasJumpedSinceLanding &&
                (mouseInteraction.IsGround || coyoteTimer > 0f))
            {
                StartCharging();
            }
            else if (!mouseInteraction.IsGround)
            {
                // 공중이라면 착지할 때까지 대기
                isWaitingForGround = true;
            }
        }

        // 공중에서 우클릭을 누른 채 착지했을 때
        if (isWaitingForGround && !hasJumpedSinceLanding
            && mouseInteraction.IsGround && Mouse.current.rightButton.isPressed)
        {
            isWaitingForGround = false;
            StartCharging();
        }

        // 차징 중
        if (isCharging && Mouse.current.rightButton.isPressed)
        {
            if (JumpChargeImage != null)
            {
                if (!isOvercharged)
                {
                    if (JumpChargeImage.fillAmount < 1f)
                    {
                        JumpChargeImage.fillAmount = Mathf.Min(
                            1f,
                            JumpChargeImage.fillAmount + Time.deltaTime / 1.25f
                        );

                        if (JumpChargeImage.fillAmount >= 1f)
                            fullChargeTimer = 0f;
                    }
                    else
                    {
                        fullChargeTimer += Time.deltaTime;

                        if (JumpChargeOverImage != null)
                        {
                            JumpChargeOverImage.fillAmount = Mathf.Clamp01(
                                fullChargeTimer / 1.5f
                            );
                        }

                        if (fullChargeTimer >= 1.5f)
                            isOvercharged = true;
                    }
                }
                else
                {
                    JumpChargeImage.fillAmount = Mathf.Max(
                        0f,
                        JumpChargeImage.fillAmount - Time.deltaTime / 2f
                    );

                    if (JumpChargeOverImage != null)
                    {
                        JumpChargeOverImage.fillAmount = Mathf.Max(
                            0f,
                            JumpChargeOverImage.fillAmount - Time.deltaTime / 2f
                        );
                    }
                }
            }
        }

        // 우클릭 해제
        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            isWaitingForGround = false;

            if (isCharging)
            {
                SetJumpForce();
                Jump();

                isCharging = false;
                fullChargeTimer = 0f;
                isOvercharged = false;

                if (JumpChargebackImage != null) // 충전 UI 숨기기
                    JumpChargebackImage.gameObject.SetActive(false);

                if (JumpChargeImage != null) // 충전량 초기화
                    JumpChargeImage.fillAmount = 0f;
            }
        }
    }


    private void SetJumpForce() // 충전량에 따른 점프 힘 설정
    {
        float charge = JumpChargeImage.fillAmount;

        if (charge <= 0.33f)
        {
            jumpForce = 6.95f;
        }
        else if (charge <= 0.66f)
        {
            jumpForce = 9.2f;
        }
        else if (charge <= 0.99f)
        {
            jumpForce = 10.7f;
        }
        else if (charge <= 1f)
        {
            jumpForce = 12.75f;
        }

        Debug.Log($"점프 충전량: {charge:F2} / 점프 힘: {jumpForce}");
    }

    
    private void Jump() // 플레이어 점프
    {
        if (playerRb == null || jumpCooldownTimer > 0f || hasJumpedSinceLanding)
            return;

        playerRb.AddForce(
            Vector2.up * (jumpForce + (mouseInteraction.moveSpeed / 30f)),
            ForceMode2D.Impulse
        );

        if (speedAndStemina != null)
            speedAndStemina.JumpingStemina();

        hasJumpedSinceLanding = true;
        jumpCooldownTimer = JumpCooldown;
    }
    private void CancelJumpCharge()
    {
        isCharging = false;
        isWaitingForGround = false;
        fullChargeTimer = 0f;
        isOvercharged = false;

        if (JumpChargebackImage != null)
            JumpChargebackImage.gameObject.SetActive(false);
        if (JumpChargeImage != null)
            JumpChargeImage.fillAmount = 0f;
        if (JumpChargeOverImage != null)
            JumpChargeOverImage.fillAmount = 0f;
    }

    private void StartCharging() // 점프 차징 시작
    {
        isCharging = true;
        isWaitingForGround = false;

        fullChargeTimer = 0f;
        isOvercharged = false;

        if (JumpChargeImage != null)
            JumpChargeImage.fillAmount = 0f;
        if (JumpChargeOverImage != null)
            JumpChargeOverImage.fillAmount = 0f;

        if (JumpChargebackImage != null)
            JumpChargebackImage.gameObject.SetActive(true);

        Debug.Log("점프 차징 시작!");
    }
    private void UpdateJumpAnimation()
    {
        if (mouseInteraction == null ||
            mouseInteraction.animator == null ||
            playerRb == null)
            return;

        Animator animator = mouseInteraction.animator;

        // 땅에 닿았을 때
        if (mouseInteraction.IsGround)
        {
            animator.SetBool("Jumping", false);
            animator.SetBool("Falling", false);
            return;
        }

        float verticalSpeed = playerRb.linearVelocity.y;

        // 상승 중
        if (verticalSpeed > 0.05f)
        {
            animator.SetBool("Jumping", true);
            animator.SetBool("Falling", false);
        }
        // 낙하 중
        else if (verticalSpeed < -0.05f)
        {
            animator.SetBool("Jumping", false);
            animator.SetBool("Falling", true);
        }
    }
}
