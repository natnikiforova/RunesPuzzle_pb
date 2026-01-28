using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Utility;
using Zenject;
using GameData;
using GameLogics;
using UIGame;

[CustomEditor(typeof(LevelRoundDataSO))]
public class LevelConfigEditor : Editor
{
    private SceneContext _sceneContext;
    private UIPlayingField _playingField;
    private bool _isPlayMode = false;

    private void OnEnable()
    {
        _isPlayMode = Application.isPlaying;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (!_isPlayMode)
            return;

        LevelRoundDataSO levelDataScript = (LevelRoundDataSO)target;

        _sceneContext = (SceneContext)EditorGUILayout.ObjectField("DiContainer", _sceneContext, typeof(SceneContext), true);
        _playingField = (UIPlayingField)EditorGUILayout.ObjectField("UIPlayingField", _playingField, typeof(UIPlayingField), true);

        if (GUILayout.Button("Remember positions"))
        {
            if(_sceneContext == null)
            {
                Debug.Log("Need to set SceneContext!");
                return;
            }

            if (_playingField == null)
            {
                Debug.Log("Need to set UIPlayingField!");
                return;
            }

            Rect canvasRect = _playingField.GetComponent<RectTransform>().rect;

            var container = _sceneContext.Container;
            var level = container.Resolve<GameplayFlow<MarathonRound>>();
            var ropes = level.CurrentGraph.Ropes;

            List<Pair<Vector2>>  ropeNodePositions = new();
            foreach(var rope in ropes)
            {
                ropeNodePositions.Add(new Pair<Vector2> (rope.Edge.startPoint.CurrentPosition, rope.Edge.endPoint.CurrentPosition));
            }

            levelDataScript.SetRopeNodePositions(ropeNodePositions, canvasRect.size);
        }
    }
}
