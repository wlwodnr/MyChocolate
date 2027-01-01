namespace MyChocolate
{
    public abstract class MelangerState
    {
        public static readonly MelangerState Ready = new ReadyState();
        public static readonly MelangerState Running = new RunningState();

        public abstract string Label { get; }

        private sealed class ReadyState : MelangerState
        {
            public override string Label => "준비 완료";
        }

        private sealed class RunningState : MelangerState
        {
            public override string Label => "가동 중";
        }
    }
}
