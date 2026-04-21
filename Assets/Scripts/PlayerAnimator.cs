using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerMeleeCombat meleeCombat;
    [SerializeField] private Animator anim;
    
    Vector3 _playerVelocity;

    void Update()
    {
        // Keep the animator in sync with whether we are touching the ground
        anim.SetBool("IsGrounded", playerController.IsGrounded());

        // Get the velocity from the controller but ignore the Y (jumping/falling) 
        // so the running animation only cares about forward/side movement
        _playerVelocity = playerController.GetPlayerVelocity();
        _playerVelocity.y = 0;
        
        anim.SetFloat("Velocity", _playerVelocity.sqrMagnitude);
    }

    void OnEnable()
    {
        playerController.OnJumpEvent += OnJump;
        playerController.OnStateUpdated += StateUpdate;

        // Subscribe to the attack event to trigger the animation
        if (meleeCombat != null)
        {
            meleeCombat.OnAttackPerformed += PlayAttackAnimation;
        }
    }

    void OnDisable()
    {
        playerController.OnJumpEvent -= OnJump;
        playerController.OnStateUpdated -= StateUpdate;

        // Unsubscribe to avoid memory leaks when the object is disabled
        if (meleeCombat != null)
        {
            meleeCombat.OnAttackPerformed -= PlayAttackAnimation;
        }
    }

    // Toggle the Aim Pose layer in the animator based on our current state
    private void StateUpdate(PlayerState newState)
    {
        anim.SetBool("IsAiming", newState == PlayerState.AIM);
    }
    
    private void OnJump()
    {
        // Simple trigger for the jump animation
        anim.SetTrigger("Jump");
    }
    
    public void PlayAttackAnimation()
    {
        Debug.Log("PlayAttackAnimation was called!");
        anim.SetTrigger("Attack");
    }
}