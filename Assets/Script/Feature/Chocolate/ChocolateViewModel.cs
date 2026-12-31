using System.Collections.Generic;
using System.ComponentModel;

namespace MyChocolate
{
    public sealed class ChocolateViewModel : INotifyPropertyChanged
    {
        private readonly ChocolateModel _model;

        public event PropertyChangedEventHandler PropertyChanged;

        public IReadOnlyList<string> Chocolates => _model.Chocolates;

        public ChocolateViewModel(ChocolateModel model)
        {
            _model = model;
        }

        internal bool AddChocolate(string chocolateId)
        {
            if (string.IsNullOrEmpty(chocolateId))
                return false;

            _model.Chocolates.Add(chocolateId);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Chocolates)));
            return true;
        }
    }
}
