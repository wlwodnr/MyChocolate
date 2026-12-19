
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class UiManager : MonoBehaviour
{
    [SerializeField] private Canvas Canvas_GameCanvas;

    public static UiManager Instance { get; private set; }

    private readonly Dictionary<Type, UIBase> _createdUiDic = new();

    private readonly Dictionary<Type, UniTaskCompletionSource<UIBase>>
        _creatingUiDic = new();

    private bool _isDestroyed;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    public async UniTask<T> OpenUi<T>() where T : UIBase
    {
        T ui = await PreloadUi<T>();

        if (_isDestroyed || ui == null)
            return null;

        ui.transform.SetAsLastSibling();
        ui.gameObject.SetActive(true);

        return ui;
    }

    public async UniTask<T> PreloadUi<T>() where T : UIBase
    {
        if (_isDestroyed)
            return null;

        Type uiType = typeof(T);

        if (_createdUiDic.TryGetValue(uiType, out var createdUi))
        {
            if (createdUi != null)
                return createdUi as T;

            _createdUiDic.Remove(uiType);
        }

        if (_creatingUiDic.TryGetValue(uiType, out var pending))
            return (await pending.Task) as T;

        var completion = new UniTaskCompletionSource<UIBase>();

        _creatingUiDic.Add(uiType, completion);

        T result = null;

        try
        {
            result = await CreateUi<T>();

            if (result != null && !_isDestroyed)
                _createdUiDic[uiType] = result;
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"[UiManager] {uiType.Name} 생성 실패: {e.Message}");
        }
        finally
        {
            _creatingUiDic.Remove(uiType);
            completion.TrySetResult(result);
        }

        return result;
    }

    private async UniTask<T> CreateUi<T>() where T : UIBase
    {
        string address = typeof(T).Name;

        if (Canvas_GameCanvas == null)
        {
            Debug.LogError(
                "[UiManager] Canvas가 연결되지 않았습니다.");

            return null;
        }

        if (ResourceManager.Instance == null)
        {
            Debug.LogError(
                "[UiManager] ResourceManager가 없습니다.");

            return null;
        }

        GameObject instance = await ResourceManager.Instance
            .Instantiate(address, Canvas_GameCanvas.transform);

        if (instance == null)
            return null;

        if (_isDestroyed)
        {
            Addressables.ReleaseInstance(instance);
            return null;
        }

        if (!instance.TryGetComponent<T>(out var ui))
        {
            Debug.LogError(
                $"[UiManager] {address}에 필요한 컴포넌트가 없습니다.");

            Addressables.ReleaseInstance(instance);
            return null;
        }

        instance.SetActive(false);

        return ui;
    }

    public void CloseUi<T>() where T : UIBase
    {
        T ui = GetUi<T>();

        if (ui != null)
            ui.gameObject.SetActive(false);
    }

    public T GetUi<T>() where T : UIBase
    {
        if (_createdUiDic.TryGetValue(typeof(T), out var ui))
        {
            if (ui != null)
                return ui as T;

            _createdUiDic.Remove(typeof(T));
        }

        return null;
    }

    public bool IsCreated<T>() where T : UIBase
    {
        return GetUi<T>() != null;
    }

    public bool IsOpen<T>() where T : UIBase
    {
        T ui = GetUi<T>();

        return ui != null && ui.gameObject.activeSelf;
    }

    public void CloseAllUi()
    {
        var snapshot = new List<UIBase>(_createdUiDic.Values);

        foreach (var ui in snapshot)
        {
            if (ui != null)
                ui.gameObject.SetActive(false);
        }
    }

    public bool DestroyUi<T>() where T : UIBase
    {
        Type uiType = typeof(T);

        if (!_createdUiDic.TryGetValue(uiType, out var ui))
            return false;

        _createdUiDic.Remove(uiType);

        if (ui != null)
        {
            ui.gameObject.SetActive(false);
            Addressables.ReleaseInstance(ui.gameObject);
        }

        return true;
    }

    public void DestroyAllUi()
    {
        var snapshot = new List<UIBase>(_createdUiDic.Values);

        _createdUiDic.Clear();

        foreach (var ui in snapshot)
        {
            if (ui == null)
                continue;

            ui.gameObject.SetActive(false);
            Addressables.ReleaseInstance(ui.gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        _isDestroyed = true;
        Instance = null;

        DestroyAllUi();
    }
}
