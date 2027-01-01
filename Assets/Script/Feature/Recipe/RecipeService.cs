using System.Collections.Generic;
using UnityEngine;

namespace MyChocolate
{
    // 날짜에 따라 어떤 레시피를 쓸 수 있는지 알려 준다. 해금하는 날은 ChocolateData의 UnlockDay로 정한다.
    public sealed class RecipeService
    {
        private readonly DayViewModel _dayViewModel;

        public RecipeService(DayViewModel dayViewModel)
        {
            _dayViewModel = dayViewModel;
        }

        /// <summary>오늘 쓸 수 있는 레시피인지 확인한다.</summary>
        public bool IsUnlocked(ChocolateData data)
        {
            return data.UnlockDay <= _dayViewModel.Day;
        }

        /// <summary>ChocolateData의 Id로 오늘 쓸 수 있는 레시피인지 확인한다.</summary>
        public bool IsUnlocked(string chocolateId)
        {
            ChocolateData data = GameDataManager.Instance.GetData<ChocolateData>(chocolateId);
            if (data == null)
            {
                Debug.LogError($"[RecipeService] 초콜릿 데이터를 확인하세요: {chocolateId}");
                return false;
            }

            return IsUnlocked(data);
        }

        /// <summary>오늘 쓸 수 있는 재료인지 확인한다. 해금한 레시피 중 하나라도 사용하는 재료면 쓸 수 있다.</summary>
        public bool IsUnlockedIngredient(string ingredientId)
        {
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>())
            {
                if (IsUnlocked(data) && HasIngredient(data, ingredientId))
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasIngredient(ChocolateData data, string ingredientId)
        {
            foreach (RecipeIngredientData recipeIngredient in data.Recipe)
            {
                if (recipeIngredient.IngredientId == ingredientId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>해당 날짜에 새로 해금되는 레시피를 반환한다.</summary>
        public List<ChocolateData> GetNewRecipes(int day)
        {
            List<ChocolateData> recipes = new List<ChocolateData>();
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>())
            {
                if (data.Recipe.Count > 0 && data.UnlockDay == day)
                {
                    recipes.Add(data);
                }
            }

            return recipes;
        }
    }
}
