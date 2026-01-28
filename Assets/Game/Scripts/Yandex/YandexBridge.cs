using System.Runtime.InteropServices;
using UnityEngine;
using StorageService;
using System;
using System.Collections.Generic;
using System.Text.Json;

public class YandexBridge : MonoBehaviour, IStorageService
{
    public event Action<bool> OnYsdkReady = delegate { };
    public event Action<bool> OnAuthorizePlayer = delegate { };
    public event Action OnAdvtEndedEvent = delegate { };

    public bool IsYsdkReady { get; private set; } = false;
    public bool IsPlayerAuthorized { get; private set; } = false;

    #region Fields
    private Dictionary<int, Action<string>> _pendingCallbacks = new();
    private int callbackIndex = 0;

    #endregion

    #region ExternalMethods

    //Storage
    [DllImport("__Internal")]
    private static extern void SaveExtern(string key, string data);

    [DllImport("__Internal")]
    private static extern void LoadExtern(string key, string callbackId);

    [DllImport("__Internal")]
    private static extern void SaveStatsExtern(string key, int data);

    [DllImport("__Internal")]
    private static extern void LoadStatsExtern(string key, string callbackId);

    [DllImport("__Internal")]
    private static extern void SetLeaderboardScoreExtern(int score);

    [DllImport("__Internal")]
    private static extern void ClearData();

    [DllImport("__Internal")]
    private static extern void TransferDataToCloudExtern(string key);

    [DllImport("__Internal")]
    private static extern void TransferStatsDataToCloudExtern(string key);

    //GameEvent
    [DllImport("__Internal")]
    private static extern void OnGameReady();

    [DllImport("__Internal")]
    private static extern void OnGameplayStart();

    [DllImport("__Internal")]
    private static extern void OnGameplayStop();

    //Environment
    [DllImport("__Internal")]
    private static extern string GetEnvironmentLanguage();

    [DllImport("__Internal")]
    private static extern void OpenAuthorizationDialog();

    //Advertising
    [DllImport("__Internal")]
    private static extern void ShowFullscreenAdvExtern();

    [DllImport("__Internal")]
    private static extern void ShowRewardedAdvExtern();

    #endregion

    [Serializable]
    private class JsResult
    {
        public string callbackId;
        public string jsonData;
    }

    public void TryAuthorizePlayer()
    {
        OpenAuthorizationDialog();
    }

    public void Save<T>(string key, T data, Action<bool> callback = null)
    {
        string jsonData = JsonSerializer.Serialize(data);
        SaveExtern(key, jsonData);
    }

    public void SaveStats(string key, int data, Action<bool> callback = null)
    {
        SaveStatsExtern(key, data);
    }

    public void Load(string key, Action<string> callback)
    {
        _pendingCallbacks[++callbackIndex] = callback;
        //ClearData();
        LoadExtern(key, callbackIndex.ToString());
    }

    public void LoadStats(string key, Action<string> callback)
    {
        _pendingCallbacks[++callbackIndex] = callback;
        LoadStatsExtern(key, callbackIndex.ToString());
    }

    public void ClearAllData()
    {
        ClearData();
    }

    public void TransferDataToCloud(string key)
    {
        TransferDataToCloudExtern(key);
    }

    public void TransferStatsDataToCloud(string key)
    {
        TransferStatsDataToCloudExtern(key);
    }

    public void SetLeaderboardScore(int score)
    {
        if (IsPlayerAuthorized)
            SetLeaderboardScoreExtern(score);
    }

    public string GetLanguage()
    {
        return GetEnvironmentLanguage();
    }

    public void ShowFullscreenAdv() => ShowFullscreenAdvExtern();
    public void ShowRewardedAdv() => ShowRewardedAdvExtern();

    public void ReportGameReady() => OnGameReady();
    public void ReportGameplayStart() => OnGameplayStart();
    public void ReportGameplayStop() => OnGameplayStop();

    #region CallbackMethods
    public void OnDataReceived(string json)
    {
        try
        {
            JsResult result = JsonSerializer.Deserialize<JsResult>(json, JsonSettings.Options);
            int delegateId = int.Parse(result.callbackId);
            if (_pendingCallbacks.TryGetValue(delegateId, out var del))
            {
                _pendingCallbacks.Remove(delegateId);
                del?.Invoke(result.jsonData);
            }
        }
        catch(Exception ex) 
        {
            Debug.LogError($"Ошибка обработки JSON: {ex.Message}\nИсходные данные: {json}");
        }
    }

    public void OnYsdkInit(string isPlayerAuthorized)
    {
        IsYsdkReady = true;
        IsPlayerAuthorized = isPlayerAuthorized == "true";
        //ClearData();
        if(OnYsdkReady != null)
            OnYsdkReady.Invoke(IsPlayerAuthorized);
    }

    public void OnPlayerAuthorize(string isAuthorized)
    {
        IsPlayerAuthorized = isAuthorized == "true";
        if (OnAuthorizePlayer != null)
            OnAuthorizePlayer.Invoke(IsPlayerAuthorized);
    }

    public void OnAdvtEnded()
    {
        OnAdvtEndedEvent?.Invoke();
    }
    #endregion
}
