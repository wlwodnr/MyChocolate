using UnityEngine;

namespace MyChocolate
{
    public sealed class MelangerService
    {
        private readonly MoneyService _moneyService;
        private readonly RecipeService _recipeService;

        public MelangerViewModel ViewModel { get; }

        public MelangerService(MelangerViewModel viewModel, MoneyService moneyService, RecipeService recipeService)
        {
            ViewModel = viewModel;
            _moneyService = moneyService;
            _recipeService = recipeService;
        }

        /// <summary>재료 하나를 멜란저에 기록하고 바로 가동한다. 같은 재료를 다시 넣으면 양이 늘어난다.</summary>
        public void AddIngredient(string ingredientId)
        {
            IngredientData data = GameDataManager.Instance.GetData<IngredientData>(ingredientId);
            if (data == null)
            {
                Debug.LogError($"[MelangerService] 재료 데이터를 확인하세요: {ingredientId}");
                return;
            }

            ViewModel.AddIngredient(data.Id, data.GrindTime);
            ViewModel.ChangeState(MelangerState.Running);
        }

        /// <summary>가동 중에만 재료를 간다. 매 프레임 호출한다.</summary>
        public void Grind(float deltaTime)
        {
            if (ViewModel.State != MelangerState.Running)
            {
                return;
            }

            ViewModel.GrindIngredients(deltaTime);
        }

        /// <summary>완성된 내용물을 모두 퍼내고 멈춘다. 아직 덜 갈렸거나 비어 있으면 false를 반환한다.</summary>
        public bool PourChocolate()
        {
            if (!ViewModel.PourChocolate())
            {
                return false;
            }

            ViewModel.ChangeState(MelangerState.Ready);
            return true;
        }

        /// <summary>해금한 레시피에 들어가 오늘 작업실에 놓이는 재료인지 확인한다.</summary>
        public bool IsUnlockedIngredient(string ingredientId)
        {
            return _recipeService.IsUnlockedIngredient(ingredientId);
        }

        /// <summary>재료를 살 수 있는지 확인한다. 해금하지 않은 재료는 살 수 없다. 사고 나서 초콜릿 하나를 완성할 재화가 남지 않으면 살 수 없다.</summary>
        public bool CanBuyIngredient(IngredientData data)
        {
            if (!IsUnlockedIngredient(data.Id) || !_moneyService.CanSpendMoney(data.Price))
            {
                return false;
            }

            // 넣은 재료는 되돌릴 수 없으므로, 모자란 개수를 가장 싼 재료로 채울 재화는 남겨 둔다.
            int lackAmount = ChocolateService.MinIngredientAmount - ViewModel.TotalAmount - 1;
            if (lackAmount <= 0)
            {
                return true;
            }

            return _moneyService.CanSpendMoney(data.Price + lackAmount * GetCheapestPrice());
        }

        /// <summary>재료 하나의 값을 치른다. 살 수 없으면 false를 반환한다.</summary>
        public bool BuyIngredient(IngredientData data)
        {
            return CanBuyIngredient(data) && _moneyService.SpendMoney(data.Price);
        }

        private int GetCheapestPrice()
        {
            int cheapest = int.MaxValue;
            foreach (IngredientData data in GameDataManager.Instance.GetAllData<IngredientData>())
            {
                // 가격이 없거나 해금하지 않은 재료는 작업실에서 팔지 않는다.
                if (data.Price > 0 && data.Price < cheapest && IsUnlockedIngredient(data.Id))
                {
                    cheapest = data.Price;
                }
            }

            return cheapest;
        }
    }
}
