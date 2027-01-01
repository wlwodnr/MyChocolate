using System.ComponentModel;

namespace MyChocolate
{
    public sealed class OrderViewModel : INotifyPropertyChanged
    {
        private readonly OrderModel _model;

        public event PropertyChangedEventHandler PropertyChanged;

        public OrderData Order => _model.Order;
        public OrderState State => _model.State;
        public bool IsAsked => _model.IsAsked;
        /// <summary>손님이 지금 하는 말. 다시 물은 뒤에는 더 정확한 설명이다.</summary>
        public string Text => IsAsked ? Order.DetailText : Order.Text;
        public bool IsSatisfied => _model.IsSatisfied;
        public int EarnedMoney => _model.EarnedMoney;

        public OrderViewModel(OrderModel model)
        {
            _model = model;
        }

        internal bool ChangeOrder(OrderData order)
        {
            if (order == null)
                return false;

            _model.Order = order;
            _model.State = OrderState.Waiting;
            _model.IsAsked = false;
            _model.IsSatisfied = false;
            _model.EarnedMoney = 0;
            OnPropertyChanged(nameof(Order));
            return true;
        }

        internal bool AskOrder()
        {
            if (Order == null || State != OrderState.Waiting || IsAsked)
                return false;

            _model.IsAsked = true;
            OnPropertyChanged(nameof(IsAsked));
            return true;
        }

        internal bool AcceptOrder()
        {
            if (Order == null || State != OrderState.Waiting)
                return false;

            _model.State = OrderState.Accepted;
            OnPropertyChanged(nameof(State));
            return true;
        }

        internal bool FinishOrder(bool isSatisfied, int earnedMoney)
        {
            if (State != OrderState.Accepted)
                return false;

            _model.State = OrderState.Served;
            _model.IsSatisfied = isSatisfied;
            _model.EarnedMoney = earnedMoney;
            OnPropertyChanged(nameof(State));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
