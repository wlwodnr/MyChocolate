using Cysharp.Threading.Tasks;
using DG.Tweening;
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
        [SerializeField] private string _ingredientId;
        [SerializeField] private float _jumpHeight = 200f;
        [SerializeField] private float _jumpTime = 0.6f;
        [SerializeField] private float _sinkTime = 0.35f;

        private MelangerService _service;
        private ResourceManager _resources;
        private string _iconAddress;
        private Sequence _motion;

        /// <summary>재료가 멜란저에 들어갔을 때 기록할 서비스를 연결한다.</summary>
        public void Init(MelangerService service)
        {
            _service = service;
        }

        private void Start()
        {
            LoadIcon().Forget();
        }

        private void OnEnable()
        {
            Button_Ingredient.BindOnClickButtonEvent(OnClickIngredient);
        }

        private void OnDisable()
        {
            Button_Ingredient.UnBindOnClickButtonEvent(OnClickIngredient);
            _motion.Kill();
            EndMotion();
        }

        private void OnDestroy()
        {
            if (_resources && _iconAddress != null)
            {
                _resources.Release(_iconAddress);
            }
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
                return;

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
        }

        private void OnClickIngredient()
        {
            if (_service == null || _motion != null)
                return;

            PlayMotion();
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
            _service.AddIngredient(_ingredientId);
        }

        private void EndMotion()
        {
            Image_Flying.enabled = false;
            _motion = null;
        }
    }
}
