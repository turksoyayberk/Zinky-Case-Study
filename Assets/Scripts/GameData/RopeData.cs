using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(menuName = "RopeData/Rope",fileName = "Color_Rope")]
    public class RopeData : ScriptableObject
    {
        public Color ropeColor = Color.green;
        public Sprite segmentSprite;
        public float segmentSpacing = 0.2f;
    }
}