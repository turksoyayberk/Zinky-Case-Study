using UnityEngine;

namespace GameData
{
    [CreateAssetMenu(menuName = "OrbData/Orb", fileName = "Color_Orb")]
    public class OrbData : ScriptableObject
    {
        public int id;
        public Color color = Color.white;
        public OrbData nextOrb;
        public bool isLastOrb;

        public int point;
        //İleride sprite yada material eklenebilir.
    }
}