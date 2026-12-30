using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PlaytestTrail : MonoBehaviour
{
    [Header("Sampling")]
    [SerializeField] private float sampleInterval = 0.12f;
    [SerializeField] private int maxGhostsPerScene = 250;

    [Header("Ghost Appearance")]
    [SerializeField] private Color ghostColor = new Color(0.1f, 0.85f, 1f, 0.4f);
    [SerializeField] private Color activeScrubColor = new Color(1f, 0.8f, 0.05f, 0.85f);
    [SerializeField] private bool drawWireframeOutline = true;
    [Range(0f, 1f)]
    [SerializeField] private float outlineOpacityBoost = 0.55f;
    [Range(0.2f, 1f)]
    [SerializeField] private float minTrailAlpha = 0.65f;
    [SerializeField] private bool drawCenterLine = true;

    [Header("Timeline Scrubbing")]
    [SerializeField] private bool enableScrubbing = false;
    [Range(0f, 1f)]
    [SerializeField] private float scrubTimeline = 1f;
    [Range(0, 20)]
    [SerializeField] private int onionSkinTrailCount = 3;

    private struct PartSnapshot
    {
        public Mesh Mesh;
        public Vector3 Position;
        public Quaternion Rotation;
        public Vector3 Scale;
        public bool IsBakedCopy;
    }

    private class GhostTick
    {
        public Vector3 RootPosition;
        public float Timestamp;
        public readonly List<PartSnapshot> Parts = new();
    }

    private class SceneTrail
    {
        public readonly List<GhostTick> Ticks = new();

        public void Clear()
        {
            foreach (var tick in Ticks)
            {
                foreach (var p in tick.Parts)
                {
                    if (p.IsBakedCopy && p.Mesh != null)
                        DestroyImmediate(p.Mesh);
                }
            }
            Ticks.Clear();
        }
    }

    private static readonly Dictionary<string, SceneTrail> _trailsByScene = new();
    private SceneTrail _currentTrail;
    private float _timer;
    private float _runElapsed;

    private MeshFilter[] _meshFilters;
    private SkinnedMeshRenderer[] _skinnedRenderers;

    private void Awake()
    {
        _meshFilters = GetComponentsInChildren<MeshFilter>();
        _skinnedRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
    }

    private void OnEnable()
    {
        if (!Application.isPlaying) return;

        string sceneKey = gameObject.scene.path;
        if (!_trailsByScene.TryGetValue(sceneKey, out _currentTrail))
        {
            _currentTrail = new SceneTrail();
            _trailsByScene[sceneKey] = _currentTrail;
        }
        else
        {
            _currentTrail.Clear();
        }

        _runElapsed = 0f;
        _timer = 0f;
        CaptureGhostTick();
    }

    private void Update()
    {
        if (_currentTrail == null) return;

        _runElapsed += Time.deltaTime;
        _timer += Time.deltaTime;

        if (_timer >= sampleInterval)
        {
            _timer = 0f;
            CaptureGhostTick();
        }
    }

    private void CaptureGhostTick()
    {
        if (_currentTrail.Ticks.Count >= maxGhostsPerScene) return;

        var tick = new GhostTick
        {
            RootPosition = transform.position,
            Timestamp = _runElapsed
        };

        foreach (var mf in _meshFilters)
        {
            if (!mf.gameObject.activeInHierarchy || mf.sharedMesh == null) continue;

            tick.Parts.Add(new PartSnapshot
            {
                Mesh = mf.sharedMesh,
                Position = mf.transform.position,
                Rotation = mf.transform.rotation,
                Scale = mf.transform.lossyScale,
                IsBakedCopy = false
            });
        }

        foreach (var smr in _skinnedRenderers)
        {
            if (!smr.gameObject.activeInHierarchy || smr.sharedMesh == null) continue;

            Mesh baked = new Mesh();
            smr.BakeMesh(baked);

            tick.Parts.Add(new PartSnapshot
            {
                Mesh = baked,
                Position = smr.transform.position,
                Rotation = smr.transform.rotation,
                Scale = Vector3.one,
                IsBakedCopy = true
            });
        }

        _currentTrail.Ticks.Add(tick);
    }

    public void ClearSceneTrail()
    {
        string sceneKey = gameObject.scene.path;
        if (_trailsByScene.TryGetValue(sceneKey, out var trail))
        {
            trail.Clear();
            _trailsByScene.Remove(sceneKey);
        }
    }

    public static void ClearAllTrails()
    {
        foreach (var trail in _trailsByScene.Values)
            trail.Clear();

        _trailsByScene.Clear();
    }

    private void OnDrawGizmos()
    {
        if (!_trailsByScene.TryGetValue(gameObject.scene.path, out var trail)) return;
        int total = trail.Ticks.Count;
        if (total == 0) return;

        if (drawCenterLine && total > 1)
        {
            Gizmos.color = new Color(ghostColor.r, ghostColor.g, ghostColor.b, enableScrubbing ? 0.45f : 0.8f);
            for (int i = 1; i < total; i++)
                Gizmos.DrawLine(trail.Ticks[i - 1].RootPosition, trail.Ticks[i].RootPosition);
        }

        if (!enableScrubbing)
        {
            for (int i = 0; i < total; i++)
            {
                float progress = (float)(i + 1) / total;
                Color c = ghostColor;
                c.a = ghostColor.a * Mathf.Lerp(minTrailAlpha, 1f, progress);
                DrawTick(trail.Ticks[i], c);
            }
            return;
        }

        int targetIndex = Mathf.RoundToInt(scrubTimeline * (total - 1));
        int startIndex = Mathf.Max(0, targetIndex - onionSkinTrailCount);

        for (int i = startIndex; i <= targetIndex; i++)
        {
            if (i == targetIndex)
            {
                DrawTick(trail.Ticks[i], activeScrubColor);
            }
            else
            {
                float tailFade = (float)(i - startIndex + 1) / (targetIndex - startIndex + 1);
                Color tailColor = ghostColor;
                tailColor.a = ghostColor.a * Mathf.Lerp(minTrailAlpha, 1f, tailFade);
                DrawTick(trail.Ticks[i], tailColor);
            }
        }
    }

    private void DrawTick(GhostTick tick, Color color)
    {
        foreach (var p in tick.Parts)
        {
            if (p.Mesh == null) continue;

            Gizmos.color = color;
            Gizmos.DrawMesh(p.Mesh, p.Position, p.Rotation, p.Scale);

            if (drawWireframeOutline)
            {
                Color edge = color;
                edge.a = Mathf.Clamp01(color.a + outlineOpacityBoost);
                Gizmos.color = edge;
                Gizmos.DrawWireMesh(p.Mesh, p.Position, p.Rotation, p.Scale);
            }
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(PlaytestTrail))]
public class PlaytestTrailEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8);
        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Clear This Scene's Ghosts", GUILayout.Height(26)))
        {
            ((PlaytestTrail)target).ClearSceneTrail();
            SceneView.RepaintAll();
        }

        if (GUILayout.Button("Clear All Scenes", GUILayout.Height(26)))
        {
            PlaytestTrail.ClearAllTrails();
            SceneView.RepaintAll();
        }

        EditorGUILayout.EndHorizontal();
    }
}
#endif
