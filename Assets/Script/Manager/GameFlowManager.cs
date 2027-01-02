using System.ComponentModel;
using Cysharp.Threading.Tasks;
using MyChocolate;
using UnityEngine;

// 게임을 시작하고, 매 프레임 Service에 시간을 전달하며, 하루의 단계에 맞는 화면을 연다.
// 다음 단계로 넘어가는 조건은 TurnService가, 가격과 주문 같은 규칙은 각 Service와 TradeManager가 정한다.
// Service는 이 매니저를 호출하지 않고 상태만 바꾸며, 여기에서 그 알림을 받아 화면을 연다.
public class GameFlowManager : SingletonBase<GameFlowManager>
{
    private UIManager _uiManager;
    private MelangerService _melangerService;
    private DayService _dayService;
    private TurnService _turnService;

    private void Start()
    {
        StartGame().Forget();
    }

    private void Update()
    {
        if (_dayService == null)
        {
            return;
        }

        _melangerService.Grind(Time.deltaTime);
        _dayService.UpdateTime(Time.deltaTime);
        _turnService.UpdateTurn();
    }

    protected override void OnDestroy()
    {
        if (_dayService != null)
        {
            _dayService.ViewModel.PropertyChanged -= OnPropertyChanged;
        }

        base.OnDestroy();
    }

    private async UniTask StartGame()
    {
        _uiManager = UIManager.Instance;
        GameServiceManager services = GameServiceManager.Instance;
        if (!_uiManager || !services || !ResourceManager.Instance || !SaveManager.Instance || !TradeManager.Instance)
        {
            Debug.LogError("[GameFlowManager] 공용 매니저 연결을 확인하세요.");
            return;
        }

        _melangerService = services.MelangerService;
        _dayService = services.DayService;
        _turnService = services.TurnService;

        // 날짜에 따라 해금한 레시피와 주문이 달라지므로 첫 손님을 부르기 전에 불러온다.
        _dayService.LoadDay();
        _dayService.ViewModel.PropertyChanged += OnPropertyChanged;
        services.OrderService.CallNextOrder();
        var token = destroyCancellationToken;
        await _uiManager.OpenMoneyUI(services.MoneyService);
        if (token.IsCancellationRequested)
        {
            return;
        }

        // 게임은 손님이 찾아오는 계산대에서 시작한다.
        await _uiManager.MoveToShop();
        if (token.IsCancellationRequested)
        {
            return;
        }

        await _uiManager.OpenDayUI(_dayService);
        if (token.IsCancellationRequested)
        {
            return;
        }

        // 영업을 마치고 저장했으면 영업 종료 화면부터 이어서 시작한다.
        if (_dayService.ViewModel.State == DayState.Closed)
        {
            OpenDayEnd();
            return;
        }

        // 계산대가 보인 뒤부터 영업시간이 흐른다.
        _dayService.OpenShop();
    }

    private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(DayViewModel.State) && _dayService.ViewModel.State == DayState.Closed)
        {
            OpenDayEnd();
        }
    }

    private void OpenDayEnd()
    {
        GameServiceManager services = GameServiceManager.Instance;
        _uiManager.OpenDayEndUI(_dayService.ViewModel, _turnService, services.RecipeService, services.MoneyService).Forget();
    }
}
