namespace MyChocolate
{
    public enum OrderState
    {
        // 손님이 주문을 말하고 수락을 기다린다.
        Waiting,
        // 주문을 수락하여 초콜릿을 만들고 있다.
        Accepted,
        // 초콜릿을 건네고 보상을 받았다.
        Served,
    }
}
