using UnityEngine.SceneManagement;

namespace Core
{
    public static class SceneLoader
    {
        public static void LoadScene(SceneType sceneType)
        {
            SceneManager.LoadScene(sceneType.ToString());
        }
    }

    public enum SceneType
    {
        GameScene
    }
}