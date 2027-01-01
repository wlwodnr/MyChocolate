using UnityEngine;

namespace MyChocolate
{
    public static class MelangerAnimationExtensions
    {
        /// <summary>가동 중에만 움직이고 준비 상태에서는 처음 프레임으로 되돌린다.</summary>
        public static void SetGrindingMotion(this Animator animator, MelangerState state)
        {
            if (state == MelangerState.Ready)
            {
                animator.Play("Turn", 0, 0f);
                animator.Update(0f);
            }

            animator.speed = state == MelangerState.Running ? 1f : 0f;
        }
    }
}
