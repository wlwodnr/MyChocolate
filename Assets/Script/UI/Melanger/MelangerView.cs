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

        [SerializeField] private UIButton Button_Play;
        [SerializeField] private UIButton Button_Speed;
        [SerializeField] private UIButton Button_Reset;
        [SerializeField] private UIButton Button_Shop;
        [SerializeField] private TextMeshProUGUI Text_Status;
        [SerializeField] private TextMeshProUGUI Text_Play;
        [SerializeField] private TextMeshProUGUI Text_Speed;
        [SerializeField] private Sprite Sprite_Play;
        [SerializeField] private Sprite Sprite_Pause;
        [SerializeField] private List<MelangerIngredient> List_Ingredient;
        [SerializeField] private ChocolateMold Mold_Chocolate;
        [SerializeField] private float _chocolateNameTime = 1.5f;

        private MelangerService _service;
        private MelangerViewModel _viewModel;
        private Tween _chocolateName;

        /// <summary>버튼이 사용할 서비스와 표시 데이터를 연결한다.</summary>
        public void Init(MelangerService service, ChocolateService chocolateService)
        {
            UnBind();
            _service = service;
            _viewModel = service.ViewModel;
            foreach (MelangerIngredient ingredient in List_Ingredient)
            {
                ingredient.Init(service);
            }
            Mold_Chocolate.Init(service.ViewModel, chocolateService);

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
            _chocolateName.Kill();
        }

        private void Bind()
        {
            Button_Play.BindOnClickButtonEvent(OnClickPlay);
            Button_Speed.BindOnClickButtonEvent(OnClickSpeed);
            Button_Reset.BindOnClickButtonEvent(OnClickReset);
            Button_Shop.BindOnClickButtonEvent(OnClickShop);
            Mold_Chocolate.OnLandChocolate += OnLandChocolate;
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_viewModel == null)
                return;

            Button_Play.UnBindOnClickButtonEvent(OnClickPlay);
            Button_Speed.UnBindOnClickButtonEvent(OnClickSpeed);
            Button_Reset.UnBindOnClickButtonEvent(OnClickReset);
            Button_Shop.UnBindOnClickButtonEvent(OnClickShop);
            Mold_Chocolate.OnLandChocolate -= OnLandChocolate;
            _viewModel.PropertyChanged -= OnPropertyChanged;
        }

        private void OnClickPlay()
        {
            _service.ToggleGrinding();
        }

        private void OnClickSpeed()
        {
            _service.CycleSpeed();
        }

        private void OnClickReset()
        {
            _service.ResetGrinding();
        }

        private void OnClickShop()
        {
            UIManager.Instance.MoveToShop().Forget();
        }

        // 간판에 완성된 초콜릿의 이름을 잠시 보여 준 뒤 멜란저 상태로 되돌린다.
        private void OnLandChocolate(string chocolateId)
        {
            ChocolateData data = GameDataManager.Instance.GetData<ChocolateData>(chocolateId);
            ShowStatus(data.Name + " 완성");
            _chocolateName.Kill();
            _chocolateName = DOVirtual.DelayedCall(_chocolateNameTime, UpdateState, false);
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            // 배속 변경으로 상태 문구나 재생 버튼까지 다시 그리지 않는다.
            if (args.PropertyName == nameof(MelangerViewModel.Speed))
            {
                UpdateSpeed();
            }
            else if (args.PropertyName == nameof(MelangerViewModel.State))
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

        private void UpdateView()
        {
            UpdateState();
            UpdateSpeed();
        }

        private void UpdateSpeed()
        {
            Text_Speed.text = _viewModel.Speed.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + "배속";
        }

        private void UpdateState()
        {
            bool running = _viewModel.State == MelangerState.Running;
            ShowStatus("멜란저  ·  " + _viewModel.State.Label);
            Text_Play.text = running ? "일시 정지" : _viewModel.State == MelangerState.Paused ? "재개" : "시작";
            Button_Play.ChangeButtonImage(running ? Sprite_Pause : Sprite_Play);
        }
    }
}
