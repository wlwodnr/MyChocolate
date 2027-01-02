using MyChocolate;

// 여러 화면에서 함께 사용하는 기능별 Service를 만들고 보관한다.
// Service는 Awake에서 준비되므로 다른 오브젝트는 Start부터 사용한다.
public class GameServiceManager : SingletonBase<GameServiceManager>
{
    public MelangerService MelangerService { get; private set; }
    public ChocolateService ChocolateService { get; private set; }
    public MoneyService MoneyService { get; private set; }
    public OrderService OrderService { get; private set; }
    public RecipeService RecipeService { get; private set; }
    public DayService DayService { get; private set; }
    public TurnService TurnService { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this)
        {
            return;
        }

        InitMoneyService();
        InitDayService();
        InitRecipeService();
        InitMelangerService();
        InitChocolateService();
        InitOrderService();
        InitTurnService();
    }

    private void InitDayService()
    {
        DayModel dayModel = new DayModel();
        DayViewModel dayViewModel = new DayViewModel(dayModel);

        DayService = new DayService(dayViewModel, MoneyService);
    }

    private void InitRecipeService()
    {
        RecipeService = new RecipeService(DayService.ViewModel);
    }

    private void InitMelangerService()
    {
        MelangerModel melangerModel = new MelangerModel();
        MelangerViewModel melangerViewModel = new MelangerViewModel(melangerModel);

        MelangerService = new MelangerService(melangerViewModel, RecipeService);
    }

    private void InitChocolateService()
    {
        ChocolateModel chocolateModel = new ChocolateModel();
        ChocolateViewModel chocolateViewModel = new ChocolateViewModel(chocolateModel);

        ChocolateService = new ChocolateService(chocolateViewModel, MelangerService, RecipeService);
    }

    private void InitMoneyService()
    {
        MoneyModel moneyModel = new MoneyModel();
        MoneyViewModel moneyViewModel = new MoneyViewModel(moneyModel);

        MoneyService = new MoneyService(moneyViewModel);
    }

    private void InitTurnService()
    {
        TurnService = new TurnService(DayService, OrderService);
    }

    private void InitOrderService()
    {
        OrderModel orderModel = new OrderModel();
        OrderViewModel orderViewModel = new OrderViewModel(orderModel);

        OrderService = new OrderService(orderViewModel, ChocolateService, RecipeService);
    }
}
