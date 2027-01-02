namespace MyChocolate
{
    // 영업 → 명세서 → 영업 후 활동 → 다음 날로 이어지는 하루의 순서를 관리한다.
    // 현재 단계는 DayViewModel의 State에 있으며, 여기에서는 언제 넘어갈지만 정한다.
    public sealed class TurnService
    {
        private readonly DayService _dayService;
        private readonly OrderService _orderService;

        public TurnService(DayService dayService, OrderService orderService)
        {
            _dayService = dayService;
            _orderService = orderService;
        }

        /// <summary>영업시간이 끝났을 때 아직 수락하지 않은 손님을 돌려보내고 영업을 마친다. 수락한 주문은 마무리할 때까지 기다린다. 매 프레임 호출한다.</summary>
        public void UpdateTurn()
        {
            if (_dayService.ViewModel.State == DayState.LastOrder && _orderService.ViewModel.State == OrderState.Waiting)
            {
                _dayService.CloseShop();
            }
        }

        /// <summary>다음 손님을 부른다. 영업시간이 끝났으면 부르지 않고 영업을 마친다.</summary>
        public void CallNextCustomer()
        {
            if (_dayService.ViewModel.IsTimeOver)
            {
                _dayService.CloseShop();
                return;
            }

            _orderService.CallNextOrder();
        }

        /// <summary>명세서를 확인한 뒤 영업 후 활동을 시작한다. 영업을 마치지 않았으면 false를 반환한다.</summary>
        public bool StartActivity()
        {
            return _dayService.StartActivity();
        }

        /// <summary>영업 후 활동을 마치고 다음 날 영업을 시작해 첫 손님을 부른다. 활동 중이 아니면 false를 반환한다.</summary>
        public bool StartNextDay()
        {
            if (!_dayService.StartNextDay())
            {
                return false;
            }

            _orderService.CallNextOrder();
            return true;
        }
    }
}
