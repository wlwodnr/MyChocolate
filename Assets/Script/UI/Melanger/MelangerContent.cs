using System.ComponentModel;
using UnityEngine;

namespace MyChocolate
{
    // 롤러와 내용물만 ContentUI에서 갱신해 배경과 조작부의 배치 재계산을 분리한다.
    public sealed class MelangerContent : UIBase
    {
        [SerializeField] private Animator Animator_Melanger;
        [SerializeField] private GameObject GameObject_Lamp;
        [SerializeField] private MelangerSurface Surface_Contents;
        // Pool은 바닥을 채우는 주재료, Bits는 주재료 위에 섞이는 재료의 모습이다.
        [SerializeField] private MelangerLayer Layer_NibsPool;
        [SerializeField] private MelangerLayer Layer_ButterPool;
        [SerializeField] private MelangerLayer Layer_MilkPool;
        [SerializeField] private MelangerLayer Layer_SugarPool;
        [SerializeField] private MelangerLayer Layer_ButterBits;
        [SerializeField] private MelangerLayer Layer_MilkBits;
        [SerializeField] private MelangerLayer Layer_SugarBits;

        private const string NibsId = "CacaoNibs";
        private const string ButterId = "CocoaButter";
        private const string MilkId = "MilkPowder";
        private const string SugarId = "Sugar";

        private MelangerViewModel _viewModel;

        /// <summary>조작부와 동일한 ViewModel을 구독한다.</summary>
        public void Init(MelangerViewModel viewModel)
        {
            UnBind();
            _viewModel = viewModel;
            if (isActiveAndEnabled)
            {
                Bind();
                UpdateView();
            }
        }

        private void OnEnable()
        {
            if (_viewModel == null)
                return;

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
        }

        private void Bind()
        {
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= OnPropertyChanged;
            }
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(MelangerViewModel.Ingredients))
            {
                UpdateIngredients();
                return;
            }

            UpdateView();
        }

        private void UpdateView()
        {
            bool running = _viewModel.State == MelangerState.Running;
            Animator_Melanger.SetGrindingMotion(_viewModel.State);
            GameObject_Lamp.SetActive(running);
            UpdateIngredients();
        }

        // 닙스, 버터, 분유, 설탕 순서로 먼저 있는 재료가 바닥을 채우고 나머지는 그 위에 섞인다.
        private void UpdateIngredients()
        {
            MixedIngredient nibs = _viewModel.GetIngredient(NibsId);
            MixedIngredient butter = _viewModel.GetIngredient(ButterId);
            MixedIngredient milk = _viewModel.GetIngredient(MilkId);
            MixedIngredient sugar = _viewModel.GetIngredient(SugarId);
            string mainId = _viewModel.MainIngredientId;

            Surface_Contents.ShowAmount(_viewModel.TotalAmount);
            UpdateLayer(Layer_NibsPool, nibs, true);
            UpdateLayer(Layer_ButterPool, butter, mainId == ButterId);
            UpdateLayer(Layer_MilkPool, milk, mainId == MilkId);
            UpdateLayer(Layer_SugarPool, sugar, mainId == SugarId);
            UpdateLayer(Layer_ButterBits, butter, mainId != ButterId);
            UpdateLayer(Layer_MilkBits, milk, mainId != MilkId);
            UpdateLayer(Layer_SugarBits, sugar, mainId != SugarId);
        }

        private void UpdateLayer(MelangerLayer layer, MixedIngredient ingredient, bool isVisible)
        {
            if (ingredient == null || !isVisible)
            {
                layer.Hide();
                return;
            }

            float time = Mathf.Repeat(Animator_Melanger.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
            layer.Show(ingredient.Stage, time, Animator_Melanger.speed);
        }
    }
}
