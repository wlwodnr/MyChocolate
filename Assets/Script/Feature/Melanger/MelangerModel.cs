namespace MyChocolate
{
    public sealed class MelangerModel
    {
        public MelangerState State { get; internal set; } = MelangerState.Ready;
        public float Speed { get; internal set; } = 1f;
    }
}
