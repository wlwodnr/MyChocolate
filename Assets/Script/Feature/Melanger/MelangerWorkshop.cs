using System.ComponentModel;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace MyChocolate
{
    public sealed class MelangerWorkshop : MonoBehaviour
    {
        private const string ScenePath = "Assets/Scenes/MelangerDemo.unity";
        private const string WorkshopAddress = "MelangerWorkshop";
        private MelangerService _service;
        private DayService _dayService;
        private OrderService _orderService;
        private ResourceManager _resources;
        private UIManager _screens;

        // 씬에는 사용자가 연결한 ManagerContainer와 카메라만 둔다.
        // 도메인 리로드를 꺼도 씬 로드 콜백이 중복되지 않도록 다시 등록한다.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BindScene()
        {
            SceneManager.sceneLoaded -= OnLoadScene;
            SceneManager.sceneLoaded += OnLoadScene;
        }

        private static void OnLoadScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.path != ScenePath)
            {
                return;
            }

            ResourceManager resources = ResourceManager.Instance;
            if (!resources || resources.gameObject.scene != scene)
            {
                Debug.LogError("[MelangerWorkshop] 해당 씬의 ManagerContainer를 확인하세요.");
                return;
            }

            CreateWorkshop(resources).Forget();
        }

        private static async UniTask CreateWorkshop(ResourceManager resources)
        {
            var token = resources.destroyCancellationToken;
            // 매니저의 자식으로 생성하면 비동기 로딩 중 활성 씬이 바뀌어도 소유 씬을 유지한다.
            GameObject workshop = await resources.Instantiate(WorkshopAddress, resources.transform);
            if (!workshop)
            {
                return;
            }

            if (token.IsCancellationRequested || !workshop.TryGetComponent<MelangerWorkshop>(out var controller))
            {
                Addressables.ReleaseInstance(workshop);
                return;
            }
        }

        private void Start()
        {
            Init().Forget();
        }

        private void Update()
        {
            if (_service == null)
            {
                return;
            }

            _service.Grind(Time.deltaTime);
            _dayService.UpdateTime(Time.deltaTime);
            if (_dayService.ViewModel.State == DayState.LastOrder)
            {
                _orderService.SendWaitingCustomer();
            }
        }

        private async UniTask Init()
        {
            _resources = ResourceManager.Instance;
            _screens = UIManager.Instance;
            GameServiceManager services = GameServiceManager.Instance;
            SaveManager saveManager = SaveManager.Instance;
            if (!_resources || !_screens || !services || !saveManager)
            {
                Debug.LogError("[MelangerWorkshop] 공용 매니저 연결을 확인하세요.");
                return;
            }

            _service = services.MelangerService;
            _dayService = services.DayService;
            _dayService.ViewModel.PropertyChanged += OnPropertyChanged;
            _orderService = services.OrderService;

            // 날짜에 따라 해금한 레시피와 주문이 달라지므로 첫 손님을 부르기 전에 불러온다.
            SaveData saveData = saveManager.LoadGame();
            services.MoneyService.LoadMoney(saveData.Money);
            _dayService.LoadDay(saveData.Day);
            _orderService.CallNextOrder();
            var token = destroyCancellationToken;
            await _screens.OpenMoneyUI(services.MoneyService);
            if (token.IsCancellationRequested)
            {
                return;
            }

            // 게임은 손님이 찾아오는 계산대에서 시작한다.
            await _screens.MoveToShop();
            if (token.IsCancellationRequested)
            {
                return;
            }

            // 계산대가 보인 뒤부터 영업시간이 흐른다.
            _dayService.OpenShop();
            await _screens.OpenDayUI(_dayService);
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(DayViewModel.State) && _dayService.ViewModel.State == DayState.Closed)
            {
                GameServiceManager services = GameServiceManager.Instance;
                _screens.OpenDayEndUI(_dayService.ViewModel, _orderService, services.RecipeService, services.MoneyService).Forget();
            }
        }

        private void OnDestroy()
        {
            if (_dayService != null)
            {
                _dayService.ViewModel.PropertyChanged -= OnPropertyChanged;
            }

            if (_screens)
            {
                _screens.CloseMelangerUI();
                _screens.CloseShopUI();
                _screens.CloseUI(UIRootType.MainUI, UIType.MoneyView);
                _screens.CloseUI(UIRootType.MainUI, UIType.DayView);
                _screens.CloseUI(UIRootType.PopupUI, UIType.DayEndView);
            }

            // ResourceManager.Instantiate가 소유한 Addressables 인스턴스 핸들을 반환한다.
            Addressables.ReleaseInstance(gameObject);
        }
    }
}
