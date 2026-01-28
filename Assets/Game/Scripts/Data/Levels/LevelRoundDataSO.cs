using System.Collections.Generic;
using UnityEngine;
using Utility;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GameData
{
    [CreateAssetMenu(fileName = "LevelRoundData", menuName = "Gameplay/Rounds/Level")]
    public class LevelRoundDataSO : ScriptableObject, IRoundData
    {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public int MaxTime { get; private set; }

        [field: SerializeField]
        public int MaxSteps { get; private set; }

        [field: SerializeField]
        public Vector2 ReferenceCanvasSize { get; private set; }

        [field: SerializeField]
        private List<Pair<Vector2>> _ropeNodePositions = new();

        public IReadOnlyCollection<Pair<Vector2>> RopeNodePositions => _ropeNodePositions.AsReadOnly();


#if UNITY_EDITOR
        public void SetRopeNodePositions(List<Pair<Vector2>> ropeNodePositions, Vector2 referenceCanvasSize)
        {
            ReferenceCanvasSize = referenceCanvasSize;

            _ropeNodePositions.Clear();
            _ropeNodePositions = ropeNodePositions;

            Save();
        }

        private void Save()
        {
            EditorUtility.SetDirty(this);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
#endif
    }
}
