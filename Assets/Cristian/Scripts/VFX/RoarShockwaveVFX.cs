using UnityEngine;

/// <summary>
/// Expanding ground shockwave ring VFX spawned by PlayerRoar.
/// Builds a smooth procedural annulus mesh so it works cleanly in URP without external mesh assets.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RoarShockwaveVFX : MonoBehaviour
{
    [Header("Dimensiones")]
    [SerializeField] private float _startRadius = 0.4f;
    [SerializeField] private float _targetRadius = 6f;
    [SerializeField, Range(0.05f, 0.9f)] private float _ringThicknessRatio = 0.22f;
    [SerializeField, Range(16, 96)] private int _segments = 48;

    [Header("Animacion")]
    [SerializeField] private float _duration = 0.55f;
    [SerializeField] private Color _waveColor = new Color(1f, 0.78f, 0.25f, 0.95f);
    [SerializeField] private float _emissionMultiplier = 2.5f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private MeshFilter _meshFilter;
    private MeshRenderer _meshRenderer;
    private MaterialPropertyBlock _mpb;
    private Mesh _ringMesh;

    private float _elapsed;
    private bool _initialized;

    private void Awake()
    {
        _meshFilter = GetComponent<MeshFilter>();
        _meshRenderer = GetComponent<MeshRenderer>();
        _mpb = new MaterialPropertyBlock();

        BuildRingMesh();
    }

    private void Start()
    {
        if (!_initialized)
        {
            Initialize(_targetRadius, _duration);
        }
    }

    /// <summary>Configures the shockwave radius and duration and starts the expansion.</summary>
    public void Initialize(float targetRadius, float duration = -1f)
    {
        _targetRadius = Mathf.Max(0.5f, targetRadius);
        if (duration > 0f)
        {
            _duration = duration;
        }

        _elapsed = 0f;
        _initialized = true;

        ApplyVisualState(0f);

        ParticleSystem ps = GetComponentInChildren<ParticleSystem>();
        if (ps != null)
        {
            var shape = ps.shape;
            shape.radius = Mathf.Max(0.3f, _startRadius);
            ps.Play(true);
        }
    }

    private void Update()
    {
        if (!_initialized)
        {
            return;
        }

        _elapsed += Time.deltaTime;
        float t = _duration > 0f ? Mathf.Clamp01(_elapsed / _duration) : 1f;
        ApplyVisualState(t);

        if (_elapsed >= _duration)
        {
            Destroy(gameObject);
        }
    }

    private void ApplyVisualState(float t)
    {
        // Fast punchy ease-out expansion so the wave clearly reaches the full stun radius.
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        float currentRadius = Mathf.Lerp(_startRadius, _targetRadius, eased);
        transform.localScale = new Vector3(currentRadius, 1f, currentRadius);

        // Smooth fade out in the second half of the wave.
        float alpha = Mathf.Clamp01(1f - Mathf.Pow(t, 1.6f));
        Color c = new Color(_waveColor.r, _waveColor.g, _waveColor.b, _waveColor.a * alpha);
        Color hdr = new Color(
            _waveColor.r * _emissionMultiplier * alpha,
            _waveColor.g * _emissionMultiplier * alpha,
            _waveColor.b * _emissionMultiplier * alpha,
            alpha);

        _meshRenderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(BaseColorId, c);
        _mpb.SetColor(ColorId, c);
        _mpb.SetColor(EmissionColorId, hdr);
        _meshRenderer.SetPropertyBlock(_mpb);
    }

    private void BuildRingMesh()
    {
        int segs = Mathf.Max(16, _segments);
        float outerR = 1f;
        float innerR = Mathf.Clamp(1f - _ringThicknessRatio, 0.1f, 0.95f);

        Vector3[] vertices = new Vector3[(segs + 1) * 2];
        Vector2[] uvs = new Vector2[(segs + 1) * 2];
        Color[] colors = new Color[(segs + 1) * 2];
        int[] triangles = new int[segs * 6];

        for (int i = 0; i <= segs; i++)
        {
            float angle = (i / (float)segs) * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            int vInner = i * 2;
            int vOuter = vInner + 1;

            vertices[vInner] = new Vector3(cos * innerR, 0f, sin * innerR);
            vertices[vOuter] = new Vector3(cos * outerR, 0f, sin * outerR);

            float u = i / (float)segs;
            uvs[vInner] = new Vector2(u, 0f);
            uvs[vOuter] = new Vector2(u, 1f);

            // Soft inner tail, bright sharp outer leading edge.
            colors[vInner] = new Color(1f, 1f, 1f, 0.05f);
            colors[vOuter] = new Color(1f, 1f, 1f, 1f);

            if (i < segs)
            {
                int tri = i * 6;
                int nextInner = (i + 1) * 2;
                int nextOuter = nextInner + 1;

                triangles[tri + 0] = vInner;
                triangles[tri + 1] = nextOuter;
                triangles[tri + 2] = vOuter;

                triangles[tri + 3] = vInner;
                triangles[tri + 4] = nextInner;
                triangles[tri + 5] = nextOuter;
            }
        }

        _ringMesh = new Mesh { name = "RoarShockwaveRing" };
        _ringMesh.vertices = vertices;
        _ringMesh.uv = uvs;
        _ringMesh.colors = colors;
        _ringMesh.triangles = triangles;
        _ringMesh.RecalculateNormals();
        _ringMesh.RecalculateBounds();

        _meshFilter.sharedMesh = _ringMesh;
    }

    private void OnDestroy()
    {
        if (_ringMesh != null)
        {
            Destroy(_ringMesh);
        }
    }
}
