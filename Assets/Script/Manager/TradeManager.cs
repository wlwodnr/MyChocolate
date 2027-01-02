using MyChocolate;
using UnityEngine;

// 재료를 사고 초콜릿을 파는 거래를 맡는다. 거래 결과는 각 기능의 Service에 기록한다.
// OrderService가 이 매니저를 사용하므로 여기에서는 OrderService를 사용하지 않는다.
public class TradeManager : SingletonBase<TradeManager>
{
    private MoneyService _moneyService;
    private MelangerService _melangerService;
    private ChocolateService _chocolateService;
    private RecipeService _recipeService;
    private DayService _dayService;
    // 값을 치렀지만 아직 멜란저에 들어가지 않은 재료의 개수.
    private int _incomingAmount;

    private void Start()
    {
        GameServiceManager services = GameServiceManager.Instance;
        if (!services)
        {
            Debug.LogError("[TradeManager] GameServiceManager 연결을 확인하세요.");
            return;
        }

        _moneyService = services.MoneyService;
        _melangerService = services.MelangerService;
        _chocolateService = services.ChocolateService;
        _recipeService = services.RecipeService;
        _dayService = services.DayService;
    }

    /// <summary>재료를 살 수 있는지 확인한다. 해금하지 않은 재료는 살 수 없다. 사고 나서 초콜릿 하나를 완성할 재화가 남지 않으면 살 수 없다.</summary>
    public bool CanBuyIngredient(IngredientData data)
    {
        if (!_recipeService.IsUnlockedIngredient(data.Id) || !_moneyService.CanSpendMoney(data.Price))
        {
            return false;
        }

        // 넣은 재료는 되돌릴 수 없으므로, 모자란 개수를 가장 싼 재료로 채울 재화는 남겨 둔다.
        int ownedAmount = _melangerService.ViewModel.TotalAmount + _incomingAmount;
        int lackAmount = ChocolateService.MinIngredientAmount - ownedAmount - 1;
        if (lackAmount <= 0)
        {
            return true;
        }

        return _moneyService.CanSpendMoney(data.Price + lackAmount * GetCheapestPrice());
    }

    /// <summary>재료 하나의 값을 치른다. 살 수 없으면 false를 반환한다. 산 재료는 PutIngredient나 RefundIngredient로 마무리한다.</summary>
    public bool BuyIngredient(IngredientData data)
    {
        if (!CanBuyIngredient(data))
        {
            return false;
        }

        // 재화가 바뀌면 화면이 곧바로 다시 확인하므로 개수를 먼저 더한다.
        _incomingAmount++;
        if (!_moneyService.SpendMoney(data.Price))
        {
            _incomingAmount--;
            return false;
        }

        return true;
    }

    /// <summary>산 재료가 멜란저에 닿았을 때 호출한다.</summary>
    public void PutIngredient(IngredientData data)
    {
        _incomingAmount--;
        _melangerService.AddIngredient(data.Id);
    }

    /// <summary>산 재료가 멜란저에 닿기 전에 중단됐을 때 호출해 값을 돌려받는다.</summary>
    public void RefundIngredient(IngredientData data)
    {
        _incomingAmount--;
        _moneyService.EarnMoney(data.Price);
    }

    /// <summary>가장 최근에 만든 초콜릿을 팔아 재화를 받고 오늘의 판매로 기록한다. 가격은 주문을 확인한 쪽에서 정한다. 팔 초콜릿이 없으면 false를 반환한다.</summary>
    public bool SellChocolate(int price)
    {
        if (_chocolateService.TakeChocolate() == null)
        {
            return false;
        }

        _moneyService.EarnMoney(price);
        _dayService.AddSale(price);
        return true;
    }

    private int GetCheapestPrice()
    {
        int cheapest = int.MaxValue;
        foreach (IngredientData data in GameDataManager.Instance.GetAllData<IngredientData>())
        {
            // 가격이 없거나 해금하지 않은 재료는 작업실에서 팔지 않는다.
            if (data.Price > 0 && data.Price < cheapest && _recipeService.IsUnlockedIngredient(data.Id))
            {
                cheapest = data.Price;
            }
        }

        return cheapest;
    }
}
