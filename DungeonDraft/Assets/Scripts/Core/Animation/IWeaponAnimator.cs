using UnityEngine;

public interface IWeaponAnimator
{
    void SetMovement(Vector2 input);
    void SetAim(Vector2 aimDir);
    void TriggerAttackPrimary();
    void TriggerAttackSecondary();
    void TriggerDash();
    void PlayIdle();
}
