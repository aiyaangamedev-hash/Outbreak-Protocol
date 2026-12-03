using UnityEngine;

public class Detection : MonoBehaviour
{
    [SerializeField] private float fovRange = 6f;
    [SerializeField] private float fovAngle = 90f;       // full cone width
    [SerializeField] private float loseSightDelay = 0.5f;
    [SerializeField] private LayerMask obstacleMask;     // walls only

    private Zombie zombie;
    private Player player;
    private float lastSeen = -999f;

    private void Awake() => zombie = GetComponentInParent<Zombie>();
    private void Start() => player = FindFirstObjectByType<Player>();

    private void Update()
    {
        if (player == null) return;

        if (IsTargetInsideFOV(player.transform))
        {
            lastSeen = Time.time;
            zombie.player = player;
            zombie.playerTarget = true;
        }
        else if (zombie.playerTarget && Time.time - lastSeen > loseSightDelay)
        {
            zombie.playerTarget = false;
        }
    }

    public bool IsTargetInsideFOV(Transform target)
    {
        Vector2 origin = zombie.transform.position;
        Vector2 toTarget = (Vector2)target.position - origin;
        float distance = toTarget.magnitude;

        if (distance > fovRange) return false;
        if (Vector2.Angle(zombie.rotator.Facing, toTarget) > fovAngle * 0.5f) return false;

        return Physics2D.Raycast(origin, toTarget.normalized, distance, obstacleMask).collider == null;
    }
}