Module['YandexPlugin'] = Module['YandexPlugin'] || {};

Module['YandexPlugin'].RunSendDataToUnity = function (data, callback) {
    const dataJSON = JSON.stringify({
                callbackId: callback,
                jsonData: JSON.stringify(data ? data : null)
            });
    gameInstance.SendMessage("YandexBridge", "OnDataReceived", dataJSON);
}

Module['YandexPlugin'].RunTransferDataToCloud = function (key, isStats)
{
    const keyStr = UTF8ToString(key);
    const rawData = localStorage.getItem(keyStr);
    if (!rawData) return;

    const localData = rawData ? JSON.parse(rawData) : null;

    if(isStats)
    {
        player.getStats().then(currentData => 
        {
            currentData[keyStr] = localData;
            player.setStats(currentData);
        })
    }
    else
    {
        player.getData().then(currentData => 
        {
            currentData[keyStr] = localData;
            player.setData(currentData);
        })
    }
}
