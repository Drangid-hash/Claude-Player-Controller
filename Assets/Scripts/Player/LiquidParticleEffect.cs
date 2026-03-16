using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
public class LiquidParticleEffect : MonoBehaviour
{
    [Header("Emitter Position")]
    [SerializeField] private float emitterOffsetX = 0f;
    [SerializeField] private float emitterOffsetY = 0f;

    [Header("Emission")]
    [SerializeField] private float emissionRate = 12f;
    [SerializeField] private int   burstCount   = 30;

    [Header("Particle Size")]
    [SerializeField] private float startSizeMin = 0.24f;
    [SerializeField] private float startSizeMax = 0.54f;

    [Header("Speed & Lifetime")]
    [SerializeField] private float startSpeedMin = 4.5f;
    [SerializeField] private float startSpeedMax = 10.5f;
    [SerializeField] private float lifetimeMin   = 1.2f;
    [SerializeField] private float lifetimeMax   = 2.5f;

    [Header("Physics")]
    [SerializeField] private float gravityModifier = 1f;
    [SerializeField] private float bounciness      = 0.1f;
    [SerializeField] private float dampen          = 0.4f;

    [Header("Shape")]
    [SerializeField] private float coneAngle  = 45f;
    [SerializeField] private float coneRadius = 0.15f;

    [Header("Appearance")]
    [SerializeField] private Color particleColor = new Color(0.1f, 0.45f, 1f, 1f);
    [SerializeField, Range(0.1f, 20f)] private float edgeSharpness = 3f;

    [Header("Splat (on ground hit)")]
    [SerializeField] private float splatXScale = 2.5f;
    [SerializeField] private float splatYScale = 0.1f;

    private Player        player;
    private ParticleSystem ps;
    private Material      circleMat;
    private bool          isActive;

    private ParticleSystem.Particle[]       particleBuffer;
    private List<ParticleCollisionEvent>    collisionEvents = new List<ParticleCollisionEvent>();

    private void Awake()
    {
        player        = GetComponent<Player>();
        particleBuffer = new ParticleSystem.Particle[120];
        BuildParticleSystem();
    }

    private void OnValidate()
    {
        if (ps != null) ApplySettings();
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void Activate()
    {
        var main = ps.main;
        main.startColor = particleColor;
        isActive = true;
        ps.Play();
    }

    public void Deactivate()
    {
        isActive = false;
        ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
    }

    // ── Collision ─────────────────────────────────────────────────────────────

    private void OnParticleCollision(GameObject other)
    {
        int numEvents    = ps.GetCollisionEvents(other, collisionEvents);
        int numParticles = ps.GetParticles(particleBuffer);

        for (int i = 0; i < numParticles; i++)
        {
            for (int j = 0; j < numEvents; j++)
            {
                if (Vector3.SqrMagnitude(particleBuffer[i].position - collisionEvents[j].intersection) < 0.01f)
                {
                    var p  = particleBuffer[i];
                    var s  = p.startSize3D;
                    p.startSize3D = new Vector3(s.x * splatXScale, s.y * splatYScale, s.z);
                    particleBuffer[i] = p;
                    break;
                }
            }
        }

        ps.SetParticles(particleBuffer, numParticles);
    }

    // ── Setup ─────────────────────────────────────────────────────────────────

    private void BuildParticleSystem()
    {
        var go = new GameObject("LiquidParticles");
        go.transform.SetParent(transform);

        ps = go.AddComponent<ParticleSystem>();
        var rend = go.GetComponent<ParticleSystemRenderer>();

        var main             = ps.main;
        main.loop            = true;
        main.playOnAwake     = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles    = 120;
        main.startSize3D     = true;

        var col          = ps.collision;
        col.enabled      = true;
        col.type         = ParticleSystemCollisionType.World;
        col.mode         = ParticleSystemCollisionMode.Collision2D;
        col.collidesWith = player.Data.whatIsGround;
        col.lifetimeLoss = new ParticleSystem.MinMaxCurve(0f);
        col.radiusScale  = 0.01f;
        col.sendCollisionMessages = true;

        var colorOL     = ps.colorOverLifetime;
        colorOL.enabled = true;
        var grad        = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        colorOL.color = new ParticleSystem.MinMaxGradient(grad);

        var shape       = ps.shape;
        shape.enabled   = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.rotation  = new Vector3(-90f, 0f, 0f);

        circleMat = new Material(Shader.Find("Sprites/Default"));
        UpdateCircleTexture();

        rend.renderMode   = ParticleSystemRenderMode.Billboard;
        rend.sortingOrder = 2;
        rend.material     = circleMat;

        ApplySettings();

        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void UpdateCircleTexture()
    {
        const int size = 64;
        var tex    = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dist  = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
            float t     = Mathf.Clamp01(1f - dist / half);
            float alpha = Mathf.Pow(t, 1f / edgeSharpness);
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }
        tex.Apply();
        circleMat.mainTexture = tex;
    }

    private void ApplySettings()
    {
        ps.transform.localPosition = new Vector3(emitterOffsetX, emitterOffsetY, 0f);
        if (circleMat != null) UpdateCircleTexture();

        var main             = ps.main;
        main.startLifetime   = new ParticleSystem.MinMaxCurve(lifetimeMin, lifetimeMax);
        main.startSpeed      = new ParticleSystem.MinMaxCurve(startSpeedMin, startSpeedMax);
        main.startSizeX      = new ParticleSystem.MinMaxCurve(startSizeMin, startSizeMax);
        main.startSizeY      = new ParticleSystem.MinMaxCurve(startSizeMin, startSizeMax);
        main.startSizeZ      = new ParticleSystem.MinMaxCurve(1f);
        main.gravityModifier = gravityModifier;

        var emission = ps.emission;
        emission.enabled      = true;
        emission.rateOverTime = emissionRate;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape    = ps.shape;
        shape.angle  = coneAngle;
        shape.radius = coneRadius;

        var col    = ps.collision;
        col.bounce = new ParticleSystem.MinMaxCurve(bounciness);
        col.dampen = new ParticleSystem.MinMaxCurve(dampen);
    }
}
