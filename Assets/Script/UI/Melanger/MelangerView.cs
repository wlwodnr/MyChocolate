using System.Collections.Generic;
using System.ComponentModel;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    public sealed class MelangerView : UIBase
    {
        // 화면의 도트 한 칸 크기.
        private const float PixelSize = 4f;

        [SerializeField] private UIButton Button_RecipeBook;
        [SerializeField] private TextMeshProUGUI Text_Status;
        [SerializeField] private List<MelangerIngredient> List_Ingredient;
        [SerializeField] private ChocolateMold Mold_Chocolate;
        // 완성된 초콜릿이 판에 놓인 뒤 계산대로 이동하기까지의 시간.
        [SerializeField] private float _moveToShopTime = 1f;
        // 재료가 모자라다는 안내를 간판에 보여 주는 시간.
        [SerializeField] private float _lackTime = 1.5f;

        private MelangerService _service;
        private MelangerViewModel _viewModel;
        private Tween _moveToShop;
        private Tween _lackNotice;

        /// <summary>버튼이 사용할 서비스와 표시 데이터를 연결한다.</summary>
        public void Init(MelangerService service, ChocolateService chocolateService, MoneyService moneyService)
        {
            UnBind();
            _service = service;
            _viewModel = service.ViewModel;
            foreach (MelangerIngredient ingredient in List_Ingredient)
            {
                ingredient.Init(service, moneyService);
            }
            Mold_Chocolate.Init(service.ViewModel, chocolateService);

            if (isActiveAndEnabled)
            {
                Bind();
                UpdateState();
            }
        }

        private void OnEnable()
        {
            if (_viewModel == null)
            {
                return;
            }

            Bind();
            UpdateState();
        }

        private void OnDisable()
        {
            UnBind();
            _moveToShop.Kill();
            _lackNotice.Kill();
        }

        private void Bind()
        {
            Button_RecipeBook.BindOnClickButtonEvent(OnClickRecipeBook);
            Mold_Chocolate.OnLandChocolate += OnLandChocolate;
            Mold_Chocolate.OnLackIngredient += OnLackIngredient;
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_viewModel == null)
            {
                return;
            }

            Button_RecipeBook.UnBindOnClickButtonEvent(OnClickRecipeBook);
            Mold_Chocolate.OnLandChocolate -= OnLandChocolate;
            Mold_Chocolate.OnLackIngredient -= OnLackIngredient;
            _viewModel.PropertyChanged -= OnPropertyChanged;
        }

        private void OnClickRecipeBook()
        {
            GameServiceManager services = GameServiceManager.Instance;
            UIManager.Instance.OpenRecipeBookUI(services.OrderService, services.RecipeService).Forget();
        }

        private void MoveToShop()
        {
            UIManager.Instance.MoveToShop().Forget();
        }

        // 간판에 완성된 초콜릿의 이름을 보여 준 뒤 손님이 기다리는 계산대로 이동한다.
        private void OnLandChocolate(string chocolateId)
        {
            ChocolateData data = GameDataManager.Instance.GetData<ChocolateData>(chocolateId);
            _lackNotice.Kill();
            ShowStatus(data.Name + " 완성");
            _moveToShop.Kill();
            _moveToShop = DOVirtual.DelayedCall(_moveToShopTime, MoveToShop, false);
        }

        // 몇 개를 더 넣어야 하는지 간판에 잠시 보여 준 뒤 멜란저 상태로 되돌린다.
        private void OnLackIngredient()
        {
            ShowStatus($"재료 부족  {_viewModel.TotalAmount}/{ChocolateService.MinIngredientAmount}");
            _lackNotice.Kill();
            _lackNotice = DOVirtual.DelayedCall(_lackTime, UpdateState, false);
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(MelangerViewModel.State))
            {
                UpdateState();
            }
        }

        // 가운데 정렬은 글자 폭에 따라 도트 반 칸 어긋나므로 어긋난 만큼 여백으로 옮긴다.
        private void ShowStatus(string text)
        {
            Text_Status.margin = Vector4.zero;
            Text_Status.text = text;
            Text_Status.ForceMeshUpdate();
            // 글자 상자가 아니라 화면 전체의 격자를 기준으로 첫 글자의 위치를 잰다.
            Vector3 firstLetter = new Vector3(Text_Status.textInfo.characterInfo[0].origin, 0f, 0f);
            Vector3 worldPosition = Text_Status.transform.TransformPoint(firstLetter);
            float left = Text_Status.canvas.rootCanvas.transform.InverseTransformPoint(worldPosition).x;
            float offset = left - Mathf.Round(left / PixelSize) * PixelSize;
            Text_Status.margin = new Vector4(-offset * 2f, 0f, 0f, 0f);
        }

        private void UpdateState()
        {
            ShowStatus("멜란저  ·  " + _viewModel.State.Label);
        }
    }
}
