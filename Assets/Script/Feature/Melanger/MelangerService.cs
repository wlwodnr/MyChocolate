using UnityEngine;

namespace MyChocolate
{
    public sealed class MelangerService
    {
        public MelangerViewModel ViewModel { get; }

        public MelangerService(MelangerViewModel viewModel)
        {
            ViewModel = viewModel;
        }

        /// <summary>준비 상태에서 시작하거나 가동과 일시 정지를 전환한다.</summary>
        public void ToggleGrinding()
        {
            ViewModel.ChangeState(ViewModel.State.GetNextState());
        }

        /// <summary>기본, 고속, 저속 순서로 회전 배속을 전환한다.</summary>
        public void CycleSpeed()
        {
            if (ViewModel.Speed == 1f)
            {
                ViewModel.ChangeSpeed(2f);
            }
            else if (ViewModel.Speed == 2f)
            {
                ViewModel.ChangeSpeed(0.5f);
            }
            else
            {
                ViewModel.ChangeSpeed(1f);
            }
        }

        /// <summary>재료 하나를 멜란저에 기록한다. 같은 재료를 다시 넣으면 양이 늘어난다.</summary>
        public void AddIngredient(string ingredientId)
        {
            IngredientData data = GameDataManager.Instance.GetData<IngredientData>(ingredientId);
            if (data == null)
            {
                Debug.LogError($"[MelangerService] 재료 데이터를 확인하세요: {ingredientId}");
                return;
            }

            ViewModel.AddIngredient(data.Id, data.GrindTime);
        }

        /// <summary>가동 중에만 배속을 적용하여 재료를 간다. 매 프레임 호출한다.</summary>
        public void Grind(float deltaTime)
        {
            if (ViewModel.State != MelangerState.Running)
                return;

            ViewModel.GrindIngredients(deltaTime * ViewModel.Speed);
        }

        /// <summary>완성된 내용물을 1만큼 퍼낸다. 아직 덜 갈렸거나 비어 있으면 false를 반환한다.</summary>
        public bool PourChocolate()
        {
            return ViewModel.PourChocolate();
        }

        /// <summary>재료를 비우고 처음 프레임의 대기 상태와 기본 배속으로 복원한다.</summary>
        public void ResetGrinding()
        {
            ViewModel.ChangeState(MelangerState.Ready);
            ViewModel.ChangeSpeed(1f);
            ViewModel.ClearIngredients();
        }
    }
}
