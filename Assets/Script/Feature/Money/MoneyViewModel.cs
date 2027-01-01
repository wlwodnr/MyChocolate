using System.ComponentModel;

namespace MyChocolate
{
    public sealed class MoneyViewModel : INotifyPropertyChanged
    {
        private readonly MoneyModel _model;

        public event PropertyChangedEventHandler PropertyChanged;

        public int Money => _model.Money;

        public MoneyViewModel(MoneyModel model)
        {
            _model = model;
        }

        internal bool AddMoney(int amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            _model.Money += amount;
            OnPropertyChanged(nameof(Money));
            return true;
        }

        internal bool RemoveMoney(int amount)
        {
            if (amount <= 0 || amount > _model.Money)
            {
                return false;
            }

            _model.Money -= amount;
            OnPropertyChanged(nameof(Money));
            return true;
        }

        internal bool LoadMoney(int money)
        {
            if (money < 0)
            {
                return false;
            }

            _model.Money = money;
            OnPropertyChanged(nameof(Money));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
