using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SpeedAndStemina : MonoBehaviour
{
    [Header("Movement Speed Settings")]
    [SerializeField] private MouseInteraction mouseInteraction;
    [SerializeField] private UImanager uiManager;
    [SerializeField] private float speedChangeRate = 20f;
    public bool isFast;
    public float targetSpeed = 5f;
    [Header("Fill Settings")]
    [SerializeField] private Image fillImage;
    public bool targetFill;
    [Header("Slider Settings")]
    public Slider SteminaSilder;
    public float stemina = 1f;
    public float usingstemina = 0.05f;
    public float jumpstemina = 0.1f;
    public float healstemina = 0.1f;
    private bool isPanting;

    private void Awake()
    {
        if (uiManager == null)
            uiManager = FindObjectOfType<UImanager>();
    }

    private void Update()
    {
        if (mouseInteraction == null)
            return;

        SpeedSetting();
        UpdateStemina();
        UpdateSteminaSlider();

        if (isPanting || !mouseInteraction.IsGround || Mouse.current == null ||
            (uiManager != null && !uiManager.canScroll))
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0f)
            TrueFast();
        else if (scroll < 0f)
            FalseFast();
    }

    public void TrueFast()
    {
        isFast = true;
        targetSpeed = 18.5f;
        targetFill = true;
    }

    public void FalseFast()
    {
        isFast = false;
        targetSpeed = 10f;
        targetFill = false;
    }

    private void UpdateStemina()
    {
        bool canMove = uiManager == null || uiManager.canMove;
        bool isMoving = canMove &&
            mouseInteraction.playerRb != null &&
            Mathf.Abs(mouseInteraction.playerRb.linearVelocity.x) > 0.01f;

        if (isMoving)
        {
            float staminaUseMultiplier = isFast ? 1.25f : 1f;
            stemina -= usingstemina * staminaUseMultiplier * Time.deltaTime;
            if (stemina < 0.096f)
                Pant();
        }
        else
        {
            float staminaHealMultiplier = isPanting ? 2.2f : 1f;
            stemina = Mathf.Min(
                1f,
                stemina + healstemina * staminaHealMultiplier * Time.deltaTime
            );
        }
    }

    private void UpdateSteminaSlider()
    {
        if (SteminaSilder != null)
            SteminaSilder.SetValueWithoutNotify(stemina);
    }

    public void JumpingStemina()
    {
        if (uiManager != null && !uiManager.canJump)
            return;

        stemina = Mathf.Max(0f, stemina - jumpstemina);
        UpdateSteminaSlider();
        if (stemina < 0.096f)
            Pant();
    }

    public void Pant()
    {
        if (isPanting)
            return;
        mouseInteraction.animator.SetBool("Pant", true);
        stemina = Mathf.Max(0.096f, stemina);
        isPanting = true;
        isFast = false;
        targetSpeed = 0f;
        targetFill = false;
        if (uiManager != null)
        {
            uiManager.canJump = false;
            uiManager.canMove = false;
        }
        StartCoroutine(ResumeAfterPant());
    }

    private IEnumerator ResumeAfterPant()
    {
        yield return new WaitForSeconds(1.5f);
        isPanting = false;
        mouseInteraction.animator.SetBool("Pant", false);
        if (uiManager != null)
        {
            uiManager.canJump = true;
            uiManager.canMove = true;
        }
        FalseFast();
    }

    private void SpeedSetting()
    {
        mouseInteraction.moveSpeed = Mathf.MoveTowards(
            mouseInteraction.moveSpeed,
            targetSpeed,
            speedChangeRate * Time.deltaTime
        );

        if (fillImage == null)
            return;

        float targetFillAmount = targetFill ? 1f : 0f;
        fillImage.fillAmount = Mathf.MoveTowards(
            fillImage.fillAmount,
            targetFillAmount,
            speedChangeRate * Time.deltaTime / 2f
        );
    }
}
