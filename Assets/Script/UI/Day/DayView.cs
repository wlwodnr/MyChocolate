using System.Collections.Generic;
using System.ComponentModel;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 계산대와 작업실에서 함께 보이는 날짜와 남은 영업시간. 시계는 하루가 지난 만큼 물들고 초침이 매초 움직인다.
    public sealed class DayView : UIBase
    {
        private const int SecondsPerMinute = 60;
        // 화면의 도트 한 칸 크기. 시계가 흔들릴 때도 배경과 같은 격자에 맞춘다.
        private const float PixelSize = 4f;

        [SerializeField] private TextMeshProUGUI Text_Day;
        [SerializeField] private TextMeshProUGUI Text_Time;
        [SerializeField] private Color _timeColor;
        // 시간이 얼마 남지 않았거나 마감했을 때의 색.
        [SerializeField] private Color _hurryColor;
        [SerializeField] private int _hurrySeconds = 10;
        // 시계가 한 번 흔들릴 때까지의 시간.
        [SerializeField] private float _shakeTime = 0.5f;
        [SerializeField] private Image Image_Clock;
        [SerializeField] private Image Image_Hand;
        // 영업을 시작할 때부터 끝날 때까지의 문자판.
        [SerializeField] private List<Sprite> List_Clock;
        // 1초에 한 칸씩 움직이는 초침.
        [SerializeField] private List<Sprite> List_Hand;

        private DayViewModel _viewModel;
        private Vector3 _clockPosition;
        private Sequence _shake;

        private void Awake()
        {
            _clockPosition = Image_Clock.transform.localPosition;
        }

        /// <summary>표시할 날짜와 시간을 연결한다.</summary>
        public void Init(DayViewModel viewModel)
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
            {
                return;
            }

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
            StopShake();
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
            UpdateView();
        }

        private void UpdateView()
        {
            int seconds = _viewModel.RemainSeconds;
            Text_Day.text = _viewModel.Day + "일차";
            Text_Time.text = _viewModel.IsTimeOver ? "마감" : $"{seconds / SecondsPerMinute}:{seconds % SecondsPerMinute:00}";
            Text_Time.color = _viewModel.IsTimeOver || seconds <= _hurrySeconds ? _hurryColor : _timeColor;
            UpdateClock();
        }

        private void UpdateClock()
        {
            int passedSeconds = _viewModel.PassedSeconds;
            Image_Clock.sprite = List_Clock[Mathf.FloorToInt(_viewModel.Progress * (List_Clock.Count - 1))];
            Image_Hand.sprite = List_Hand[passedSeconds % List_Hand.Count];

            bool isHurry = _viewModel.State == DayState.Open && _viewModel.RemainSeconds <= _hurrySeconds;
            if (isHurry)
            {
                PlayShake();
            }
            else
            {
                StopShake();
            }
        }

        // 마감이 가까우면 시계가 도트 한 칸씩 좌우로 흔들린다. 사이 위치가 보이지 않도록 한 번에 옮긴다.
        private void PlayShake()
        {
            if (_shake != null)
            {
                return;
            }

            Transform clock = Image_Clock.transform;
            _shake = DOTween.Sequence();
            _shake.AppendInterval(_shakeTime);
            _shake.Append(clock.DOLocalMoveX(_clockPosition.x + PixelSize, 0f));
            _shake.AppendInterval(_shakeTime);
            _shake.Append(clock.DOLocalMoveX(_clockPosition.x, 0f));
            _shake.SetLoops(-1);
        }

        private void StopShake()
        {
            _shake.Kill();
            _shake = null;
            Image_Clock.transform.localPosition = _clockPosition;
        }
    }
}
