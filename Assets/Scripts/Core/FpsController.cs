using UnityEngine;

namespace Core
{
    public class FpsController : MonoBehaviour
    {
        private const int Fps60 = 60;

        private void Awake()
        {
            Application.targetFrameRate = Fps60;
        }
    }
}