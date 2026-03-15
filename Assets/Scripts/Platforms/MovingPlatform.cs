using UnityEngine;

/// <summary>
/// Moves left and right between two endpoints defined by a travel distance from the spawn position.
/// Uses a Kinematic Rigidbody2D + MovePosition so Unity physics handles collision response.
/// Exposes DeltaPosition so PlatformRider can carry the player smoothly.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float travelDistance = 3.5f;   // units each way from start
    [SerializeField] private float speed          = 2.5f;   // units per second

    /// <summary>World-space displacement applied this FixedUpdate step.</summary>
    public Vector2 DeltaPosition { get; private set; }

    private Rigidbody2D rb;
    private Vector2     startPos;
    private int         dir = 1;   // 1 = right, -1 = left

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType      = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        startPos = rb.position;

        // Zero friction so physics doesn't push the player horizontally.
        // PlatformRider handles carrying explicitly via DeltaPosition.
        var col = GetComponent<BoxCollider2D>();
        if (col != null)
        {
            var mat         = new PhysicsMaterial2D("MovingPlatform_NoFriction");
            mat.friction    = 0f;
            mat.bounciness  = 0f;
            col.sharedMaterial = mat;
        }

        // Build a teal sprite at runtime so no external asset is needed
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            var tex    = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            var pixels = new Color32[16];
            for (int i = 0; i < 16; i++) pixels[i] = new Color32(60, 180, 180, 255);   // teal
            tex.SetPixels32(pixels);
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }
    }

    private void FixedUpdate()
    {
        Vector2 prev = rb.position;
        Vector2 next = prev + Vector2.right * dir * speed * Time.fixedDeltaTime;

        // Reverse at the endpoints
        if (next.x >= startPos.x + travelDistance)
        {
            next.x = startPos.x + travelDistance;
            dir = -1;
        }
        else if (next.x <= startPos.x - travelDistance)
        {
            next.x = startPos.x - travelDistance;
            dir = 1;
        }

        rb.MovePosition(next);
        DeltaPosition = next - prev;
    }
}
