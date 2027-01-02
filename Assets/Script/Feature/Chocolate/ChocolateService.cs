using System.Collections.Generic;
using UnityEngine;

namespace MyChocolate
{
    // 멜란저의 완성된 내용물을 초콜릿으로 바꾸고 만든 초콜릿을 관리한다.
    public sealed class ChocolateService
    {
        // 어떤 레시피와도 맞지 않을 때 만들어지는 초콜릿.
        private const string UnknownChocolateId = "Experiment";

        // 초콜릿 하나를 만드는 데 필요한 최소 재료의 개수.
        public const int MinIngredientAmount = 5;

        private readonly MelangerService _melangerService;
        private readonly RecipeService _recipeService;

        public ChocolateViewModel ViewModel { get; }

        public ChocolateService(ChocolateViewModel viewModel, MelangerService melangerService, RecipeService recipeService)
        {
            ViewModel = viewModel;
            _melangerService = melangerService;
            _recipeService = recipeService;
        }

        /// <summary>재료를 최소 개수 이상 넣었는지 여부.</summary>
        public bool HasEnoughIngredients => _melangerService.ViewModel.TotalAmount >= MinIngredientAmount;

        /// <summary>재료가 충분하고 모두 갈려 지금 초콜릿을 만들 수 있는지 여부.</summary>
        public bool CanMakeChocolate => HasEnoughIngredients && _melangerService.ViewModel.IsFinished;

        /// <summary>멜란저의 내용물을 모두 써서 초콜릿 하나를 만든다. 만들 수 없으면 false를 반환한다.</summary>
        public bool MakeChocolate()
        {
            if (!CanMakeChocolate)
            {
                return false;
            }

            // 내용물을 퍼내면 멜란저가 비므로 어떤 초콜릿인지 먼저 정한다.
            string chocolateId = FindChocolateId();
            if (!_melangerService.PourChocolate())
            {
                return false;
            }

            return ViewModel.AddChocolate(chocolateId);
        }

        /// <summary>가장 최근에 만든 초콜릿의 Id를 꺼내지 않고 확인한다. 만든 초콜릿이 없으면 null이다.</summary>
        public string GetLastChocolateId()
        {
            int count = ViewModel.Chocolates.Count;
            return count > 0 ? ViewModel.Chocolates[count - 1] : null;
        }

        /// <summary>가장 최근에 만든 초콜릿을 꺼내 Id를 반환한다. 만든 초콜릿이 없으면 null이다.</summary>
        public string TakeChocolate()
        {
            string chocolateId = GetLastChocolateId();
            ViewModel.RemoveLastChocolate();
            return chocolateId;
        }

        /// <summary>멜란저에 든 재료의 비율과 가장 가까운 레시피의 Id를 반환한다. 아직 해금하지 않은 레시피는 제외한다.</summary>
        public string FindChocolateId()
        {
            string nearestId = UnknownChocolateId;
            float nearestDifference = float.MaxValue;
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>())
            {
                if (data.Recipe.Count == 0 || !_recipeService.IsUnlocked(data))
                {
                    continue;
                }

                float difference = GetDifference(data.Recipe);
                if (difference > data.Tolerance || difference >= nearestDifference)
                {
                    continue;
                }

                nearestId = data.Id;
                nearestDifference = difference;
            }

            return nearestId;
        }

        // 레시피와 겹치지 않는 비율을 구한다. 같으면 0, 겹치는 재료가 없으면 1이다.
        private float GetDifference(List<RecipeIngredientData> recipe)
        {
            float mixTotal = _melangerService.ViewModel.TotalAmount;

            float recipeTotal = 0f;
            foreach (RecipeIngredientData recipeIngredient in recipe)
            {
                recipeTotal += recipeIngredient.Amount;
            }

            if (mixTotal <= 0f || recipeTotal <= 0f)
            {
                return 1f;
            }

            float overlap = 0f;
            foreach (RecipeIngredientData recipeIngredient in recipe)
            {
                MixedIngredient ingredient = _melangerService.ViewModel.GetIngredient(recipeIngredient.IngredientId);
                if (ingredient == null)
                {
                    continue;
                }

                overlap += Mathf.Min(ingredient.Amount / mixTotal, recipeIngredient.Amount / recipeTotal);
            }

            return 1f - overlap;
        }
    }
}
