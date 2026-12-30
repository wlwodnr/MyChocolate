using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class UIManager : SingletonBase<UIManager>
{
    [SerializeField] private Canvas _canvasBgRoot;
    [SerializeField] private Canvas _canvasMainRoot;
    [SerializeField] private Canvas _canvasContentRoot;
    [SerializeField] private Canvas _canvasPopupRoot;
    [SerializeField] private Canvas _canvasVeryFrontRoot;

    private readonly Dictionary<UIType, UIBase> _createdUIList = new Dictionary<UIType, UIBase>();
    private readonly HashSet<UIType> _openedUIList = new HashSet<UIType>();
    private readonly Dictionary<UIType, PendingUI> _loadingUIList = new Dictionary<UIType, PendingUI>();

    private sealed class PendingUI
    {
        public readonly UniTaskCompletionSource<UIBase> Completion = new UniTaskCompletionSource<UIBase>();
        public UIRootType Root;
        public bool ShowOnLoad;
    }

    /// <summary>처음 호출할 때만 프리팹을 로드한다. isInitialHide는 최초 생성 시에만 적용한다.</summary>
    public async UniTask<UIBase> OpenUI(UIRootType uiRootType, UIType uiType, bool isInitialHide = false)
    {
        if (!this)
            return null;

        Transform root = GetRootTransform(uiRootType);
        if (!root)
        {
            Debug.LogError($"[UIManager] {uiRootType} 캔버스가 연결되지 않았습니다.");
            return null;
        }

        if (_createdUIList.TryGetValue(uiType, out UIBase created) && created)
        {
            if (created.transform.parent != root)
            {
                Debug.LogError($"[UIManager] {uiType}은 다른 캔버스에 등록되어 있습니다.");
                return null;
            }

            // 숨긴 채 생성한 UI를 열린 목록에 넣으면 이후 OpenUI로 다시 표시할 수 없다.
            if (!isInitialHide)
            {
                _openedUIList.Add(uiType);
                created.gameObject.SetActive(true);
            }
            return created;
        }

        if (_loadingUIList.TryGetValue(uiType, out PendingUI pending))
        {
            if (pending.Root != uiRootType)
                return null;

            if (!isInitialHide)
            {
                pending.ShowOnLoad = true;
            }
            return await pending.Completion.Task;
        }

        // 이전 프로젝트는 Resources.Load로 즉시 생성했다. 여기서는 Addressables가 끝날 때까지
        // 같은 화면의 요청을 공유하고, 로딩 중 CloseUI가 들어오면 열기 요청을 취소한다.
        pending = new PendingUI
        {
            Root = uiRootType,
            ShowOnLoad = !isInitialHide
        };
        _loadingUIList.Add(uiType, pending);
        UIBase result = null;
        try
        {
            string address = this.GetUIPath(uiRootType, uiType);
            if (!ResourceManager.Instance)
            {
                Debug.LogError("[UIManager] ResourceManager가 없습니다.");
                return null;
            }

            GameObject instance = await ResourceManager.Instance.Instantiate(address, root);
            if (!instance)
                return null;

            if (!this || !root)
            {
                Addressables.ReleaseInstance(instance);
                return null;
            }

            if (!instance.TryGetComponent(out result))
            {
                Debug.LogError($"[UIManager] {address} 프리팹 루트에 UIBase가 없습니다.");
                Addressables.ReleaseInstance(instance);
                return null;
            }

            _createdUIList[uiType] = result;

            if (pending.ShowOnLoad)
            {
                _openedUIList.Add(uiType);
            }
            instance.SetActive(pending.ShowOnLoad);
            return result;
        }
        finally
        {
            _loadingUIList.Remove(uiType);
            pending.Completion.TrySetResult(result);
        }
    }

    /// <summary>인스턴스를 캐시에 유지한 채 비활성화한다.</summary>
    public void CloseUI(UIRootType uiRootType, UIType uiType)
    {
        if (_loadingUIList.TryGetValue(uiType, out PendingUI pending) && pending.Root == uiRootType)
        {
            pending.ShowOnLoad = false;
        }

        UIBase ui = GetOpenUI(uiRootType, uiType);
        if (!ui)
            return;

        _openedUIList.Remove(uiType);
        ui.gameObject.SetActive(false);
    }

    private Transform GetRootTransform(UIRootType uiRootType)
    {
        Canvas root;
        switch (uiRootType)
        {
            case UIRootType.BackgroundUI:
                root = _canvasBgRoot;
                break;
            case UIRootType.MainUI:
                root = _canvasMainRoot;
                break;
            case UIRootType.ContentUI:
                root = _canvasContentRoot;
                break;
            case UIRootType.PopupUI:
                root = _canvasPopupRoot;
                break;
            case UIRootType.VeryFrontUI:
                root = _canvasVeryFrontRoot;
                break;
            default:
                return null;
        }
        return root ? root.transform : null;
    }

    /// <summary>열린 화면만 조회한다. 조회 중 프리팹을 새로 생성하지 않는다.</summary>
    public UIBase GetOpenUI(UIRootType uiRootType, UIType uiType)
    {
        if (!IsOpenUI(uiType))
            return null;

        UIBase ui = _createdUIList[uiType];
        return ui.transform.parent == GetRootTransform(uiRootType) ? ui : null;
    }

    /// <summary>최초 숨김과 닫힌 캐시를 제외하고 현재 표시 여부를 확인한다.</summary>
    public bool IsOpenUI(UIType uiType)
    {
        if (!_openedUIList.Contains(uiType))
            return false;

        return _createdUIList.TryGetValue(uiType, out UIBase ui) && ui && ui.gameObject.activeSelf;
    }

    protected override void OnDestroy()
    {
        foreach (PendingUI pending in _loadingUIList.Values)
        {
            pending.Completion.TrySetResult(null);
        }
        // Addressables.InstantiateAsync로 생성한 인스턴스는 단순 비활성화만으로 해제되지 않는다.
        foreach (UIBase ui in _createdUIList.Values)
        {
            if (ui)
            {
                Addressables.ReleaseInstance(ui.gameObject);
            }
        }
        _createdUIList.Clear();
        _openedUIList.Clear();
        _loadingUIList.Clear(); 
        base.OnDestroy();
    }
}
