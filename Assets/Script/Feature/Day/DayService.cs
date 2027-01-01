using UnityEngine;

namespace MyChocolate
{
    // 날짜와 영업시간을 관리하고, 시간이 끝나면 그날 영업을 마친다.
    public sealed class DayService
    {
        // DayData에서 사용하는 영업 설정의 Id.
        private const string DayDataId = "Default";

        private readonly MoneyService _moneyService;

        public DayViewModel ViewModel { get; }

        public DayService(DayViewModel viewModel, MoneyService moneyService)
        {
            ViewModel = viewModel;
            _moneyService = moneyService;
        }

        /// <summary>저장한 날짜로 되돌린다. 영업을 시작하기 전에 호출한다. 이미 영업을 시작했으면 false를 반환한다.</summary>
        public bool LoadDay(int day)
        {
            return ViewModel.LoadDay(day);
        }

        /// <summary>오늘 영업을 시작하고 시간을 흐르게 한다. 이미 영업 중이면 false를 반환한다.</summary>
        public bool OpenShop()
        {
            DayData data = GameDataManager.Instance.GetData<DayData>(DayDataId);
            if (data == null || data.OpenTime <= 0f)
            {
                Debug.LogError("[DayService] DayData의 영업시간을 확인하세요.");
                return false;
            }

            return ViewModel.OpenShop(data.OpenTime, _moneyService.ViewModel.Money);
        }

        /// <summary>영업시간을 흘려보낸다. 시간이 끝나면 새 손님을 받지 않는다. 매 프레임 호출한다.</summary>
        public void UpdateTime(float deltaTime)
        {
            if (!ViewModel.SpendTime(deltaTime) || ViewModel.RemainTime > 0f)
            {
                return;
            }

            ViewModel.ChangeState(DayState.LastOrder);
        }

        /// <summary>남은 영업시간을 한 번에 흘려보낸다. 편집 툴에서 마감을 확인할 때 사용한다.</summary>
        public void EndTime()
        {
            UpdateTime(ViewModel.RemainTime);
        }

        /// <summary>오늘 영업을 마친다. 영업시간이 아직 남았거나 이미 마쳤으면 false를 반환한다.</summary>
        public bool CloseShop()
        {
            if (ViewModel.State != DayState.LastOrder)
            {
                return false;
            }

            return ViewModel.ChangeState(DayState.Closed);
        }

        /// <summary>초콜릿을 판매한 손님 한 명과 받은 재화를 오늘의 기록에 더한다. 영업 중이 아니면 false를 반환한다.</summary>
        public bool AddSale(int money)
        {
            return ViewModel.AddSale(money);
        }

        /// <summary>다음 날로 넘어가 진행 상태를 저장하고 영업을 시작한다. 영업을 마치지 않았으면 false를 반환한다.</summary>
        public bool StartNextDay()
        {
            if (!ViewModel.MoveToNextDay())
            {
                return false;
            }

            SaveManager.Instance.SaveGame(ViewModel.Day, _moneyService.ViewModel.Money);
            return OpenShop();
        }
    }
}
