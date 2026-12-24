
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MouseInteraction : MonoBehaviour
{
    [Serializable]
    public class ZoneCursor
    {
        public RectangleZone zone;
        public Sprite cursorSprite;
        public Sprite cursorClickSprite; // 클릭 중 이미지
    }

    [Header("Player Settings")]
    public Transform player;
    public Transform visual;
    public Animator animator;
    public Rigidbody2D playerRb;
    [SerializeField] private UImanager uiManager;
    private float moveDirection = 0f; // 이동 방향 저장
    private ContactFilter2D movementFilter; // 충돌 감지용
    public bool CanMove => uiManager == null || uiManager.canMove;
    private RaycastHit2D[] castResults = new RaycastHit2D[8];
    public float MoveDirection => moveDirection;
    public float CurrentMoveSpeed => moveSpeed;
    
    public float moveSpeed = 5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public bool isGround;
    public LayerMask groundLayer;
    public bool IsGround => isGround;


    [Header("Cursor Settings")]
    public Canvas canvas;
    public Image cursorImage;
    public Sprite defaultCursor;
    public bool isCilck = false; // 마우스 좌클릭 상태
    private RectangleZone clickStartZone; //클릭 시작한 구역
    private RectangleZone currentZone; //현재 마우스가 위치한 구역
    public Slider cursorSizeSlider; // 커서 크기 조절 슬라이더
    public Vector2 baseCursorSize = new Vector2(80f, 80f); // 기본 커서 크기
    private float cursorScale = 1f; // 커서 크기 배율

    [Header("Zone Settings")]
    public List<ZoneCursor> zoneCursors = new List<ZoneCursor>();

    private Camera mainCamera;
    private Sprite currentSprite;

    private void Awake()
    {
        if (playerRb == null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();
        }

        if (uiManager == null)
            uiManager = FindObjectOfType<UImanager>();

        movementFilter = new ContactFilter2D();
        movementFilter.useTriggers = false;

        mainCamera = Camera.main;

        if (cursorImage != null)
        {
            currentSprite = null;
            SetCursorSprite(defaultCursor);
        }
        // 저장된 커서 크기 불러오기
        float savedScale = PlayerPrefs.GetFloat("CursorScale", 1f);

        // 슬라이더 초기 설정
        if (cursorSizeSlider != null)
        {
            cursorSizeSlider.minValue = 0.5f;
            cursorSizeSlider.maxValue = 2f;

            cursorSizeSlider.SetValueWithoutNotify(savedScale);

            // 슬라이더 변경 이벤트 연결
            cursorSizeSlider.onValueChanged.AddListener(SetCursorScale);
        }

        SetCursorScale(savedScale);

        Cursor.visible = false;
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        UpdatePlayerDirection(mousePosition);
        UpdateCursorPosition(mousePosition);

        // 현재 마우스가 위치한 구역 확인
        UpdateCursorSprite(mousePosition);

        // 클릭 시작 및 해제, 구역 이탈 확인
        UpdateClickState();

        // 커서 이미지 갱신
        UpdateCursorSprite(mousePosition);

        // 캐릭터 행동 처리
        CursorFunction();

        if (moveSpeed >= 12)
        {
            animator.SetBool("Fast", true);
        }
        else
        {
            animator.SetBool("Fast", false);
        }
    }
    private void FixedUpdate() //플레이어 이동 처리
    {
        if (playerRb == null)
            return;

        // 바닥 접촉 여부 확인
        isGround = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        if (!CanMove)
        {
            playerRb.linearVelocity = new Vector2(0f, playerRb.linearVelocity.y);

            if (animator != null)
                animator.SetBool("Move", false);

            return;
        }

        // 이동하지 않는 경우
        if (moveDirection == 0f)
        {
            playerRb.linearVelocity = new Vector2(
                0f,
                playerRb.linearVelocity.y
            );

            if (animator != null)
                animator.SetBool("Move", false);

            return;
        }

        // 이동 방향 설정
        Vector2 direction = Vector2.right * moveDirection;

        // 이동할 방향에 장애물이 있는지 검사
        float checkDistance = moveSpeed * Time.fixedDeltaTime + 0.02f;

        int hitCount = playerRb.Cast(
            direction,
            movementFilter,
            castResults,
            checkDistance
        );

        bool isBlocked = false;

        for (int i = 0; i < hitCount; i++)
        {
            // 이동 방향을 막는 벽인지 확인
            if (castResults[i].normal.x * moveDirection < -0.5f)
            {
                isBlocked = true;
                break;
            }
        }

        // 충돌 여부에 따른 이동
        if (isBlocked)
        {
            playerRb.linearVelocity = new Vector2(
                0f,
                playerRb.linearVelocity.y
            );
        }
        else
        {
            playerRb.linearVelocity = new Vector2(
                moveDirection * moveSpeed,
                playerRb.linearVelocity.y
            );
        }

        // 실제 이동 여부에 따른 애니메이션
        if (animator != null)
        {
            animator.SetBool("Move", !isBlocked);
        }
    }

    public void SetMoveSpeed(float speed)
    {
        moveSpeed = speed;

        Debug.Log($"현재 이동속도: {moveSpeed:F1}");
    }

    private void UpdatePlayerDirection(Vector2 mousePosition) // Player 좌우 반전
    {
        if (visual == null || mainCamera == null || player == null)
            return;

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        Vector3 scale = visual.localScale;

        if (mouseWorldPosition.x < player.position.x)
        {
            scale.x = -Mathf.Abs(scale.x);
        }
        else
        {
            scale.x = Mathf.Abs(scale.x);
        }

        visual.localScale = scale;
    }

    public void SetCursorScale(float scale) // 커서 크기 조절
    {
        cursorScale = Mathf.Clamp(scale, 0.5f, 2f);

        if (cursorImage != null)
        {
            cursorImage.rectTransform.sizeDelta =
                baseCursorSize * cursorScale;
        }

        PlayerPrefs.SetFloat("CursorScale", cursorScale);
    }

    private void UpdateCursorPosition(Vector2 mousePosition) // Canvas UI 커서를 마우스 위치에 배치
    {
        if (canvas == null || cursorImage == null)
            return;

        RectTransform canvasRect =
            canvas.transform as RectTransform;

        Camera uiCamera = null;

        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            mousePosition,
            uiCamera,
            out Vector2 localPoint))
        {
            cursorImage.rectTransform.localPosition = localPoint;
        }
    }

    private void UpdateClickState() // 클릭 시작, 해제, 구역 이탈 확인
    {
        // 클릭 시작
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isCilck = true;

            // 클릭을 시작한 구역 저장
            clickStartZone = currentZone;
        }

        // 클릭을 유지한 채 시작 구역에서 벗어난 경우
        if (isCilck &&
            Mouse.current.leftButton.isPressed &&
            clickStartZone != null &&
            currentZone != clickStartZone)
        {
            isCilck = false;
            clickStartZone = null;
        }

        // 클릭 해제
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isCilck = false;
            clickStartZone = null;
        }
    }

    private void CursorFunction()
    {
        moveDirection = 0f;

        bool isPetting = false;

        if (isCilck && clickStartZone != null)
        {
            string zoneName = clickStartZone.zoneName;

            if (zoneName == "MoveLeft" && CanMove)
            {
                moveDirection = -1f;
            }
            else if (zoneName == "MoveRight" && CanMove)
            {
                moveDirection = 1f;
            }
            else if (zoneName == "Pet")
            {
                isPetting = true;
            }
        }

        if (animator != null)
        {
            animator.SetBool("Pet", isPetting);
        }
    }
    private void UpdateCursorSprite(Vector2 mousePosition) // 마우스가 위치한 구역에 따라 커서 이미지 변경
    {
        if (mainCamera == null || cursorImage == null)
            return;

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        currentZone = null;

        foreach (ZoneCursor zoneCursor in zoneCursors)
        {
            if (zoneCursor.zone == null)
                continue;

            if (zoneCursor.zone.Contains(mouseWorldPosition))
            {
                currentZone = zoneCursor.zone;

                // 클릭 중일 때
                if (isCilck && zoneCursor.cursorClickSprite != null)
                {
                    SetCursorSprite(zoneCursor.cursorClickSprite);
                }
                // 클릭하지 않을 때
                else
                {
                    SetCursorSprite(zoneCursor.cursorSprite);
                }

                return;
            }
        }

        // 구역 밖
        SetCursorSprite(defaultCursor);
    }
       
    private void SetCursorSprite(Sprite newSprite) // 실제 Sprite 변경
    {
        if (cursorImage == null || currentSprite == newSprite)
            return;

        currentSprite = newSprite;
        cursorImage.sprite = newSprite;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }
    private void OnDrawGizmosSelected() // 바닥 체크 영역 시각화
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
