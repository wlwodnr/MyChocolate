using System;
using System.IO;
using MyChocolate;
using UnityEngine;

// 게임의 진행 상태를 파일로 저장하고 불러온다.
public class SaveManager : SingletonBase<SaveManager>
{
    private const string SaveFileName = "GameSaveData.json";

    public SaveData CurrentSaveData { get; private set; }

    /// <summary>저장한 진행 상태를 불러온다. 저장 파일이 없거나 읽을 수 없으면 처음 시작하는 값을 반환한다.</summary>
    public SaveData LoadGame()
    {
        CurrentSaveData = LoadOrCreateData();
        return CurrentSaveData;
    }

    /// <summary>날짜와 재화를 저장한다. 날짜가 바뀔 때 호출한다. 저장하지 못하면 false를 반환한다.</summary>
    public bool SaveGame(int day, int money)
    {
        if (CurrentSaveData == null)
        {
            Debug.LogError("[SaveManager] LoadGame을 먼저 호출해야 합니다.");
            return false;
        }

        CurrentSaveData.Day = day;
        CurrentSaveData.Money = money;
        return SaveToFile(CurrentSaveData);
    }

    private SaveData LoadOrCreateData()
    {
        if (HasSaveFile())
        {
            return LoadFromFile();
        }

        return new SaveData();
    }

    private string GetPath()
    {
        return Path.Combine(Application.persistentDataPath, SaveFileName);
    }

    private bool HasSaveFile()
    {
        return File.Exists(GetPath());
    }

    private bool SaveToFile(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetPath(), json);
            Debug.Log($"[SaveManager] 세이브 완료: {GetPath()}");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"[SaveManager] 세이브 실패: {exception.Message}");
            return false;
        }
    }

    private SaveData LoadFromFile()
    {
        try
        {
            string json = File.ReadAllText(GetPath());
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null || data.Day < 1 || data.Money < 0)
            {
                Debug.LogError($"[SaveManager] 저장된 값이 잘못되어 처음부터 시작합니다: {GetPath()}");
                return new SaveData();
            }

            Debug.Log($"[SaveManager] 세이브 로드 완료: {GetPath()}");
            return data;
        }
        catch (Exception exception)
        {
            Debug.LogError($"[SaveManager] 세이브 로드에 실패하여 처음부터 시작합니다: {exception.Message}");
            return new SaveData();
        }
    }
}
