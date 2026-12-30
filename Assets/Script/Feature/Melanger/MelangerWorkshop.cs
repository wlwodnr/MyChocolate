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
        private const string ShineAddress = "MelangerShine";
        private readonly MelangerService _service = new MelangerService();
        private GameObject _shinePrefab;
        private ResourceManager _resources;
        private ObjectManager _objects;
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

        private async UniTask Init()
        {
            var token = destroyCancellationToken;
            _resources = ResourceManager.Instance;
            _objects = ObjectManager.Instance;
            _screens = UIManager.Instance;
            if (!_resources || !_objects || !_screens)
            {
                Debug.LogError("[MelangerWorkshop] 공용 매니저 연결을 확인하세요.");
                return;
            }

            GameObject shine = await _resources.LoadAsset<GameObject>(ShineAddress);
            if (token.IsCancellationRequested)
            {
                if (_resources && shine)
                {
                    _resources.Release(ShineAddress);
                }
                return;
            }

            if (!_objects || !_screens)
            {
                if (_resources && shine)
                {
                    _resources.Release(ShineAddress);
                }
                return;
            }

            _shinePrefab = shine;
            if (_shinePrefab)
            {
                _objects.Prewarm(_shinePrefab, 1);
            }

            await _screens.OpenMelangerUI(_service, _objects, _shinePrefab);
        }

        private void OnDestroy()
        {
            if (_screens)
            {
                _screens.CloseMelangerUI();
            }

            if (_objects && _shinePrefab)
            {
                _objects.ClearPool(_shinePrefab);
            }

            if (_resources && _shinePrefab)
            {
                _resources.Release(ShineAddress);
            }

            // ResourceManager.Instantiate가 소유한 Addressables 인스턴스 핸들을 반환한다.
            Addressables.ReleaseInstance(gameObject);
        }
    }
}
