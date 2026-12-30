using System.ComponentModel;
using UnityEngine;

namespace MyChocolate
{
    // 롤러와 풀 이펙트만 ContentUI에서 갱신해 배경과 조작부의 배치 재계산을 분리한다.
    public sealed class MelangerContent : UIBase
    {
        [SerializeField] private Animator Animator_Melanger;
        [SerializeField] private GameObject GameObject_Lamp;
        [SerializeField] private RectTransform Transform_Shine;
        private ObjectManager _objects;
        private GameObject _shinePrefab;
        private GameObject _shine;
        private float _shineTime;
        private bool _isLeft;
        private MelangerViewModel _viewModel;

        /// <summary>조작부와 동일한 ViewModel을 구독하고 이펙트 풀을 연결한다.</summary>
        public void Init(MelangerViewModel viewModel, ObjectManager objects, GameObject shinePrefab)
        {
            UnBind();
            _viewModel = viewModel;
            _objects = objects;
            _shinePrefab = shinePrefab;
            if (isActiveAndEnabled)
            {
                Bind();
                UpdateView();
            }
        }

        private void OnEnable()
        {
            if (_viewModel == null)
                return;

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
            ReturnShine();
            _shineTime = 0f;
        }

        private void Bind()
        {
            _viewModel.PropertyChanged += OnPropertyChanged;
        }

        private void UnBind()
        {
            if (_viewModel != null)
            {
                _viewModel.PropertyChanged -= OnPropertyChanged;
            }
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            UpdateView();
        }

        private void UpdateView()
        {
            bool running = _viewModel.State == MelangerState.Running;
            Animator_Melanger.SetGrindingMotion(_viewModel.State, _viewModel.Speed);
            GameObject_Lamp.SetActive(running);
            if (_shine)
            {
                _shine.GetComponent<Animator>().speed = _viewModel.Speed;
            }

            if (!running)
            {
                ReturnShine();
                _shineTime = 0f;
            }
        }

        private void Update()
        {
            if (_viewModel == null || _viewModel.State != MelangerState.Running || !_shinePrefab || !_objects)
                return;

            _shineTime += Time.deltaTime * _viewModel.Speed;
            if (_shine && _shineTime >= 0.64f)
            {
                ReturnShine();
            }

            if (_shineTime < 1.2f)
                return;

            _shineTime = 0f;
            _isLeft = !_isLeft;
            _shine = _objects.Spawn(_shinePrefab, Transform_Shine.position, Quaternion.identity, Transform_Shine);
            if (!_shine)
                return;

            // 도트 한 칸이 4 단위이므로 반짝임이 멜란저와 같은 격자에 놓이는 좌표를 사용한다.
            _shine.transform.localPosition = new Vector3(_isLeft ? -118f : 110f, _isLeft ? 58f : 94f, 0f);
            _shine.GetComponent<Animator>().speed = _viewModel.Speed;
        }

        private void ReturnShine()
        {
            if (_shine && _objects)
            {
                _objects.Despawn(_shine);
            }
            _shine = null;
        }
    }
}
