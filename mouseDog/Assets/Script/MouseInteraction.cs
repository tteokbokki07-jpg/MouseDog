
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
    }

    [Header("Player Settings")]
    [SerializeField] private Transform player;

    [Header("Cursor Settings")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image cursorImage;

    [Header("Zone Settings")]
    [SerializeField] private List<ZoneCursor> zoneCursors = new List<ZoneCursor>();

    [Header("Default Cursor")]
    [SerializeField] private Sprite defaultCursor;

    private Camera mainCamera;
    private Sprite currentSprite;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (cursorImage != null)
        {
            currentSprite = null;
            SetCursorSprite(defaultCursor);
        }

        Cursor.visible = false;
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        UpdatePlayerDirection(mousePosition);
        UpdateCursorPosition(mousePosition);
        UpdateCursorSprite(mousePosition);
    }

    // Player 좌우 반전
    private void UpdatePlayerDirection(Vector2 mousePosition)
    {
        if (player == null || mainCamera == null)
            return;

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        if (mouseWorldPosition.x < player.position.x)
        {
            Vector3 scale = player.localScale;
            scale.x = -Mathf.Abs(scale.x);
            player.localScale = scale;
        }
        else
        {
            Vector3 scale = player.localScale;
            scale.x = Mathf.Abs(scale.x);
            player.localScale = scale;
        }
    }

    // Canvas UI 커서를 마우스 위치에 배치
    private void UpdateCursorPosition(Vector2 mousePosition)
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

    // 마우스가 위치한 구역에 따라 커서 이미지 변경
    private void UpdateCursorSprite(Vector2 mousePosition)
    {
        if (mainCamera == null || cursorImage == null)
            return;

        Vector3 mouseWorldPosition =
            mainCamera.ScreenToWorldPoint(mousePosition);

        foreach (ZoneCursor zoneCursor in zoneCursors)
        {
            if (zoneCursor.zone == null)
                continue;

            if (zoneCursor.zone.Contains(mouseWorldPosition))
            {
                SetCursorSprite(zoneCursor.cursorSprite);
                return;
            }
        }

        // 어떤 구역에도 속하지 않은 경우
        SetCursorSprite(defaultCursor);
    }

    // 실제 Sprite 변경
    private void SetCursorSprite(Sprite newSprite)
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
}
