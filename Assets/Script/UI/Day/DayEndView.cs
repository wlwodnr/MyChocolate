using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    // 영업을 마친 뒤 오늘의 결과와 내일 해금되는 레시피를 보여 준다.
    public sealed class DayEndView : UIBase
    {
        [SerializeField] private UIButton Button_NextDay;
        [SerializeField] private TextMeshProUGUI Text_Title;
        [SerializeField] private TextMeshProUGUI Text_Customer;
        [SerializeField] private TextMeshProUGUI Text_Sales;
        [SerializeField] private TextMeshProUGUI Text_Cost;
        [SerializeField] private TextMeshProUGUI Text_Recipe;

        private OrderService _orderService;

        /// <summary>오늘의 결과를 보여 준다. 영업을 마칠 때마다 호출한다.</summary>
        public void Init(DayViewModel viewModel, OrderService orderService, RecipeService recipeService, MoneyService moneyService)
        {
            _orderService = orderService;
            // 지금 재화는 시작 재화에 판매 금액을 더하고 재료비를 뺀 값이다.
            int cost = viewModel.StartMoney + viewModel.SalesMoney - moneyService.ViewModel.Money;
            Text_Title.text = viewModel.Day + "일차 영업 종료";
            Text_Customer.text = viewModel.CustomerCount + "명";
            Text_Sales.text = "+" + viewModel.SalesMoney;
            Text_Cost.text = "-" + cost;
            UpdateRecipe(recipeService.GetNewRecipes(viewModel.Day + 1));
        }

        private void OnEnable()
        {
            Button_NextDay.BindOnClickButtonEvent(OnClickNextDay);
        }

        private void OnDisable()
        {
            Button_NextDay.UnBindOnClickButtonEvent(OnClickNextDay);
        }

        private void OnClickNextDay()
        {
            if (_orderService == null || !_orderService.StartNextDay())
            {
                return;
            }

            UIManager.Instance.CloseUI(UIRootType.PopupUI, UIType.DayEndView);
        }

        private void UpdateRecipe(List<ChocolateData> recipes)
        {
            if (recipes.Count == 0)
            {
                Text_Recipe.text = "새 레시피 없음";
                return;
            }

            // 한 줄을 넘지 않도록 이름은 하나만 적는다.
            string text = "해금! " + recipes[0].Name;
            if (recipes.Count > 1)
            {
                text += $" 외 {recipes.Count - 1}개";
            }
            Text_Recipe.text = text;
        }
    }
}
