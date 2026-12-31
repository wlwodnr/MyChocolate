using Cysharp.Threading.Tasks;
using UnityEngine;

namespace MyChocolate
{
    // 손님을 맞는 계산대의 조작 화면.
    public sealed class ShopView : UIBase
    {
        [SerializeField] private UIButton Button_Workshop;

        private void OnEnable()
        {
            Button_Workshop.BindOnClickButtonEvent(OnClickWorkshop);
        }

        private void OnDisable()
        {
            Button_Workshop.UnBindOnClickButtonEvent(OnClickWorkshop);
        }

        private void OnClickWorkshop()
        {
            UIManager.Instance.MoveToWorkshop().Forget();
        }
    }
}
