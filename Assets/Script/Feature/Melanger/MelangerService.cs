using UnityEngine;

namespace MyChocolate
{
    public sealed class MelangerService
    {
        private readonly RecipeService _recipeService;

        public MelangerViewModel ViewModel { get; }

        public MelangerService(MelangerViewModel viewModel, RecipeService recipeService)
        {
            ViewModel = viewModel;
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
    }
}
