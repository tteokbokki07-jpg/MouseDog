
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class RectangleZone : MonoBehaviour
{
    [Header("Zone Settings")]
    public string zoneName;

    private BoxCollider2D boxCollider;

    public BoxCollider2D Collider
    {
        get
        {
            if (boxCollider == null)
                boxCollider = GetComponent<BoxCollider2D>();

            return boxCollider;
        }
    }

    private void Reset()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;
    }

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.isTrigger = true;
    }

    public bool Contains(Vector2 worldPosition)
    {
        return Collider.OverlapPoint(worldPosition);
    }
}
