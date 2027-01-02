using System.ComponentModel;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace MyChocolate
{
    // 손님의 주문을 받고 초콜릿을 건네는 계산대의 조작 화면.
    public sealed class ShopView : UIBase
    {
        [SerializeField] private UIButton Button_Accept;
        // 주문을 이해하지 못했을 때 다시 묻는 버튼.
        [SerializeField] private UIButton Button_Ask;
        [SerializeField] private UIButton Button_Next;
        [SerializeField] private ShopCustomer Customer_Current;
        [SerializeField] private GameObject GameObject_Bubble;
        [SerializeField] private TextMeshProUGUI Text_Line;
        // 초콜릿을 건넨 뒤 말풍선에 함께 보여 주는 보상.
        [SerializeField] private GameObject GameObject_Reward;
        [SerializeField] private TextMeshProUGUI Text_Reward;

        private OrderService _service;
        private OrderViewModel _viewModel;
        private DayViewModel _dayViewModel;

        /// <summary>주문을 받고 완료할 서비스와 영업시간의 표시 데이터를 연결한다. 이미 연결했으면 다시 연결하지 않는다.</summary>
        public void Init(OrderService service, DayViewModel dayViewModel)
        {
            if (_service == service)
            {
                return;
            }

            UnBind();
            _service = service;
            _viewModel = service.ViewModel;
            _dayViewModel = dayViewModel;
            Customer_Current.CallCustomer(_viewModel.Order.CustomerId);
            if (isActiveAndEnabled)
            {
                Bind();
                UpdateView();
            }
        }

        private void OnEnable()
        {
            if (_viewModel == null)
            {
                return;
            }

            Bind();
            UpdateView();
        }

        private void OnDisable()
        {
            UnBind();
        }

        private void Bind()
        {
            Button_Accept.BindOnClickButtonEvent(OnClickAccept);
            Button_Ask.BindOnClickButtonEvent(OnClickAsk);
            Button_Next.BindOnClickButtonEvent(OnClickNext);
            Customer_Current.OnArriveCustomer += UpdateView;
            _viewModel.PropertyChanged += OnPropertyChanged;
            _dayViewModel.PropertyChanged += OnChangeDay;
        }

        private void UnBind()
        {
            if (_viewModel == null)
            {
                return;
            }

            Button_Accept.UnBindOnClickButtonEvent(OnClickAccept);
            Button_Ask.UnBindOnClickButtonEvent(OnClickAsk);
            Button_Next.UnBindOnClickButtonEvent(OnClickNext);
            Customer_Current.OnArriveCustomer -= UpdateView;
            _viewModel.PropertyChanged -= OnPropertyChanged;
            _dayViewModel.PropertyChanged -= OnChangeDay;
        }

        private void OnClickAccept()
        {
            if (!_service.AcceptOrder())
            {
                return;
            }

            UIManager.Instance.MoveToWorkshop().Forget();
        }

        private void OnClickAsk()
        {
            _service.AskOrder();
        }

        private void OnClickNext()
        {
            GameServiceManager.Instance.TurnService.CallNextCustomer();
        }

        private void OnChangeDay(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(DayViewModel.State))
            {
                UpdateNextButton();
            }
        }

        // 영업시간이 끝났으면 다음 손님 대신 영업을 마치는 버튼이 된다.
        private void UpdateNextButton()
        {
            Button_Next.ChangeButtonText(_dayViewModel.IsTimeOver ? "영업 종료" : "다음 손님");
        }

        private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(OrderViewModel.Order))
            {
                Customer_Current.CallCustomer(_viewModel.Order.CustomerId);
            }

            UpdateView();
        }

        // 손님이 걸어오는 동안에는 말풍선과 버튼을 모두 숨긴다.
        private void UpdateView()
        {
            bool isArrived = Customer_Current.IsArrived;
            OrderState state = _viewModel.State;
            GameObject_Bubble.SetActive(isArrived);
            Button_Accept.gameObject.SetActive(isArrived && state == OrderState.Waiting);
            Button_Ask.gameObject.SetActive(isArrived && state == OrderState.Waiting && !_viewModel.IsAsked);
            Button_Next.gameObject.SetActive(isArrived && state == OrderState.Served);
            UpdateNextButton();
            if (isArrived)
            {
                UpdateCustomer();
            }
        }

        private void UpdateCustomer()
        {
            bool isServed = _viewModel.State == OrderState.Served;
            GameObject_Reward.SetActive(isServed);
            if (!isServed)
            {
                Text_Line.text = _viewModel.Text;
                Customer_Current.ShowFace(_viewModel.IsAsked ? CustomerFace.Sulky : CustomerFace.Idle);
                return;
            }

            CustomerData customer = GameDataManager.Instance.GetData<CustomerData>(_viewModel.Order.CustomerId);
            Text_Line.text = _viewModel.IsSatisfied ? customer.HappyText : customer.SadText;
            Text_Reward.text = "+" + _viewModel.EarnedMoney;
            Customer_Current.ShowFace(_viewModel.IsSatisfied ? CustomerFace.Happy : CustomerFace.Sad);
        }
    }
}
