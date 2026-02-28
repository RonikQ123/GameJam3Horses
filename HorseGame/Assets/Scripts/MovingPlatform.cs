using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;

    [Header("How far it tries to move left/right from its start")]
    public float moveDistance = 4f;

    [Header("Global bounds (set by LevelBounds or spawner)")]
    public float globalMinX = -8.5f;
    public float globalMaxX = 8.5f;

    private Rigidbody2D rb;
    private float direction = 1f;
    private float startX;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;

        LevelBounds bounds = FindFirstObjectByType<LevelBounds>();
        if (bounds != null)
        {
            globalMinX = bounds.LeftX;
            globalMaxX = bounds.RightX;
        }
    }

    void FixedUpdate()
    {
        float minX = startX - moveDistance;
        float maxX = startX + moveDistance;

        minX = Mathf.Max(minX, globalMinX);
        maxX = Mathf.Min(maxX, globalMaxX);

        Vector2 pos = rb.position;
        pos.x += direction * speed * Time.fixedDeltaTime;

        if (pos.x >= maxX)
        {
            pos.x = maxX;
            direction = -1f;
        }
        else if (pos.x <= minX)
        {
            pos.x = minX;
            direction = 1f;
        }

        rb.MovePosition(pos);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            var contact = collision.GetContact(i);
            if (contact.normal.y > 0.5f)
            {
                collision.transform.SetParent(transform);
                return;
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                collision.transform.SetParent(transform);
                return;
            }
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
            collision.transform.SetParent(null);
    }
}