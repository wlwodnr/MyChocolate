namespace MyChocolate
{
    public sealed class MoneyModel
    {
        // 게임을 시작할 때 가지고 있는 재화.
        private const int StartMoney = 100;

        public int Money { get; internal set; } = StartMoney;
    }
}
