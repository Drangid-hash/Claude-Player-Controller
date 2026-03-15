using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

/// <summary>
/// Builds the entire test scene from scratch.
/// Run via: Tools > Setup Player Test Scene
/// </summary>
public static class SceneGenerator
{
    [MenuItem("Tools/Setup Player Test Scene")]
public static void SetupScene()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer == -1)
        {
            Debug.LogError("[SceneGenerator] 'Ground' layer not found. Add it via Edit > Project Settings > Tags & Layers.");
            return;
        }

        // ── PlayerData asset ────────────────────────────────────────────
        PlayerData playerData = GetOrCreatePlayerData(groundLayer);

        // ── Wipe existing test objects ──────────────────────────────────
        ClearTestObjects();

        // ── Platforms / ground ─────────────────────────────────────────
        MakePlatform("Ground",    new Vector3(  0f, -3f,   0), new Vector2(22f, 1f  ), new Color32(80,  80,  80,  255));
        MakePlatform("Platform1", new Vector3( -4f, -1f,   0), new Vector2( 4f, 0.5f), new Color32(100, 100, 100, 255));
        MakePlatform("Platform2", new Vector3(  3f,  0.5f, 0), new Vector2( 3f, 0.5f), new Color32(100, 100, 100, 255));
        MakePlatform("Platform3", new Vector3(  8f,  2.5f, 0), new Vector2( 3f, 0.5f), new Color32(100, 100, 100, 255));
        MakePlatform("WallLeft",  new Vector3(-10f,  1f,   0), new Vector2( 1f, 9f  ), new Color32( 90,  90, 110, 255));
        MakePlatform("WallRight", new Vector3( 10f,  1f,   0), new Vector2( 1f, 9f  ), new Color32( 90,  90, 110, 255));

        // All geometry on Ground layer
        foreach (var name in new[] { "Ground", "Platform1", "Platform2", "Platform3", "WallLeft", "WallRight" })
        {
            var go = GameObject.Find(name);
            if (go != null) go.layer = groundLayer;
        }

        // ── Player ──────────────────────────────────────────────────────
        GameObject player = MakePlayer(new Vector3(0f, -1.5f, 0f), playerData);

        // ── Camera (Cinemachine) ────────────────────────────────────────
        SetupCamera(player.transform);

        // ── Finalise ────────────────────────────────────────────────────
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Selection.activeGameObject = player;

        Debug.Log("[SceneGenerator] Scene ready!\n" +
                  "Controls: WASD/Arrows = Move | Space = Jump | Left Shift = Dash | Left Ctrl = Crouch | Z = Grab\n" +
                  "Press Play to test.");
    }

    // ────────────────────────────────────────────────────────────────────
    //  PlayerData
    // ────────────────────────────────────────────────────────────────────
static PlayerData GetOrCreatePlayerData(int groundLayer)
    {
        const string path = "Assets/Data/PlayerData.asset";

        if (!AssetDatabase.IsValidFolder("Assets/Data"))
            AssetDatabase.CreateFolder("Assets", "Data");

        PlayerData data = AssetDatabase.LoadAssetAtPath<PlayerData>(path);
        if (data != null)
        {
            data.whatIsGround      = 1 << groundLayer;
            data.groundCheckRadius = 0.15f;
            EditorUtility.SetDirty(data);
            return data;
        }

        data = ScriptableObject.CreateInstance<PlayerData>();
        data.whatIsGround      = 1 << groundLayer;
        data.groundCheckRadius = 0.15f;
        AssetDatabase.CreateAsset(data, path);
        AssetDatabase.SaveAssets();
        return data;
    }

    // ────────────────────────────────────────────────────────────────────
    //  Sprite helper — generates a solid-colour 4×4 sprite at runtime
    // ────────────────────────────────────────────────────────────────────
    static Sprite MakeSprite(Color32 color)
    {
        var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        var pixels = new Color32[16];
        for (int i = 0; i < 16; i++) pixels[i] = color;
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
    }

    // ────────────────────────────────────────────────────────────────────
    //  Platform factory
    // ────────────────────────────────────────────────────────────────────
    static void MakePlatform(string name, Vector3 pos, Vector2 scale, Color32 color)
    {
        var go = new GameObject(name);
        go.transform.position   = pos;
        go.transform.localScale = new Vector3(scale.x, scale.y, 1f);

        var sr    = go.AddComponent<SpriteRenderer>();
        sr.sprite = MakeSprite(color);

        go.AddComponent<BoxCollider2D>();
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
    }

    // ────────────────────────────────────────────────────────────────────
    //  Player factory
    // ────────────────────────────────────────────────────────────────────
    static GameObject MakePlayer(Vector3 pos, PlayerData playerData)
    {
        var player = new GameObject("Player");
        player.transform.position   = pos;
        player.transform.localScale = new Vector3(0.75f, 1.5f, 1f);

        // ── Visual (child object so squash-stretch never touches the collider) ──
        var spriteObj = new GameObject("SpriteObject");
        spriteObj.transform.SetParent(player.transform);
        spriteObj.transform.localPosition = Vector3.zero;
        spriteObj.transform.localScale    = Vector3.one;
        var sr    = spriteObj.AddComponent<SpriteRenderer>();
        sr.sprite = MakeSprite(new Color32(76, 153, 255, 255));   // light blue
        sr.sortingOrder = 1;
        spriteObj.AddComponent<PlayerSprite>();

        // ── Physics ─────────────────────────────────────────────────────
        var rb = player.AddComponent<Rigidbody2D>();
        rb.constraints            = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.gravityScale           = 3f;
        rb.linearDamping          = 0f;
        rb.angularDamping         = 0f;

        var col = player.AddComponent<CapsuleCollider2D>();
        col.size   = new Vector2(0.7f, 0.95f);
        col.offset = Vector2.zero;

        // ── Check transforms ─────────────────────────────────────────────
        Transform groundCheck  = MakeChild(player, "GroundCheck",  new Vector3(0f, -0.50f, 0f));
        Transform wallCheck    = MakeChild(player, "WallCheck",    new Vector3(0f,  0.00f, 0f));
        Transform ledgeCheck   = MakeChild(player, "LedgeCheck",   new Vector3(0f,  0.40f, 0f));
        Transform ceilingCheck = MakeChild(player, "CeilingCheck", new Vector3(0f,  0.50f, 0f));

        // ── PlayerInputHandler ───────────────────────────────────────────
        var inputHandler = player.AddComponent<PlayerInputHandler>();
        var inputAsset   = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
                               "Assets/Input/PlayerInputActions.inputactions");
        if (inputAsset != null)
        {
            var so = new SerializedObject(inputHandler);
            so.FindProperty("inputActionsAsset").objectReferenceValue = inputAsset;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        else
        {
            Debug.LogWarning("[SceneGenerator] InputActionAsset not found — assign it manually on PlayerInputHandler.");
        }

        // ── Player component ─────────────────────────────────────────────
        var playerComp = player.AddComponent<Player>();
        var soPlayer   = new SerializedObject(playerComp);
        soPlayer.FindProperty("playerData").objectReferenceValue    = playerData;
        soPlayer.FindProperty("groundCheck").objectReferenceValue   = groundCheck;
        soPlayer.FindProperty("wallCheck").objectReferenceValue     = wallCheck;
        soPlayer.FindProperty("ledgeCheck").objectReferenceValue    = ledgeCheck;
        soPlayer.FindProperty("ceilingCheck").objectReferenceValue  = ceilingCheck;
        soPlayer.ApplyModifiedPropertiesWithoutUndo();

        // ── Visual effects ───────────────────────────────────────────────
        var squash  = player.AddComponent<PlayerSquashStretch>();
        var soSquash = new SerializedObject(squash);
        soSquash.FindProperty("spriteRoot").objectReferenceValue = spriteObj.transform;
        soSquash.ApplyModifiedPropertiesWithoutUndo();

        player.AddComponent<PlayerStateDisplay>();

        Undo.RegisterCreatedObjectUndo(player, "Create Player");
        return player;
    }

    static Transform MakeChild(GameObject parent, string name, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        go.transform.localPosition = localPos;
        go.transform.localScale    = Vector3.one;
        return go.transform;
    }

    // ────────────────────────────────────────────────────────────────────
    //  Cinemachine 2D follow camera
    // ────────────────────────────────────────────────────────────────────
    static void SetupCamera(Transform followTarget)
    {
        // Main Camera — add CinemachineBrain, set orthographic
        var mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.orthographic     = true;
            mainCam.orthographicSize = 7f;
            mainCam.transform.position = new Vector3(0f, 0f, -10f);

            if (mainCam.GetComponent<CinemachineBrain>() == null)
                mainCam.gameObject.AddComponent<CinemachineBrain>();
        }

        // Virtual camera
        var vcamGO = new GameObject("Cinemachine Camera");
        var vcam   = vcamGO.AddComponent<CinemachineCamera>();
        vcam.Follow = followTarget;

        // Orthographic lens
        var lens = vcam.Lens;
        lens.ModeOverride      = LensSettings.OverrideModes.Orthographic;
        lens.OrthographicSize  = 7f;
        vcam.Lens = lens;

        // Position composer — keeps player framed in the centre
        var composer = vcamGO.AddComponent<CinemachinePositionComposer>();
        composer.CameraDistance = 10f;

        Undo.RegisterCreatedObjectUndo(vcamGO, "Create Cinemachine Camera");
    }

    // ────────────────────────────────────────────────────────────────────
    //  Clear previous test objects (keeps Main Camera & Global Light 2D)
    // ────────────────────────────────────────────────────────────────────
    static void ClearTestObjects()
    {
        var keep = new System.Collections.Generic.HashSet<string> { "Main Camera", "Global Light 2D" };
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.transform.parent == null && !keep.Contains(go.name))
                Undo.DestroyObjectImmediate(go);
        }
    }
}
