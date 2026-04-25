using UnityEngine;

public struct AttackRequest
{
    public Vector3 origin;
    public Vector3 forward;
    public float damage;
    public float radius;
    public float angle;
    public float duration;
    public LayerMask targetLayer;
}
