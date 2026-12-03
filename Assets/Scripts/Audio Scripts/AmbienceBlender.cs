using UnityEngine;

public class AmbienceBlender : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public string name = "Layer";
        public AudioSource source;
        public AnimationCurve volumeByProgress = AnimationCurve.Linear(0, 0, 1, 1);
        [Range(0f, 1f)] public float maxVolume = 1f;
    }

    [Header("Path Waypoints (Rural -> Middle -> Industrial)")]
    public Transform player;
    public Transform pathStart;    // Left side: Rural village start
    public Transform middlePoint;  // Center: Stone building / base of tower (Progress = 0.5)
    public Transform pathEnd;      // Top: High up the Industrial tower (Progress = 1.0)

    [Header("Audio Layers")]
    public Layer[] layers;
    public float smoothing = 4f;

    [Header("Debug Preview (Read-Only)")]
    [Range(0f, 1f)] public float currentProgress;

    private void Start()
    {
        foreach (var l in layers)
        {
            if (l.source == null) continue;
            l.source.loop = true;
            l.source.volume = 0f;
            l.source.Play();
        }
    }

    private void Update()
    {
        if (player == null || pathStart == null || pathEnd == null) return;

        currentProgress = CalculatePathProgress(player.position);

        float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        foreach (var l in layers)
        {
            if (l.source == null) continue;
            float target = Mathf.Clamp01(l.volumeByProgress.Evaluate(currentProgress)) * l.maxVolume;
            l.source.volume = Mathf.Lerp(l.source.volume, target, k);
        }
    }

    private float CalculatePathProgress(Vector3 pos)
    {
        // If no middlePoint is assigned, fall back to a single segment
        if (middlePoint == null)
        {
            return ProjectOntoSegment(pos, pathStart.position, pathEnd.position);
        }

        // Two-segment path: Start -> Middle (0.0 to 0.5), Middle -> End (0.5 to 1.0)
        float distToMiddle = Vector3.Distance(pos, middlePoint.position);
        float distSeg1 = PointToSegmentDistance(pos, pathStart.position, middlePoint.position);
        float distSeg2 = PointToSegmentDistance(pos, middlePoint.position, pathEnd.position);

        if (distSeg1 <= distSeg2)
        {
            float t1 = ProjectOntoSegment(pos, pathStart.position, middlePoint.position);
            return t1 * 0.5f;
        }
        else
        {
            float t2 = ProjectOntoSegment(pos, middlePoint.position, pathEnd.position);
            return 0.5f + (t2 * 0.5f);
        }
    }

    private float ProjectOntoSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float sqrLen = ab.sqrMagnitude;
        if (sqrLen < 0.0001f) return 0f;
        return Mathf.Clamp01(Vector3.Dot(p - a, ab) / sqrLen);
    }

    private float PointToSegmentDistance(Vector3 p, Vector3 a, Vector3 b)
    {
        float t = ProjectOntoSegment(p, a, b);
        Vector3 closest = a + (b - a) * t;
        return Vector3.Distance(p, closest);
    }

    [ContextMenu("Auto-Setup 3-Stage Curves (Rural -> Middle -> Industrial)")]
    public void SetupThreeStageCurves()
    {
        if (layers == null || layers.Length < 3)
        {
            Debug.LogWarning("Assign 3 layers first: [0] Rural, [1] Middle Transition, [2] Industrial.");
            return;
        }

        // Layer 0 (Rural): Full at 0.0, fades out by 0.5
        layers[0].name = "Rural Ambience";
        layers[0].volumeByProgress = new AnimationCurve(
            new Keyframe(0.0f, 1f),
            new Keyframe(0.25f, 0.8f),
            new Keyframe(0.5f, 0f),
            new Keyframe(1.0f, 0f)
        );

        // Layer 1 (Middle / Outskirts Transition): Fades in around 0.25, peaks at 0.5, fades out by 0.75
        layers[1].name = "Middle Transition Ambience";
        layers[1].volumeByProgress = new AnimationCurve(
            new Keyframe(0.0f, 0f),
            new Keyframe(0.25f, 0.4f),
            new Keyframe(0.5f, 1f),
            new Keyframe(0.75f, 0.4f),
            new Keyframe(1.0f, 0f)
        );

        // Layer 2 (Industrial Tower): Silent until 0.5, fades in as you climb to 1.0
        layers[2].name = "Industrial Ambience";
        layers[2].volumeByProgress = new AnimationCurve(
            new Keyframe(0.0f, 0f),
            new Keyframe(0.5f, 0f),
            new Keyframe(0.75f, 0.8f),
            new Keyframe(1.0f, 1f)
        );

        Debug.Log("3-Stage Ambience Curves configured!");
    }

    private void OnDrawGizmosSelected()
    {
        if (pathStart == null || pathEnd == null) return;

        Gizmos.color = Color.green;
        if (middlePoint != null)
        {
            Gizmos.DrawLine(pathStart.position, middlePoint.position);
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(middlePoint.position, 0.6f);
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(middlePoint.position, pathEnd.position);
        }
        else
        {
            Gizmos.DrawLine(pathStart.position, pathEnd.position);
        }
    }
}