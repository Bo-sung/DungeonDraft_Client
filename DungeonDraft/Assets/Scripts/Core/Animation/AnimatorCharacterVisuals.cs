using UnityEngine;

public class AnimatorCharacterVisuals : MonoBehaviour, ICharacterAnimator, IWeaponAnimator
{
    private Animator animator;

    [SerializeField] private float tiltAmount = 10f;
    [SerializeField] private float tiltSpeed = 8f;

    private void Awake()
    {
        TryGetComponent<Animator>(out animator);
    }

    public void SetMovement(Vector2 input)
    {
        animator?.SetFloat(AnimatorParam.Speed, input.magnitude);
        if (input != Vector2.zero)
        {
            Vector3 localDir = transform.InverseTransformDirection(new Vector3(input.x, 0f, input.y));
            animator?.SetFloat(AnimatorParam.MoveX, localDir.x);
            animator?.SetFloat(AnimatorParam.MoveZ, localDir.z);
        }

        UpdateTilt(input);
    }

    public void SetAim(Vector2 aimDir)
    {
        if (aimDir != Vector2.zero)
        {
            Vector3 lookDir = new Vector3(aimDir.x, 0f, aimDir.y);
            Quaternion yRotation = Quaternion.LookRotation(lookDir, Vector3.up);
            Quaternion currentTilt = Quaternion.Euler(
                transform.eulerAngles.x, 0f, transform.eulerAngles.z);
            transform.rotation = yRotation * currentTilt;
        }
    }

    public void TriggerAttackPrimary()
    {
        animator?.SetTrigger(AnimatorParam.AttackPrimary);
    }

    public void TriggerAttackSecondary()
    {
        animator?.SetTrigger(AnimatorParam.AttackSecondary);
    }

    public void TriggerDash()
    {
        animator?.SetTrigger(AnimatorParam.Dash);
    }

    public void TriggerHit()
    {
        animator?.SetTrigger(AnimatorParam.Hit);
    }

    public void TriggerDeath()
    {
        animator?.SetTrigger(AnimatorParam.Die);
    }

    public void PlayIdle()
    {
        // Character idle handled by Animator state machine, not needed here
    }

    private void UpdateTilt(Vector2 moveInput)
    {
        Vector3 worldMoveDir = new Vector3(moveInput.x, 0f, moveInput.y);
        Vector3 localMoveDir = transform.InverseTransformDirection(worldMoveDir);

        float tiltX = localMoveDir.z * tiltAmount;
        float tiltZ = -localMoveDir.x * tiltAmount;

        Quaternion yRotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        Quaternion tilt = Quaternion.Euler(tiltX, 0f, tiltZ);

        transform.rotation = Quaternion.Lerp(
            transform.rotation, yRotation * tilt, Time.deltaTime * tiltSpeed);
    }
}
