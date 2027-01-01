using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace MyChocolate
{
    // 문 쪽에서 걸어와 계산대 앞에 서는 손님. 몸의 아래쪽은 부모의 마스크가 조리대 높이에서 가린다.
    public sealed class ShopCustomer : MonoBehaviour
    {
        // CustomerData의 주소에서 불러온 손님 한 명의 표정.
        private sealed class CustomerSkin
        {
            public Sprite Sprite_Idle;
            public Sprite Sprite_Blink;
            public Sprite Sprite_Happy;
            public Sprite Sprite_Sad;
            public Sprite Sprite_Sulky;
        }

        // 화면의 도트 한 칸 크기. 움직이는 동안에도 배경과 같은 격자에 맞춘다.
        private const float PixelSize = 4f;

        [SerializeField] private Image Image_Customer;
        [SerializeField] private float _doorPosition;
        [SerializeField] private float _counterPosition;
        [SerializeField] private float _walkTime = 0.8f;
        [SerializeField] private float _openEyesTime = 2.6f;
        [SerializeField] private float _closeEyesTime = 0.12f;

        private readonly Dictionary<string, CustomerSkin> _skins = new Dictionary<string, CustomerSkin>();
        private readonly List<string> _loadedAddresses = new List<string>();
        private ResourceManager _resources;
        private bool _isLoaded;
        private string _customerId;
        private CustomerSkin _skin;
        private Sequence _walk;
        private Sequence _blink;

        /// <summary>손님이 계산대 앞에 도착해 서 있는지 여부.</summary>
        public bool IsArrived { get; private set; }

        public event Action OnArriveCustomer;

        private void Start()
        {
            LoadSkins().Forget();
        }

        private void OnEnable()
        {
            if (_isLoaded && _customerId != null && !IsArrived)
            {
                PlayWalk();
            }
        }

        private void OnDisable()
        {
            _walk.Kill();
            _blink.Kill();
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

        /// <summary>서 있던 손님을 내보내고 새 손님을 부른다. 도착하면 OnArriveCustomer로 알린다.</summary>
        public void CallCustomer(string customerId)
        {
            _customerId = customerId;
            IsArrived = false;
            if (_isLoaded && isActiveAndEnabled)
            {
                PlayWalk();
            }
        }

        /// <summary>서 있는 손님의 표정을 바꾼다. 기본 표정일 때만 눈을 깜빡인다.</summary>
        public void ShowFace(CustomerFace face)
        {
            _blink.Kill();
            if (face == CustomerFace.Happy)
            {
                Image_Customer.sprite = _skin.Sprite_Happy;
            }
            else if (face == CustomerFace.Sad)
            {
                Image_Customer.sprite = _skin.Sprite_Sad;
            }
            else if (face == CustomerFace.Sulky)
            {
                Image_Customer.sprite = _skin.Sprite_Sulky;
            }
            else
            {
                PlayBlink();
            }
        }

        private async UniTask LoadSkins()
        {
            var token = destroyCancellationToken;
            _resources = ResourceManager.Instance;
            foreach (CustomerData data in GameDataManager.Instance.GetAllData<CustomerData>())
            {
                CustomerSkin skin = new CustomerSkin();
                skin.Sprite_Idle = await LoadSprite(data.IdleAddress);
                skin.Sprite_Blink = await LoadSprite(data.BlinkAddress);
                skin.Sprite_Happy = await LoadSprite(data.HappyAddress);
                skin.Sprite_Sad = await LoadSprite(data.SadAddress);
                skin.Sprite_Sulky = await LoadSprite(data.SulkyAddress);
                if (token.IsCancellationRequested)
                    return;

                _skins.Add(data.Id, skin);
            }

            _isLoaded = true;
            if (_customerId != null && isActiveAndEnabled)
            {
                PlayWalk();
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

        private void PlayWalk()
        {
            if (!_skins.ContainsKey(_customerId))
            {
                Debug.LogError($"[ShopCustomer] 손님 데이터를 확인하세요: {_customerId}");
                return;
            }

            _walk.Kill();
            _blink.Kill();
            _walk = DOTween.Sequence();
            if (Image_Customer.enabled)
            {
                _walk.Append(Image_Customer.transform.DOLocalMoveX(_doorPosition, _walkTime).SetEase(Ease.Linear));
            }
            _walk.AppendCallback(EnterShop);
            _walk.Append(Image_Customer.transform.DOLocalMoveX(_counterPosition, _walkTime).SetEase(Ease.Linear));
            _walk.OnUpdate(SnapToPixel);
            _walk.OnComplete(EndWalk);
        }

        private void EnterShop()
        {
            _skin = _skins[_customerId];
            Vector3 position = Image_Customer.transform.localPosition;
            position.x = _doorPosition;
            Image_Customer.transform.localPosition = position;
            Image_Customer.sprite = _skin.Sprite_Idle;
            Image_Customer.enabled = true;
        }

        private void SnapToPixel()
        {
            Vector3 position = Image_Customer.transform.localPosition;
            position.x = Mathf.Round(position.x / PixelSize) * PixelSize;
            Image_Customer.transform.localPosition = position;
        }

        private void EndWalk()
        {
            IsArrived = true;
            OnArriveCustomer?.Invoke();
        }

        private void PlayBlink()
        {
            OpenEyes();
            _blink = DOTween.Sequence();
            _blink.AppendInterval(_openEyesTime);
            _blink.AppendCallback(CloseEyes);
            _blink.AppendInterval(_closeEyesTime);
            _blink.AppendCallback(OpenEyes);
            _blink.SetLoops(-1);
        }

        private void OpenEyes()
        {
            Image_Customer.sprite = _skin.Sprite_Idle;
        }

        private void CloseEyes()
        {
            Image_Customer.sprite = _skin.Sprite_Blink;
        }
    }
}
