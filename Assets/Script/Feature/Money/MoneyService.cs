namespace MyChocolate
{
    // 재료를 사고 초콜릿을 팔 때 오가는 재화를 관리한다.
    public sealed class MoneyService
    {
        public MoneyViewModel ViewModel { get; }

        public MoneyService(MoneyViewModel viewModel)
        {
            ViewModel = viewModel;
        }

        /// <summary>해당 가격을 낼 수 있는지 확인한다.</summary>
        public bool CanSpendMoney(int price)
        {
            return ViewModel.Money >= price;
        }

        /// <summary>가격만큼 재화를 쓴다. 재화가 모자라면 쓰지 않고 false를 반환한다.</summary>
        public bool SpendMoney(int price)
        {
            // 가격이 없는 재료는 재화를 쓰지 않고 사용할 수 있다.
            if (price == 0)
            {
                return true;
            }

            return ViewModel.RemoveMoney(price);
        }

        /// <summary>보상이나 환불로 재화를 받는다.</summary>
        public void EarnMoney(int amount)
        {
            ViewModel.AddMoney(amount);
        }

        /// <summary>저장한 재화로 되돌린다. 게임을 시작할 때 호출한다. 잘못된 값이면 false를 반환한다.</summary>
        public bool LoadMoney(int money)
        {
            return ViewModel.LoadMoney(money);
        }
    }
}
