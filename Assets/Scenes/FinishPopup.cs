using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishPopup : MonoBehaviour
{
    public void ExitToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }
}