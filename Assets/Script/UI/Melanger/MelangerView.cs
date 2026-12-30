using System.ComponentModel;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    public sealed class MelangerView : UIBase
    {
        [SerializeField] private UIButton Button_Play;
        [SerializeField] private UIButton Button_Speed;
        [SerializeField] private UIButton Button_Reset;
        [SerializeField] private TextMeshProUGUI Text_Status;
        [SerializeField] private TextMeshProUGUI Text_Play;
        [SerializeField] private TextMeshProUGUI Text_Speed;
        [SerializeField] private Sprite Sprite_Play;
        [SerializeField] private Sprite Sprite_Pause;

        private MelangerService _service;
        private MelangerViewModel _viewModel;
        private Font _font;
        private TMP_FontAsset _fontAsset;

        /// <summary>버튼이 사용할 서비스와 표시 데이터를 연결한다.</summary>
        public void Init(MelangerService service)
        {
            UnBind();
            _service = service;
            _viewModel = service.ViewModel;
            if (!_fontAsset)
            {
                _font = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic Bold", "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR" }, 32);
                if (_font)
                {
                    _fontAsset = TMP_FontAsset.CreateFontAsset(_font);
                    foreach (TextMeshProUGUI label in GetComponentsInChildren<TextMeshProUGUI>(true))
                    {
                        label.font = _fontAsset;
                    }
                }
            }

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
            Button_Play.BindOnClickButtonEvent(OnClickPlay);
            Button_Speed.BindOnClickButtonEvent(OnClickSpeed);
            Button_Reset.BindOnClickButtonEvent(OnClickReset);
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_viewModel == null)
                return;

            Button_Play.UnBindOnClickButtonEvent(OnClickPlay);
            Button_Speed.UnBindOnClickButtonEvent(OnClickSpeed);
            Button_Reset.UnBindOnClickButtonEvent(OnClickReset);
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
            Text_Status.text = "멜란저  ·  " + _viewModel.State.Label;
            Text_Play.text = running ? "일시 정지" : _viewModel.State == MelangerState.Paused ? "재개" : "시작";
            Button_Play.ChangeButtonImage(running ? Sprite_Pause : Sprite_Play);
        }

        private void OnDestroy()
        {
            if (_fontAsset)
            {
                Destroy(_fontAsset.material);
                foreach (Texture2D texture in _fontAsset.atlasTextures)
                {
                    Destroy(texture);
                }
                Destroy(_fontAsset);
            }

            if (_font)
            {
                Destroy(_font);
            }
        }
    }
}
