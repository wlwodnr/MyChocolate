namespace MyChocolate
{
    public sealed class MelangerService
    {
        public MelangerViewModel ViewModel { get; } = new MelangerViewModel(new MelangerModel());

        /// <summary>준비 상태에서 시작하거나 가동과 일시 정지를 전환한다.</summary>
        public void ToggleGrinding()
        {
            ViewModel.ChangeState(ViewModel.State.GetNextState());
        }

        /// <summary>기본, 고속, 저속 순서로 회전 배속을 전환한다.</summary>
        public void CycleSpeed()
        {
            if (ViewModel.Speed == 1f)
            {
                ViewModel.ChangeSpeed(2f);
            }
            else if (ViewModel.Speed == 2f)
            {
                ViewModel.ChangeSpeed(0.5f);
            }
            else
            {
                ViewModel.ChangeSpeed(1f);
            }
        }

        /// <summary>처음 프레임의 대기 상태와 기본 배속으로 복원한다.</summary>
        public void ResetGrinding()
        {
            ViewModel.ChangeState(MelangerState.Ready);
            ViewModel.ChangeSpeed(1f);
        }
    }
}
