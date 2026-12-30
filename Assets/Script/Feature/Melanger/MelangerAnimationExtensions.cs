using UnityEngine;

namespace MyChocolate
{
    public static class MelangerAnimationExtensions
    {
        /// <summary>일시 정지 중에는 현재 프레임을 보존하고 준비 상태에서만 처음으로 되돌린다.</summary>
        public static void SetGrindingMotion(this Animator animator, MelangerState state, float speed)
        {
            if (state == MelangerState.Ready)
            {
                animator.Play("Turn", 0, 0f);
                animator.Update(0f);
            }

            animator.speed = state == MelangerState.Running ? speed : 0f;
        }
    }
}
