using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 멜란저 안의 내용물 한 겹. Animator에는 GrindStage와 같은 이름의 상태가 있다.
    public sealed class MelangerLayer : MonoBehaviour
    {
        [SerializeField] private Animator Animator_Layer;
        [SerializeField] private Image Image_Layer;

        /// <summary>갈린 단계의 모습을 표시한다. time은 롤러와 맞출 0~1 사이의 재생 위치다.</summary>
        public void Show(GrindStage stage, float time, float speed)
        {
            Image_Layer.enabled = true;
            Animator_Layer.Play(stage.ToString(), 0, time);
            Animator_Layer.Update(0f);
            Animator_Layer.speed = speed;
        }

        public void Hide()
        {
            Image_Layer.enabled = false;
            Animator_Layer.speed = 0f;
        }
    }
}
