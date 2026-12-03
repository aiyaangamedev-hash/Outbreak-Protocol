using UnityEngine;

public class ZombieRotation : MonoBehaviour
{
    public float turnSpeed = 360f;          // degrees per second, lower = slower turn
    public float spriteAngleOffset = 90f;  // -90 if the sprite faces up, 0 if right
    public Vector2 Facing => targetDirection;

    private Vector2 targetDirection = Vector2.up;

    public void SetDirection(Vector2 dir)
    {
        if (dir.sqrMagnitude > 0.001f)
            targetDirection = dir.normalized;
    }

    void Update()
    {
        float targetAngle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg + spriteAngleOffset;
        Quaternion targetRot = Quaternion.Euler(0, 0, targetAngle);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRot, turnSpeed * Time.deltaTime);
    }
}