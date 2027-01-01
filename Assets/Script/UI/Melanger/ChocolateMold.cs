using System;
using System.Collections.Generic;
using System.ComponentModel;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 몰드를 클릭하면 멜란저의 내용물을 부어 굳힌 뒤 완성된 초콜릿을 판 위에 쌓는다.
    public sealed class ChocolateMold : MonoBehaviour
    {
        // ChocolateData의 주소에서 불러온 초콜릿 한 종류의 그림.
        private sealed class ChocolateSkin
        {
            public Sprite Sprite_Bar;
            public Sprite Sprite_Mold;
            public Sprite Sprite_Drop;
        }

        // 화면의 도트 한 칸 크기. 움직이는 동안에도 배경과 같은 격자에 맞춘다.
        private const float PixelSize = 4f;

        [SerializeField] private UIButton Button_Mold;
        [SerializeField] private Image Image_Mold;
        [SerializeField] private Image Image_Drop;
        [SerializeField] private Image Image_Flying;
        [SerializeField] private Image Image_Shine;
        [SerializeField] private Animator Animator_Shine;
        // 판 위에 아래부터 쌓이는 초콜릿. 더 많이 만들면 최근 것만 보이고 개수는 글자로 알린다.
        [SerializeField] private List<Image> List_Chocolate;
        [SerializeField] private TextMeshProUGUI Text_Count;
        [SerializeField] private Sprite Sprite_Empty;
        [SerializeField] private Sprite Sprite_Ready;
        // 멜란저에서 내용물이 떠오르는 위치.
        [SerializeField] private Vector2 _pourPosition;
        [SerializeField] private float _pourHeight = 120f;
        [SerializeField] private float _pourTime = 0.4f;
        [SerializeField] private float _hardenTime = 0.35f;
        [SerializeField] private float _popHeight = 80f;
        [SerializeField] private float _popTime = 0.35f;
        // 놓인 초콜릿의 가운데에서 반짝임까지의 거리와 한 번 반짝이는 시간.
        [SerializeField] private Vector3 _shineOffset = new Vector3(-50f, 22f, 0f);
        [SerializeField] private float _shineTime = 0.6f;

        private readonly Dictionary<string, ChocolateSkin> _skins = new Dictionary<string, ChocolateSkin>();
        private readonly List<string> _loadedAddresses = new List<string>();
        private ResourceManager _resources;
        private bool _isLoaded;
        private MelangerViewModel _melangerViewModel;
        private ChocolateService _service;
        private ChocolateSkin _skin;
        private Sequence _motion;
        private Tween _shine;

        // 완성된 초콜릿이 판에 놓였을 때 ChocolateData의 Id를 알린다.
        public event Action<string> OnLandChocolate;

        // 재료가 모자란 채로 몰드를 클릭했을 때 알린다.
        public event Action OnLackIngredient;

        /// <summary>완성 여부를 확인할 멜란저와 초콜릿을 만들 서비스를 연결한다.</summary>
        public void Init(MelangerViewModel melangerViewModel, ChocolateService service)
        {
            UnBind();
            _melangerViewModel = melangerViewModel;
            _service = service;
            if (isActiveAndEnabled)
            {
                Bind();
                UpdateView();
            }
        }

        private void Start()
        {
            LoadSkins().Forget();
        }

        private void OnEnable()
        {
            if (_service == null)
                return;

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
            _motion.Kill();
            _motion = null;
            Image_Drop.enabled = false;
            Image_Flying.enabled = false;
            _shine.Kill();
            HideShine();
        }

        private void OnDestroy()
        {
            if (!_resources)
                return;

            foreach (string address in _loadedAddresses)
            {
                _resources.Release(address);
            }
        }

        private async UniTask LoadSkins()
        {
            var token = destroyCancellationToken;
            _resources = ResourceManager.Instance;
            foreach (ChocolateData data in GameDataManager.Instance.GetAllData<ChocolateData>())
            {
                ChocolateSkin skin = new ChocolateSkin();
                skin.Sprite_Bar = await LoadSprite(data.BarAddress);
                skin.Sprite_Mold = await LoadSprite(data.MoldAddress);
                skin.Sprite_Drop = await LoadSprite(data.DropAddress);
                if (token.IsCancellationRequested)
                    return;

                _skins.Add(data.Id, skin);
            }

            _isLoaded = true;
            if (_service != null && isActiveAndEnabled)
            {
                UpdateView();
            }
        }

        private async UniTask<Sprite> LoadSprite(string address)
        {
            var token = destroyCancellationToken;
            if (token.IsCancellationRequested)
                return null;

            ResourceManager resources = _resources;
            Sprite sprite = await resources.LoadAsset<Sprite>(address);
            if (!sprite)
                return null;

            // 불러오는 동안 화면이 사라졌으면 OnDestroy가 이미 지나갔으므로 바로 반환한다.
            if (token.IsCancellationRequested)
            {
                if (resources)
                {
                    resources.Release(address);
                }
                return null;
            }

            _loadedAddresses.Add(address);
            return sprite;
        }

        private void Bind()
        {
            Button_Mold.BindOnClickButtonEvent(OnClickMold);
            _melangerViewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_service == null)
                return;

            Button_Mold.UnBindOnClickButtonEvent(OnClickMold);
            _melangerViewModel.PropertyChanged -= OnPropertyChanged;
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(MelangerViewModel.Ingredients) && _motion == null)
            {
                UpdateMold();
            }
        }

        private void OnClickMold()
        {
            if (!_isLoaded || _motion != null)
                return;

            if (!_service.HasEnoughIngredients)
            {
                OnLackIngredient?.Invoke();
                return;
            }

            if (_service.MakeChocolate())
            {
                PlayMotion();
            }
        }

        // 초콜릿은 이미 기록했으므로 움직임이 중간에 끊겨도 개수는 유지된다.
        private void PlayMotion()
        {
            int count = _service.ViewModel.Chocolates.Count;
            int slot = Mathf.Min(count, List_Chocolate.Count) - 1;
            Vector3 moldPosition = Image_Mold.transform.localPosition;
            Vector3 slotPosition = List_Chocolate[slot].transform.localPosition;

            _skin = _skins[_service.ViewModel.Chocolates[count - 1]];
            Image_Mold.sprite = Sprite_Empty;
            Image_Drop.sprite = _skin.Sprite_Drop;
            Image_Drop.transform.localPosition = _pourPosition;
            Image_Drop.enabled = true;
            Image_Flying.sprite = _skin.Sprite_Bar;
            Image_Flying.transform.localPosition = moldPosition;

            _motion = DOTween.Sequence();
            _motion.Append(Image_Drop.transform.DOLocalJump(moldPosition, _pourHeight, 1, _pourTime).SetEase(Ease.Linear));
            _motion.AppendCallback(FillMold);
            _motion.AppendInterval(_hardenTime);
            _motion.AppendCallback(PopChocolate);
            _motion.Append(Image_Flying.transform.DOLocalJump(slotPosition, _popHeight, 1, _popTime).SetEase(Ease.Linear));
            _motion.OnUpdate(SnapToPixel);
            _motion.OnComplete(EndMotion);
        }

        private void FillMold()
        {
            Image_Drop.enabled = false;
            Image_Mold.sprite = _skin.Sprite_Mold;
        }

        private void PopChocolate()
        {
            Image_Mold.sprite = Sprite_Empty;
            Image_Flying.enabled = true;
        }

        private void SnapToPixel()
        {
            SnapToPixel(Image_Drop.transform);
            SnapToPixel(Image_Flying.transform);
        }

        private void SnapToPixel(Transform target)
        {
            Vector3 position = target.localPosition;
            position.x = Mathf.Round(position.x / PixelSize) * PixelSize;
            position.y = Mathf.Round(position.y / PixelSize) * PixelSize;
            target.localPosition = position;
        }

        private void EndMotion()
        {
            _motion = null;
            Image_Flying.enabled = false;
            UpdateView();
            PlayShine();

            IReadOnlyList<string> chocolates = _service.ViewModel.Chocolates;
            OnLandChocolate?.Invoke(chocolates[chocolates.Count - 1]);
        }

        // 초콜릿이 판에 놓인 순간에 한 번만 반짝인다.
        private void PlayShine()
        {
            _shine.Kill();
            Image_Shine.transform.localPosition = Image_Flying.transform.localPosition + _shineOffset;
            Image_Shine.enabled = true;
            Animator_Shine.enabled = true;
            Animator_Shine.Play("Shine", 0, 0f);
            _shine = DOVirtual.DelayedCall(_shineTime, HideShine, false);
        }

        private void HideShine()
        {
            Image_Shine.enabled = false;
            Animator_Shine.enabled = false;
        }

        private void UpdateView()
        {
            UpdateMold();
            UpdateChocolates();
        }

        private void UpdateMold()
        {
            Image_Mold.sprite = _service.CanMakeChocolate ? Sprite_Ready : Sprite_Empty;
        }

        private void UpdateChocolates()
        {
            if (!_isLoaded)
                return;

            IReadOnlyList<string> chocolates = _service.ViewModel.Chocolates;
            int first = Mathf.Max(0, chocolates.Count - List_Chocolate.Count);
            for (int i = 0; i < List_Chocolate.Count; i++)
            {
                bool isVisible = first + i < chocolates.Count;
                List_Chocolate[i].enabled = isVisible;
                if (isVisible)
                {
                    List_Chocolate[i].sprite = _skins[chocolates[first + i]].Sprite_Bar;
                }
            }

            Text_Count.gameObject.SetActive(chocolates.Count > 0);
            Text_Count.text = chocolates.Count + "개";
        }
    }
}
