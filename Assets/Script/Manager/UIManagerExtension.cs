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
    PointUI,
    Map,
    LobbyUI,
    FadeUI,
    SettingUI,
    ChangeCardUI,
    MenuUI,
    HudUI,
    SaveCompleteText,
    MelangerBackground,
    MelangerView,
    MelangerContent,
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
    public static async UniTask OpenMelangerUI(this UIManager manager, MelangerService service,
        ObjectManager objects, GameObject shinePrefab)
    {
        var token = manager.destroyCancellationToken;
        UIBase background = await manager.OpenUI(UIRootType.BackgroundUI, UIType.MelangerBackground);
        if (token.IsCancellationRequested || !background || !manager.IsOpenUI(UIType.MelangerBackground))
            return;

        MelangerContent content = await manager.OpenUI(UIRootType.ContentUI, UIType.MelangerContent) as MelangerContent;
        if (token.IsCancellationRequested)
            return;

        if (!content || !manager.IsOpenUI(UIType.MelangerContent))
        {
            manager.CloseMelangerUI();
            return;
        }
        content.Init(service.ViewModel, objects, shinePrefab);

        // 조작 버튼은 기계가 준비된 뒤에 노출한다.
        MelangerView view = await manager.OpenUI(UIRootType.MainUI, UIType.MelangerView) as MelangerView;
        if (token.IsCancellationRequested)
            return;

        if (!view || !manager.IsOpenUI(UIType.MelangerView))
        {
            manager.CloseMelangerUI();
            return;
        }
        view.Init(service);
    }

    /// <summary>입력을 먼저 끊은 뒤 동적인 효과와 배경을 순서대로 숨긴다.</summary>
    public static void CloseMelangerUI(this UIManager manager)
    {
        manager.CloseUI(UIRootType.MainUI, UIType.MelangerView);
        manager.CloseUI(UIRootType.ContentUI, UIType.MelangerContent);
        manager.CloseUI(UIRootType.BackgroundUI, UIType.MelangerBackground);
    }
}
