namespace MyChocolate
{
    public enum DayState
    {
        // 아직 가게 문을 열지 않았다.
        Ready,
        // 영업시간이 흐르며 손님을 받는다.
        Open,
        // 시간이 끝나 이미 받은 주문만 마무리한다.
        LastOrder,
        // 그날 영업을 마치고 명세서를 보여 준다.
        Closed,
        // 명세서를 확인한 뒤 다음 날 전까지 활동한다.
        Activity,
    }
}
