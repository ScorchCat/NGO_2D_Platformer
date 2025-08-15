using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;

namespace ScorchSoft
{
    public class PlayerAnimationController : MonoBehaviour
    {
        PlayerControllerNetwork playerController;
        Animator animator;

        // ANIMATION PARAMETERS
        int isRunning;
        int isJumping;
        int isCrouching;
        int isAirborn;
        int isGrounded;

        private void Awake()
        {
            playerController = GetComponent<PlayerControllerNetwork>();
            animator = GetComponentInChildren<Animator>();

            isRunning = Animator.StringToHash("IsRunning");
            isJumping = Animator.StringToHash("IsJumping");
            isCrouching = Animator.StringToHash("IsCrouching");
            isAirborn = Animator.StringToHash("IsAirborn");
            isGrounded = Animator.StringToHash("IsGrounded");
        }

        public void UpdateAnimatorMovementParameters()
        {
            animator.SetBool(isRunning, playerController.isMovingHorizontally.Value);
            animator.SetBool(isJumping, playerController.isJumping.Value);
            animator.SetBool(isAirborn, playerController.isAirborn.Value);
            animator.SetBool(isGrounded, playerController.isGrounded.Value);
        }
    }
}
