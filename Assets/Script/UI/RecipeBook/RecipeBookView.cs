using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    // 작업실에서 펼쳐 보는 레시피북. 레시피와 함께 지금 받은 주문도 보여 준다.
    public sealed class RecipeBookView : UIBase
    {
        [SerializeField] private UIButton Button_Close;
        // 책 바깥을 클릭해도 닫히도록 화면 전체를 덮는 투명한 버튼.
        [SerializeField] private UIButton Button_Outside;
        [SerializeField] private List<RecipeRow> List_Recipe;
        [SerializeField] private TextMeshProUGUI Text_Amount;
        [SerializeField] private TextMeshProUGUI Text_Order;

        private OrderViewModel _viewModel;

        /// <summary>메모에 보여 줄 주문과 레시피의 해금 여부를 연결한다. 책을 펼칠 때마다 호출한다.</summary>
        public void Init(OrderViewModel viewModel, RecipeService recipeService)
        {
            _viewModel = viewModel;
            UpdateOrder();
            ShowRecipes(recipeService);
        }

        private void OnEnable()
        {
            Button_Close.BindOnClickButtonEvent(OnClickClose);
            Button_Outside.BindOnClickButtonEvent(OnClickClose);
            if (_viewModel != null)
            {
                UpdateOrder();
            }
        }

        private void OnDisable()
        {
            Button_Close.UnBindOnClickButtonEvent(OnClickClose);
            Button_Outside.UnBindOnClickButtonEvent(OnClickClose);
        }

        private void OnClickClose()
        {
            UIManager.Instance.CloseUI(UIRootType.PopupUI, UIType.RecipeBookView);
        }

        private static int GetUnlockDay(ChocolateData data)
        {
            return data.UnlockDay;
        }

        private void UpdateOrder()
        {
            // 말풍선에서는 두 줄이지만 쪽지에는 한 줄로 적는다.
            Text_Order.text = _viewModel.Text.Replace('\n', ' ');
        }

        // 같은 날 해금되는 레시피는 기존 데이터 순서를 유지한다. 레시피가 없는 실험작은 보여 주지 않는다.
        private void ShowRecipes(RecipeService recipeService)
        {
            Text_Amount.text = $"재료 {ChocolateService.MinIngredientAmount}개 이상";

            int count = 0;
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>().OrderBy(GetUnlockDay))
            {
                if (data.Recipe.Count == 0)
                {
                    continue;
                }

                if (count == List_Recipe.Count)
                {
                    Debug.LogError("[RecipeBookView] 레시피가 줄 수보다 많습니다. 프리팹에 줄을 추가하세요.");
                    return;
                }

                List_Recipe[count].Init(data, recipeService.IsUnlocked(data));
                count++;
            }

            for (int i = count; i < List_Recipe.Count; i++)
            {
                List_Recipe[i].gameObject.SetActive(false);
            }
        }
    }
}
