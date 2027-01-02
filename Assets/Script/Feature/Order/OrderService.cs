using System.Collections.Generic;
using UnityEngine;

namespace MyChocolate
{
    // 손님의 주문을 받고, 만든 초콜릿이 주문과 맞는지에 따라 보상을 정하는 흐름을 관리한다.
    public sealed class OrderService
    {
        // 주문을 다시 물으면 손님의 만족도가 떨어져 덜 받는 재화.
        private const int AskPenalty = 5;

        private readonly ChocolateService _chocolateService;
        private readonly RecipeService _recipeService;

        public OrderViewModel ViewModel { get; }

        public OrderService(OrderViewModel viewModel, ChocolateService chocolateService, RecipeService recipeService)
        {
            ViewModel = viewModel;
            _chocolateService = chocolateService;
            _recipeService = recipeService;
        }

        /// <summary>OrderData에 적힌 순서대로, 해금한 레시피의 다음 주문을 가져온다. 마지막 주문 다음에는 처음으로 돌아간다.</summary>
        public void CallNextOrder()
        {
            List<OrderData> orders = GetUnlockedOrders();
            if (orders.Count == 0)
            {
                Debug.LogError("[OrderService] 오늘 받을 수 있는 주문이 없습니다. 주문 데이터와 레시피를 해금하는 날을 확인하세요.");
                return;
            }

            int next = (orders.IndexOf(ViewModel.Order) + 1) % orders.Count;
            ViewModel.ChangeOrder(orders[next]);
        }

        private List<OrderData> GetUnlockedOrders()
        {
            List<OrderData> orders = new List<OrderData>();
            foreach (OrderData order in GameDataManager.Instance.GetAllData<OrderData>())
            {
                if (_recipeService.IsUnlocked(order.ChocolateId))
                {
                    orders.Add(order);
                }
            }

            return orders;
        }

        /// <summary>손님에게 다시 물어 더 정확한 설명을 듣는다. 그 대신 보상이 줄어든다. 주문마다 한 번만 물을 수 있다.</summary>
        public bool AskOrder()
        {
            return ViewModel.AskOrder();
        }

        /// <summary>손님의 주문을 수락한다. 이미 수락한 주문이면 false를 반환한다.</summary>
        public bool AcceptOrder()
        {
            return ViewModel.AcceptOrder();
        }

        /// <summary>만든 초콜릿을 손님에게 건네고 보상을 받는다. 건넬 초콜릿이 없으면 false를 반환한다.</summary>
        public bool ServeChocolate()
        {
            if (ViewModel.State != OrderState.Accepted)
            {
                return false;
            }

            string chocolateId = _chocolateService.GetLastChocolateId();
            if (chocolateId == null)
            {
                return false;
            }

            OrderData order = ViewModel.Order;
            bool isSatisfied = chocolateId == order.ChocolateId;
            int reward = isSatisfied ? order.Reward : order.FailReward;
            if (ViewModel.IsAsked)
            {
                reward = Mathf.Max(0, reward - AskPenalty);
            }

            if (!TradeManager.Instance.SellChocolate(reward))
            {
                return false;
            }

            return ViewModel.FinishOrder(isSatisfied, reward);
        }
    }
}
