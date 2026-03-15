using TMPro;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerStateDisplay : MonoBehaviour
{
    private Player      player;
    private TextMeshPro label;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Start()
    {
        var go = new GameObject("PlayerStateLabel");
        go.transform.SetParent(transform);

        // Position above the sprite in local space.
        // Player lossyScale.y = 1.5, sprite half-height = 0.5 local units,
        // so sprite top = 0.75 world units. localPosition.y = 0.8 gives ~1.2 world units above centre.
        go.transform.localPosition = new Vector3(0f, 0.8f, 0f);

        // Counteract the player's non-uniform scale so the text isn't stretched.
        Vector3 s = transform.lossyScale;
        go.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f);

        label = go.AddComponent<TextMeshPro>();
        label.text      = "Idle";
        label.fontSize  = 3f;
        label.alignment = TextAlignmentOptions.Center;
        label.color     = Color.white;
        label.GetComponent<Renderer>().sortingOrder = 10;

        // Ensure the RectTransform has a non-zero size — TMP won't render without it.
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(4f, 1f);
    }

    private void Update()
    {
        if (label == null || player.StateMachine?.CurrentState == null) return;

        string stateName = player.StateMachine.CurrentState
                               .GetType().Name
                               .Replace("Player", "")
                               .Replace("State",  "");
        label.text = stateName;
    }
}
