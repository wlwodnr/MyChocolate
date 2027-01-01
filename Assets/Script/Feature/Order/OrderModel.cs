namespace MyChocolate
{
    public sealed class OrderModel
    {
        public OrderData Order { get; internal set; }
        public OrderState State { get; internal set; } = OrderState.Waiting;
        // 주문을 이해하지 못해 다시 물었는지 여부.
        public bool IsAsked { get; internal set; }
        // 초콜릿을 건넨 뒤의 결과.
        public bool IsSatisfied { get; internal set; }
        public int EarnedMoney { get; internal set; }
    }
}
