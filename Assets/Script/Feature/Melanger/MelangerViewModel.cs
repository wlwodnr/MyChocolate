using System.Collections.Generic;

namespace MyChocolate
{
    public sealed class MelangerViewModel : System.ComponentModel.INotifyPropertyChanged
    {
        private readonly MelangerModel _model;

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        public MelangerState State => _model.State;
        public float Speed => _model.Speed;
        public IReadOnlyList<MixedIngredient> Ingredients => _model.Ingredients;

        /// <summary>들어 있는 모든 재료의 양을 더한 값.</summary>
        public int TotalAmount
        {
            get
            {
                int total = 0;
                foreach (MixedIngredient ingredient in _model.Ingredients)
                {
                    total += ingredient.Amount;
                }

                return total;
            }
        }

        public MelangerViewModel(MelangerModel model)
        {
            _model = model;
        }

        /// <summary>들어 있는 재료의 기록을 반환한다. 넣지 않은 재료는 null이다.</summary>
        public MixedIngredient GetIngredient(string id)
        {
            foreach (MixedIngredient ingredient in _model.Ingredients)
            {
                if (ingredient.Id == id)
                    return ingredient;
            }

            return null;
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

        internal bool AddIngredient(string id, float grindTime)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            MixedIngredient ingredient = GetIngredient(id);
            if (ingredient == null)
            {
                ingredient = new MixedIngredient(id, grindTime);
                _model.Ingredients.Add(ingredient);
            }

            // 새로 넣은 양은 아직 갈리지 않았으므로 기존 양과 평균을 낸다.
            ingredient.GroundTime = ingredient.GroundTime * ingredient.Amount / (ingredient.Amount + 1);
            ingredient.Amount++;
            OnPropertyChanged(nameof(Ingredients));
            return true;
        }

        internal bool GrindIngredients(float time)
        {
            if (time <= 0f)
                return false;

            bool isStageChanged = false;
            foreach (MixedIngredient ingredient in _model.Ingredients)
            {
                GrindStage previous = ingredient.Stage;
                ingredient.GroundTime = System.Math.Min(ingredient.GroundTime + time, ingredient.GrindTime);
                if (ingredient.Stage != previous)
                {
                    isStageChanged = true;
                }
            }

            // 매 프레임 알리지 않고 겉모습이 바뀌는 순간에만 알린다.
            if (isStageChanged)
            {
                OnPropertyChanged(nameof(Ingredients));
            }
            return isStageChanged;
        }

        internal bool ClearIngredients()
        {
            if (_model.Ingredients.Count == 0)
                return false;

            _model.Ingredients.Clear();
            OnPropertyChanged(nameof(Ingredients));
            return true;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }
    }
}
