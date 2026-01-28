var YandexPlugin = {
    SaveExtern: function (key, data) {
        var keyString = UTF8ToString(key);
        var dataString = UTF8ToString(data);
        var saveObject = JSON.parse(dataString);

        if(player.isAuthorized() === true)
        {
            player.getData().then(currentData => 
            {
                currentData[keyString] = saveObject;
                player.setData(currentData);
            })
        }
        else
        {
            localStorage.setItem(keyString, dataString);
        }
    },

    LoadExtern: function (key, callbackId) {
        const callback = UTF8ToString(callbackId);
        const keyStr = UTF8ToString(key);
        const keysArray = [keyStr];

        if(player.isAuthorized() === true)
        {
            player.getData(keysArray).then(_data => {
                gameInstance.Module.YandexPlugin.RunSendDataToUnity(_data[keyStr] ? _data[keyStr] : null, callback);
            })
        }
        else
        {
            const rawData = localStorage.getItem(keyStr);
            const localData = rawData ? JSON.parse(rawData) : null;
            gameInstance.Module.YandexPlugin.RunSendDataToUnity(localData, callback);
        }
    },

    SaveStatsExtern: function (key, data) {
        var keyString = UTF8ToString(key);

        if(player.isAuthorized() === true)
            {
            player.getStats().then(currentData => 
            {
                currentData[keyString] = data;
                player.setStats(currentData);
            })
        }
        else
        {
            localStorage.setItem(keyString, data);
        }
    },

    LoadStatsExtern: function (key, callbackId) {
        const callback = UTF8ToString(callbackId);
        const keyStr = UTF8ToString(key);
        const keysArray = [keyStr];

        if(player.isAuthorized() === true)
        {
            player.getStats(keysArray).then(_data => {
                gameInstance.Module.YandexPlugin.RunSendDataToUnity(_data[keyStr] ? _data[keyStr] : null, callback);
            })
        }
        else
        {
            const rawData = localStorage.getItem(keyStr);
            const localData = rawData ? JSON.parse(rawData) : null;
            gameInstance.Module.YandexPlugin.RunSendDataToUnity(localData, callback);
        }
    },

    TransferDataToCloudExtern: function(key)
    {
        if(player.isAuthorized() === true)
        {
            gameInstance.Module.YandexPlugin.RunTransferDataToCloud(key, false);
        }
    },

    TransferStatsDataToCloudExtern: function(key)
    {
        if(player.isAuthorized() === true)
        {
            gameInstance.Module.YandexPlugin.RunTransferDataToCloud(key, true);
        }
    },

    ClearData: function ()
    {
        console.log("clear");
        player.setData({}, true);
        localStorage.clear();
    },

    OpenAuthorizationDialog: function ()
    {
        tryAuthorizePlayer().then(result => 
            {
                gameInstance.SendMessage("YandexBridge", "OnPlayerAuthorize", String(result));
            })
    },

    SetLeaderboardScoreExtern: function(score)
    {
        if (player.isAuthorized() === true)
        {
            ysdk.leaderboards.setScore("MarathonScope", score);
        }
    },

    GetEnvironmentLanguage: function () {
        var language = ysdk.environment.i18n.lang;
        var bufferSize = lengthBytesUTF8(language) + 1;
        var buffer = _malloc(bufferSize);
        stringToUTF8(language, buffer, bufferSize);
        return buffer;
    },

    OnGameReady: function () {
       if (ysdk.features.LoadingAPI) {
            console.log("LoadingAPI.ready");
            ysdk.features.LoadingAPI.ready();
        }
    },

    OnGameplayStart: function () {
        if(ysdk.features.GameplayAPI)
        {
            console.log("LoadingAPI.start");
            ysdk.features.GameplayAPI.start();
        }
    },

    OnGameplayStop: function () {
        if(ysdk.features.GameplayAPI)
        {
            console.log("LoadingAPI.stop");
            ysdk.features.GameplayAPI.stop(); 
        }
    },

    ShowFullscreenAdvExtern: function (){
        ysdk.adv.showFullscreenAdv({
            callbacks: {
                onOpen: function() {
                    console.log('Video ad open.');
                },
                onClose: function(wasShown) {
                    gameInstance.SendMessage("YandexBridge", "OnAdvtEnded");
                },
                onError: function(error) {
                    console.log('Error while open video ad:');
                },
            }
        })
    },

    ShowRewardedAdvExtern: function (){
        ysdk.adv.showRewardedVideo({
            callbacks: {
                onOpen: () => {
                    console.log('Video ad open.');
                },
                onRewarded: () => {
                    gameInstance.SendMessage("YandexBridge", "OnAdvtEnded");
                },
                onClose: () => {
                    console.log('Video ad closed.');
                },
                onError: (e) => {
                    console.log('Error while open video ad:', e);
                },
            }
        })
    },

};

mergeInto(LibraryManager.library, YandexPlugin);