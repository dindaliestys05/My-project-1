using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoad : MonoBehaviour
{
        public void loadSceneBaru(string scenename)
        {
            SceneManager.LoadScene(scenename);
        }
        public void OnApplicationQuit()
        {
            Debug.Log("Aplikasi Keluar");
            Application.Quit();
        }
}
