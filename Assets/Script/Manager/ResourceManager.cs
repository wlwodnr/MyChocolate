
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    private readonly Dictionary<string, AsyncOperationHandle> _handles = new();
    private readonly Dictionary<string, int> _referenceCounts = new();
    private readonly Dictionary<string, Type> _assetTypes = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public async UniTask<T> LoadAsset<T>(string address)
        where T : UnityEngine.Object
    {
        if (string.IsNullOrEmpty(address))
            return null;

        if (_handles.TryGetValue(address, out var handle))
        {
            if (_assetTypes[address] != typeof(T))
            {
                Debug.LogError(
                    $"[ResourceManager] 에셋 타입 불일치: {address}");

                return null;
            }

            _referenceCounts[address]++;
        }
        else
        {
            handle = Addressables.LoadAssetAsync<T>(address);

            _handles.Add(address, handle);
            _referenceCounts.Add(address, 1);
            _assetTypes.Add(address, typeof(T));
        }

        try
        {
            await handle.ToUniTask();

            if (handle.IsValid() &&
                handle.Status == AsyncOperationStatus.Succeeded &&
                handle.Result is T result)
            {
                return result;
            }

            throw new InvalidOperationException(
                "에셋 로드에 실패했습니다.");
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"[ResourceManager] 에셋 로드 실패: {address} / Error: {e.Message}");

            if (_handles.TryGetValue(address, out var currentHandle) &&
                currentHandle.Equals(handle))
            {
                _handles.Remove(address);
                _referenceCounts.Remove(address);
                _assetTypes.Remove(address);

                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }

            return null;
        }
    }

    public async UniTask<GameObject> Instantiate(
        string address,
        Transform parent = null,
        bool isSetToZeroPos = false)
    {
        AsyncOperationHandle<GameObject> handle =
            Addressables.InstantiateAsync(address, parent);

        try
        {
            GameObject instance = await handle.ToUniTask();

            if (isSetToZeroPos)
            {
                instance.transform.localPosition = Vector3.zero;
            }

            return instance;
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"[ResourceManager] 프리팹 생성 실패: {address} / Error: {e.Message}");

            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }

            return null;
        }
    }

    public void Release(string address)
    {
        if (string.IsNullOrEmpty(address))
            return;

        if (!_handles.TryGetValue(address, out var handle))
            return;

        if (!_referenceCounts.TryGetValue(address, out int count))
            return;

        if (!handle.IsDone)
        {
            Debug.LogWarning(
                $"[ResourceManager] 로딩 중인 에셋은 해제할 수 없습니다: {address}");

            return;
        }

        count--;

        if (count > 0)
        {
            _referenceCounts[address] = count;
            return;
        }

        _handles.Remove(address);
        _referenceCounts.Remove(address);
        _assetTypes.Remove(address);

        if (handle.IsValid())
        {
            Addressables.Release(handle);
        }

        Debug.Log(
            $"[ResourceManager] 에셋 메모리 해제 완료: {address}");
    }

    public int GetReferenceCount(string address)
    {
        if (string.IsNullOrEmpty(address))
            return 0;

        return _referenceCounts.TryGetValue(address, out int count)
            ? count
            : 0;
    }
}
