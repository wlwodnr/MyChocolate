using System.ComponentModel;
using UnityEngine;

namespace MyChocolate
{
    public sealed class DayViewModel : INotifyPropertyChanged
    {
        private readonly DayModel _model;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Day => _model.Day;
        public DayState State => _model.State;
        public float RemainTime => _model.RemainTime;
        /// <summary>화면에 보여 주는 남은 시간. 1초보다 적게 남아도 1로 올린다.</summary>
        public int RemainSeconds => Mathf.CeilToInt(_model.RemainTime);
        /// <summary>영업을 시작한 뒤 지난 시간(초).</summary>
        public int PassedSeconds => Mathf.CeilToInt(_model.OpenTime) - RemainSeconds;
        /// <summary>오늘 영업이 얼마나 지났는지 0부터 1까지로 나타낸 값.</summary>
        public float Progress => IsTimeOver ? 1f : _model.OpenTime > 0f ? 1f - _model.RemainTime / _model.OpenTime : 0f;
        /// <summary>영업시간이 끝나 새 손님을 받지 않는지 여부.</summary>
        public bool IsTimeOver => State == DayState.LastOrder || State == DayState.Closed || State == DayState.Activity;
        public int StartMoney => _model.StartMoney;
        public int CustomerCount => _model.CustomerCount;
        public int SalesMoney => _model.SalesMoney;

        public DayViewModel(DayModel model)
        {
            _model = model;
        }

        internal bool LoadDay(SaveData data)
        {
            if (data.Day < DayModel.StartDay || State != DayState.Ready)
            {
                return false;
            }

            _model.Day = data.Day;
            _model.StartMoney = data.StartMoney;
            _model.CustomerCount = data.CustomerCount;
            _model.SalesMoney = data.SalesMoney;
            OnPropertyChanged(nameof(Day));
            if (data.IsClosed)
            {
                ChangeState(DayState.Closed);
            }
            return true;
        }

        internal bool OpenShop(float openTime, int startMoney)
        {
            if (openTime <= 0f || State == DayState.Open || State == DayState.LastOrder)
            {
                return false;
            }

            _model.RemainTime = openTime;
            _model.OpenTime = openTime;
            _model.StartMoney = startMoney;
            _model.CustomerCount = 0;
            _model.SalesMoney = 0;
            OnPropertyChanged(nameof(RemainSeconds));
            return ChangeState(DayState.Open);
        }

        internal bool SpendTime(float time)
        {
            if (time <= 0f || State != DayState.Open)
            {
                return false;
            }

            int previous = RemainSeconds;
            _model.RemainTime = Mathf.Max(0f, _model.RemainTime - time);

            // 매 프레임 알리지 않고 보이는 숫자가 바뀌는 순간에만 알린다.
            if (RemainSeconds != previous)
            {
                OnPropertyChanged(nameof(RemainSeconds));
            }
            return true;
        }

        internal bool ChangeState(DayState state)
        {
            if (State == state)
            {
                return false;
            }

            _model.State = state;
            OnPropertyChanged(nameof(State));
            return true;
        }

        internal bool MoveToNextDay()
        {
            if (State != DayState.Activity)
            {
                return false;
            }

            _model.Day++;
            OnPropertyChanged(nameof(Day));
            return true;
        }

        internal bool AddSale(int money)
        {
            if (money < 0 || (State != DayState.Open && State != DayState.LastOrder))
            {
                return false;
            }

            _model.CustomerCount++;
            _model.SalesMoney += money;
            OnPropertyChanged(nameof(SalesMoney));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
