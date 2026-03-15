using UnityEngine;

/// <summary>
/// Attach to any collider that should be passable by specific matter forms.
/// Uses Physics2D.IgnoreCollision to toggle solidity against the player
/// whenever their current form changes.
/// </summary>
public class FormPermeableCollider : MonoBehaviour
{
    [Tooltip("Forms that can pass through this collider.")]
    [SerializeField] private MatterForm[] permeableForms;

    private Collider2D col;
    private Player     player;
    private MatterForm lastForm = (MatterForm)(-1);  // force update on first frame

    private void Start()
    {
        col    = GetComponent<Collider2D>();
        player = FindFirstObjectByType<Player>();

        if (player == null)
        {
            Debug.LogWarning($"FormPermeableCollider on '{name}': no Player found in scene.");
            enabled = false;
            return;
        }

        UpdateIgnore();
    }

    private void Update()
    {
        if (player.CurrentForm != lastForm)
            UpdateIgnore();
    }

    private void UpdateIgnore()
    {
        lastForm       = player.CurrentForm;
        bool permeable = System.Array.IndexOf(permeableForms, lastForm) >= 0;
        Physics2D.IgnoreCollision(player.MovementCollider, col, permeable);
    }
}
