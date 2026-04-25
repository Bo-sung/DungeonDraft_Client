using UnityEngine;

public interface ICharacterAnimator
{
    void SetMovement(Vector2 input);
    void SetAim(Vector2 aimDir);
    void TriggerHit();
    void TriggerDeath();
}
