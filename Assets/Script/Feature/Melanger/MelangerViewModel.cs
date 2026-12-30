namespace MyChocolate
{
    public sealed class MelangerViewModel : System.ComponentModel.INotifyPropertyChanged
    {
        private readonly MelangerModel _model;

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        public MelangerState State => _model.State;
        public float Speed => _model.Speed;

        public MelangerViewModel(MelangerModel model)
        {
            _model = model;
        }

        internal bool ChangeState(MelangerState state)
        {
            if (state == null || state == State)
                return false;

            _model.State = state;
            OnPropertyChanged(nameof(State));
            return true;
        }

        internal bool ChangeSpeed(float speed)
        {
            if (speed == Speed || speed < 0.5f || speed > 2f)
                return false;

            _model.Speed = speed;
            OnPropertyChanged(nameof(Speed));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}
