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
                return;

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
                return;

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
                return;

            _service.Grind(Time.deltaTime);
        }

        private async UniTask Init()
        {
            _resources = ResourceManager.Instance;
            _screens = UIManager.Instance;
            GameServiceManager services = GameServiceManager.Instance;
            if (!_resources || !_screens || !services)
            {
                Debug.LogError("[MelangerWorkshop] 공용 매니저 연결을 확인하세요.");
                return;
            }

            _service = services.MelangerService;
            await _screens.OpenMelangerUI(_service, services.ChocolateService);
        }

        private void OnDestroy()
        {
            if (_screens)
            {
                _screens.CloseMelangerUI();
                _screens.CloseShopUI();
            }

            // ResourceManager.Instantiate가 소유한 Addressables 인스턴스 핸들을 반환한다.
            Addressables.ReleaseInstance(gameObject);
        }
    }
}
