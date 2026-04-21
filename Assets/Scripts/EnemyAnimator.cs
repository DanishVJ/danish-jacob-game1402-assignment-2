using UnityEngine;
public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    public void SetIdle(bool state) => animator.SetBool("Idle", state);
    public void SetWalk(bool state) => animator.SetBool("Walk", state);
    public void SetChase(bool state) => animator.SetBool("Chase", state);
    public void SetAttack(bool state) => animator.SetBool("Attack", state);
    public void PlayHit() => animator.SetTrigger("Hit");
    public void PlayDie() => animator.SetTrigger("Die");
}