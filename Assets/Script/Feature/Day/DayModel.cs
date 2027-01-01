namespace MyChocolate
{
    public sealed class DayModel
    {
        // 1일차부터 시작한다.
        public int Day { get; internal set; } = 1;
        public DayState State { get; internal set; } = DayState.Ready;
        // 남은 영업시간(초).
        public float RemainTime { get; internal set; }
        // 오늘의 전체 영업시간(초).
        public float OpenTime { get; internal set; }
        // 영업을 시작할 때 가지고 있던 재화.
        public int StartMoney { get; internal set; }
        public int CustomerCount { get; internal set; }
        // 오늘 초콜릿을 팔아 번 재화. 재료비는 빼지 않는다.
        public int SalesMoney { get; internal set; }
    }
}
