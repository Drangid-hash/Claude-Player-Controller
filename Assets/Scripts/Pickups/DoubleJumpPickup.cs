using UnityEngine;

public class DoubleJumpPickup : MonoBehaviour
{
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobSpeed     = 2f;
    [SerializeField] private float rotateSpeed  = 90f;

    private Vector3 startPos;

    private void Awake()
    {
        // Self-colour: golden yellow, no external sprite needed
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite == null)
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false)
                          { filterMode = FilterMode.Point };
            var pixels = new Color32[16];
            for (int i = 0; i < 16; i++) pixels[i] = new Color32(255, 200, 50, 255);
            tex.SetPixels32(pixels);
            tex.Apply();
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, 4, 4),
                                      new Vector2(0.5f, 0.5f), 4f);
        }
    }

    private void Start() => startPos = transform.position;

    private void Update()
    {
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobAmplitude);
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<Player>();
        if (player == null) return;

        player.JumpState.UnlockDoubleJump();
        Debug.Log("[DoubleJumpPickup] Double jump unlocked!");
        Destroy(gameObject);
    }
}
