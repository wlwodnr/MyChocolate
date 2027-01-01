using System.ComponentModel;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 클릭한 재료는 제자리에 두고, 같은 그림의 Image_Flying만 멜란저로 보낸다.
    public sealed class MelangerIngredient : MonoBehaviour
    {
        // 화면의 도트 한 칸 크기. 움직이는 동안에도 배경과 같은 격자에 맞춘다.
        private const float PixelSize = 4f;

        [SerializeField] private UIButton Button_Ingredient;
        [SerializeField] private Image Image_Icon;
        [SerializeField] private Image Image_Flying;
        // 아래쪽 변이 초콜릿 표면에 놓인 마스크. 이 선보다 내려간 부분은 보이지 않는다.
        [SerializeField] private RectTransform Transform_Bowl;
        // 재료를 클릭할 수 있을 때 그림에 입히는 테두리 머티리얼.
        [SerializeField] private Material Material_Interact;
        [SerializeField] private TextMeshProUGUI Text_Price;
        [SerializeField] private Color _priceColor;
        [SerializeField] private Color _lackColor;
        [SerializeField] private string _ingredientId;
        [SerializeField] private float _jumpHeight = 200f;
        [SerializeField] private float _jumpTime = 0.6f;
        [SerializeField] private float _sinkTime = 0.35f;

        private MelangerService _service;
        private ResourceManager _resources;
        private string _iconAddress;
        private MoneyService _moneyService;
        private IngredientData _data;
        private Sequence _motion;

        /// <summary>재료를 기록할 서비스와 값을 치를 서비스를 연결한다. 해금하지 않은 재료는 가격표까지 함께 숨긴다.</summary>
        public void Init(MelangerService service, MoneyService moneyService)
        {
            // 다시 보이면 OnEnable이 먼저 구독하므로, 숨김 여부를 정한 뒤 구독을 새로 연결한다.
            gameObject.SetActive(service.IsUnlockedIngredient(_ingredientId));
            UnBind();
            _service = service;
            _moneyService = moneyService;
            if (isActiveAndEnabled)
            {
                Bind();
                UpdateView();
            }
        }

        private void Start()
        {
            LoadIcon().Forget();
        }

        private void OnEnable()
        {
            if (_service == null)
            {
                return;
            }

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
            if (_motion == null)
            {
                return;
            }

            // 멜란저에 닿기 전에 화면이 닫히면 재료가 들어가지 않으므로 값을 돌려준다.
            _motion.Kill();
            EndMotion();
            _moneyService.EarnMoney(_data.Price);
        }

        private void OnDestroy()
        {
            if (_resources && _iconAddress != null)
            {
                _resources.Release(_iconAddress);
            }
        }

        private void Bind()
        {
            Button_Ingredient.BindOnClickButtonEvent(OnClickIngredient);
            _moneyService.ViewModel.PropertyChanged += OnPropertyChanged;
            _service.ViewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_service == null)
            {
                return;
            }

            Button_Ingredient.UnBindOnClickButtonEvent(OnClickIngredient);
            _moneyService.ViewModel.PropertyChanged -= OnPropertyChanged;
            _service.ViewModel.PropertyChanged -= OnPropertyChanged;
        }

        private async UniTask LoadIcon()
        {
            var token = destroyCancellationToken;
            IngredientData data = GameDataManager.Instance.GetData<IngredientData>(_ingredientId);
            if (data == null)
            {
                Debug.LogError($"[MelangerIngredient] 재료 데이터를 확인하세요: {_ingredientId}");
                return;
            }

            ResourceManager resources = ResourceManager.Instance;
            Sprite icon = await resources.LoadAsset<Sprite>(data.IconAddress);
            if (!icon)
            {
                return;
            }

            if (token.IsCancellationRequested)
            {
                if (resources)
                {
                    resources.Release(data.IconAddress);
                }
                return;
            }

            _resources = resources;
            _iconAddress = data.IconAddress;
            Image_Icon.sprite = icon;
            Image_Flying.sprite = icon;
            Image_Icon.enabled = true;
            _data = data;
            if (_service != null && isActiveAndEnabled)
            {
                UpdateView();
            }
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            UpdateView();
        }

        // 지금 클릭할 수 있는 재료에만 테두리를 표시하고, 살 수 없으면 가격의 색을 바꾼다.
        private void UpdateView()
        {
            if (_data == null)
            {
                return;
            }

            bool canBuy = _service.CanBuyIngredient(_data);
            Image_Icon.material = canBuy && _motion == null ? Material_Interact : null;
            Text_Price.text = _data.Price.ToString();
            Text_Price.color = canBuy ? _priceColor : _lackColor;
        }

        private void OnClickIngredient()
        {
            if (_data == null || _motion != null || !_service.BuyIngredient(_data))
            {
                return;
            }

            PlayMotion();
            UpdateView();
        }

        private void PlayMotion()
        {
            Transform flying = Image_Flying.transform;
            float halfHeight = Image_Flying.rectTransform.rect.height * 0.5f;
            Vector3 bowlTop = Transform_Bowl.localPosition + Vector3.up * halfHeight;

            flying.SetParent(transform.parent, false);
            flying.localPosition = transform.localPosition;
            Image_Flying.enabled = true;

            _motion = DOTween.Sequence();
            _motion.Append(flying.DOLocalJump(bowlTop, _jumpHeight, 1, _jumpTime).SetEase(Ease.Linear));
            _motion.AppendCallback(EnterBowl);
            _motion.Append(flying.DOLocalMoveY(-halfHeight, _sinkTime).SetEase(Ease.OutQuad));
            _motion.OnUpdate(SnapToPixel);
            _motion.OnComplete(AddToMelanger);
        }

        private void EnterBowl()
        {
            Image_Flying.transform.SetParent(Transform_Bowl, true);
        }

        private void SnapToPixel()
        {
            Vector3 position = Image_Flying.transform.localPosition;
            position.x = Mathf.Round(position.x / PixelSize) * PixelSize;
            position.y = Mathf.Round(position.y / PixelSize) * PixelSize;
            Image_Flying.transform.localPosition = position;
        }

        private void AddToMelanger()
        {
            EndMotion();
            UpdateView();
            _service.AddIngredient(_ingredientId);
        }

        private void EndMotion()
        {
            Image_Flying.enabled = false;
            _motion = null;
        }
    }
}
