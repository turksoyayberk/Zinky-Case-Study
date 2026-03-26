using System.Collections.Generic;
using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(menuName = "LevelData/LevelBank", fileName = "LevelBank")]
    public sealed class LevelBank : ScriptableObject
    {
        [SerializeField] private List<LevelData> levels = new();

        public IReadOnlyList<LevelData> Levels => levels;
    }
}