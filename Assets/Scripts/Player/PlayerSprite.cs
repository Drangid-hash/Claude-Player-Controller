using UnityEngine;

/// <summary>
/// Generates the player's blue placeholder sprite at runtime.
/// Attach to the SpriteObject child so the root Player collider is unaffected by squash-stretch.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerSprite : MonoBehaviour
{
    private void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr.sprite != null) return;   // already assigned via editor

        var tex    = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        var pixels = new Color32[16];
        for (int i = 0; i < 16; i++) pixels[i] = new Color32(76, 153, 255, 255);   // light blue
        tex.SetPixels32(pixels);
        tex.Apply();
        sr.sprite       = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        sr.sortingOrder = 1;
    }
}
