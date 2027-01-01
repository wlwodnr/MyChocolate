using System.ComponentModel;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    // 계산대와 작업실에서 함께 보이는 재화 표시.
    public sealed class MoneyView : UIBase
    {
        [SerializeField] private TextMeshProUGUI Text_Money;
        [SerializeField] private float _countTime = 0.5f;

        private MoneyViewModel _viewModel;
        private int _shownMoney;
        private Tween _count;

        /// <summary>표시할 재화를 연결한다.</summary>
        public void Init(MoneyViewModel viewModel)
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
            _count.Kill();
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

        // 바뀐 금액까지 숫자가 빠르게 올라가거나 내려간다.
        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            _count.Kill();
            _count = DOVirtual.Int(_shownMoney, _viewModel.Money, _countTime, ShowMoney);
        }

        private void UpdateView()
        {
            ShowMoney(_viewModel.Money);
        }

        private void ShowMoney(int money)
        {
            _shownMoney = money;
            Text_Money.text = money.ToString();
        }
    }
}
