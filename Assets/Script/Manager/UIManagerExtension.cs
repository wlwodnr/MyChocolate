using Cysharp.Threading.Tasks;
using MyChocolate;
using UnityEngine;

public enum UIRootType
{
    None,
    BackgroundUI,
    MainUI,
    ContentUI,
    PopupUI,
    VeryFrontUI,
}

public enum UIType
{
    MelangerBackground,
    MelangerView,
    MelangerContent,
    ShopBackground,
    ShopView,
    MoneyView,
    RecipeBookView,
    DayView,
    DayEndView,
}

public static class UIManagerExtension
{
    /// <summary>프리팹을 등록할 때 사용하는 캔버스별 Addressables 주소를 반환한다.</summary>
    public static string GetUIPath(this UIManager uiManager, UIRootType uiRootType, UIType uiType)
    {
        // Resources 폴더 대신 기존 경로 규칙을 Addressables 주소로 사용한다.
        return $"UI/{uiRootType}/{uiType}";
    }

    // 이전 프로젝트의 PointUI와 순간이동 ID는 이 공방에 없으므로 화면 연결만 이곳에서 담당한다.
    /// <summary>세 캔버스가 같은 상태를 보도록 서비스를 한 번만 연결한다.</summary>
    public static async UniTask OpenMelangerUI(this UIManager manager, MelangerService service, ChocolateService chocolateService, MoneyService moneyService)
    {
        var token = manager.destroyCancellationToken;
        UIBase background = await manager.OpenUI(UIRootType.BackgroundUI, UIType.MelangerBackground);
        if (token.IsCancellationRequested || !background || !manager.IsOpenUI(UIType.MelangerBackground))
        {
            return;
        }

        MelangerContent content = await manager.OpenUI(UIRootType.ContentUI, UIType.MelangerContent) as MelangerContent;
        if (token.IsCancellationRequested)
        {
            return;
        }

        if (!content || !manager.IsOpenUI(UIType.MelangerContent))
        {
            manager.CloseMelangerUI();
            return;
        }
        content.Init(service.ViewModel);

        // 조작 버튼은 기계가 준비된 뒤에 노출한다.
        MelangerView view = await manager.OpenUI(UIRootType.MainUI, UIType.MelangerView) as MelangerView;
        if (token.IsCancellationRequested)
        {
            return;
        }

        if (!view || !manager.IsOpenUI(UIType.MelangerView))
        {
            manager.CloseMelangerUI();
            return;
        }
        view.Init(service, chocolateService, moneyService);
    }

    /// <summary>두 공간에서 계속 보이는 재화 표시를 연다.</summary>
    public static async UniTask OpenMoneyUI(this UIManager manager, MoneyService service)
    {
        var token = manager.destroyCancellationToken;
        MoneyView view = await manager.OpenUI(UIRootType.MainUI, UIType.MoneyView) as MoneyView;
        if (token.IsCancellationRequested || !view)
        {
            return;
        }

        view.Init(service.ViewModel);
    }

    /// <summary>작업실 위에 레시피북을 펼친다. 작업실이 닫히면 함께 닫힌다.</summary>
    public static async UniTask OpenRecipeBookUI(this UIManager manager, OrderService service, RecipeService recipeService)
    {
        var token = manager.destroyCancellationToken;
        RecipeBookView view = await manager.OpenUI(UIRootType.PopupUI, UIType.RecipeBookView) as RecipeBookView;
        if (token.IsCancellationRequested || !view)
        {
            return;
        }

        view.Init(service.ViewModel, recipeService);
    }

    /// <summary>두 공간에서 계속 보이는 날짜와 남은 영업시간을 연다.</summary>
    public static async UniTask OpenDayUI(this UIManager manager, DayService service)
    {
        var token = manager.destroyCancellationToken;
        DayView view = await manager.OpenUI(UIRootType.MainUI, UIType.DayView) as DayView;
        if (token.IsCancellationRequested || !view)
        {
            return;
        }

        view.Init(service.ViewModel);
    }

    /// <summary>영업을 마친 뒤 오늘의 결과를 연다. 다음 날을 시작하면 닫힌다.</summary>
    public static async UniTask OpenDayEndUI(this UIManager manager, DayViewModel viewModel, OrderService orderService, RecipeService recipeService, MoneyService moneyService)
    {
        var token = manager.destroyCancellationToken;
        DayEndView view = await manager.OpenUI(UIRootType.PopupUI, UIType.DayEndView) as DayEndView;
        if (token.IsCancellationRequested || !view)
        {
            return;
        }

        view.Init(viewModel, orderService, recipeService, moneyService);
    }

    /// <summary>작업실을 닫고 계산대로 이동한다. 만든 초콜릿이 있으면 기다리던 손님에게 건넨다.</summary>
    public static async UniTask MoveToShop(this UIManager manager)
    {
        var token = manager.destroyCancellationToken;
        // 처음 불러오는 동안 두 공간이 겹쳐 보이지 않도록 숨긴 채 준비한 뒤 한 번에 바꾼다.
        UIBase background = await manager.OpenUI(UIRootType.BackgroundUI, UIType.ShopBackground, true);
        if (token.IsCancellationRequested || !background)
        {
            return;
        }

        ShopView view = await manager.OpenUI(UIRootType.MainUI, UIType.ShopView, true) as ShopView;
        if (token.IsCancellationRequested || !view)
        {
            return;
        }

        OrderService orderService = GameServiceManager.Instance.OrderService;
        view.Init(orderService, GameServiceManager.Instance.DayService.ViewModel);
        manager.CloseMelangerUI();
        await manager.OpenUI(UIRootType.BackgroundUI, UIType.ShopBackground);
        await manager.OpenUI(UIRootType.MainUI, UIType.ShopView);
        orderService.ServeChocolate();
    }

    /// <summary>계산대를 닫고 초콜릿을 만드는 작업실로 이동한다.</summary>
    public static async UniTask MoveToWorkshop(this UIManager manager)
    {
        var token = manager.destroyCancellationToken;
        // 처음 불러오는 동안 빈 화면이 보이지 않도록 숨긴 채 준비한 뒤 한 번에 바꾼다.
        await manager.OpenUI(UIRootType.BackgroundUI, UIType.MelangerBackground, true);
        if (token.IsCancellationRequested)
        {
            return;
        }

        await manager.OpenUI(UIRootType.ContentUI, UIType.MelangerContent, true);
        if (token.IsCancellationRequested)
        {
            return;
        }

        await manager.OpenUI(UIRootType.MainUI, UIType.MelangerView, true);
        if (token.IsCancellationRequested)
        {
            return;
        }

        manager.CloseShopUI();
        GameServiceManager services = GameServiceManager.Instance;
        await manager.OpenMelangerUI(services.MelangerService, services.ChocolateService, services.MoneyService);
    }

    /// <summary>계산대의 버튼과 배경을 숨긴다.</summary>
    public static void CloseShopUI(this UIManager manager)
    {
        manager.CloseUI(UIRootType.MainUI, UIType.ShopView);
        manager.CloseUI(UIRootType.BackgroundUI, UIType.ShopBackground);
    }

    /// <summary>입력을 먼저 끊은 뒤 동적인 효과와 배경을 순서대로 숨긴다.</summary>
    public static void CloseMelangerUI(this UIManager manager)
    {
        manager.CloseUI(UIRootType.PopupUI, UIType.RecipeBookView);
        manager.CloseUI(UIRootType.MainUI, UIType.MelangerView);
        manager.CloseUI(UIRootType.ContentUI, UIType.MelangerContent);
        manager.CloseUI(UIRootType.BackgroundUI, UIType.MelangerBackground);
    }
}
