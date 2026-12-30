namespace MyChocolate
{
    public abstract class MelangerState
    {
        public static readonly MelangerState Ready = new ReadyState();
        public static readonly MelangerState Running = new RunningState();
        public static readonly MelangerState Paused = new PausedState();

        public abstract string Label { get; }

        /// <summary>현재 상태에서 작동 버튼을 눌렀을 때 전환할 상태를 반환한다.</summary>
        public abstract MelangerState GetNextState();

        private sealed class ReadyState : MelangerState
        {
            public override string Label => "준비 완료";

            public override MelangerState GetNextState()
            {
                return Running;
            }
        }

        private sealed class RunningState : MelangerState
        {
            public override string Label => "가동 중";

            public override MelangerState GetNextState()
            {
                return Paused;
            }
        }

        private sealed class PausedState : MelangerState
        {
            public override string Label => "일시 정지";

            public override MelangerState GetNextState()
            {
                return Running;
            }
        }
    }
}
