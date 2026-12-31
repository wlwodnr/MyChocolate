using System.Collections.Generic;
using UnityEngine;

namespace MyChocolate
{
    // 멜란저의 완성된 내용물을 초콜릿으로 바꾸고 만든 초콜릿을 관리한다.
    public sealed class ChocolateService
    {
        // 어떤 레시피와도 맞지 않을 때 만들어지는 초콜릿.
        private const string UnknownChocolateId = "Experiment";

        private readonly MelangerService _melangerService;

        public ChocolateViewModel ViewModel { get; }

        public ChocolateService(ChocolateViewModel viewModel, MelangerService melangerService)
        {
            ViewModel = viewModel;
            _melangerService = melangerService;
        }

        /// <summary>멜란저의 내용물 1로 초콜릿 하나를 만든다. 만들 수 없으면 false를 반환한다.</summary>
        public bool MakeChocolate()
        {
            // 마지막 하나를 퍼내면 멜란저가 비므로 어떤 초콜릿인지 먼저 정한다.
            string chocolateId = FindChocolateId();
            if (!_melangerService.PourChocolate())
                return false;

            return ViewModel.AddChocolate(chocolateId);
        }

        /// <summary>멜란저에 든 재료의 비율과 가장 가까운 레시피의 Id를 반환한다.</summary>
        public string FindChocolateId()
        {
            string nearestId = UnknownChocolateId;
            float nearestDifference = float.MaxValue;
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>())
            {
                if (data.Recipe.Count == 0)
                    continue;

                float difference = GetDifference(data.Recipe);
                if (difference > data.Tolerance || difference >= nearestDifference)
                    continue;

                nearestId = data.Id;
                nearestDifference = difference;
            }

            return nearestId;
        }

        // 레시피와 겹치지 않는 비율을 구한다. 같으면 0, 겹치는 재료가 없으면 1이다.
        private float GetDifference(List<RecipeIngredientData> recipe)
        {
            float mixTotal = 0f;
            foreach (MixedIngredient ingredient in _melangerService.ViewModel.Ingredients)
            {
                mixTotal += ingredient.Amount;
            }

            float recipeTotal = 0f;
            foreach (RecipeIngredientData recipeIngredient in recipe)
            {
                recipeTotal += recipeIngredient.Amount;
            }

            if (mixTotal <= 0f || recipeTotal <= 0f)
                return 1f;

            float overlap = 0f;
            foreach (RecipeIngredientData recipeIngredient in recipe)
            {
                MixedIngredient ingredient = _melangerService.ViewModel.GetIngredient(recipeIngredient.IngredientId);
                if (ingredient == null)
                    continue;

                overlap += Mathf.Min(ingredient.Amount / mixTotal, recipeIngredient.Amount / recipeTotal);
            }

            return 1f - overlap;
        }
    }
}
