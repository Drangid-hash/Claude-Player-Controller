using UnityEngine;

/// <summary>
/// Carries the player along with a MovingPlatform when standing on top of it.
/// Detection uses OnCollision callbacks so it works regardless of platform speed.
/// Only activates when the contact normal points upward (player on top),
/// so wall-sliding or ledge-grabbing the side of a moving platform does NOT trigger riding.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlatformRider : MonoBehaviour
{
    private Rigidbody2D    rb;
    private MovingPlatform currentPlatform;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void FixedUpdate()
    {
        if (currentPlatform == null) return;

        // Offset the player by exactly the same amount the platform moved this step
        rb.position += currentPlatform.DeltaPosition;
    }

    private void OnCollisionEnter2D(Collision2D col)  => TrySetPlatform(col);
    private void OnCollisionStay2D(Collision2D col)   => TrySetPlatform(col);

    private void OnCollisionExit2D(Collision2D col)
    {
        var mp = col.gameObject.GetComponent<MovingPlatform>();
        if (mp != null && mp == currentPlatform)
            currentPlatform = null;
    }

    private void TrySetPlatform(Collision2D col)
    {
        var mp = col.gameObject.GetComponent<MovingPlatform>();
        if (mp == null) return;

        // Contact normal in these callbacks points FROM the other collider TO this one.
        // normal.y > 0.5 means the platform surface is below the player — player is on top.
        foreach (ContactPoint2D c in col.contacts)
        {
            if (c.normal.y > 0.5f)
            {
                currentPlatform = mp;
                return;
            }
        }
    }
}
