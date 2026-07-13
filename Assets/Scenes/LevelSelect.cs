using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }

    public void LoadLevel2()
    {
        if (PlayerPrefs.GetInt("Level2Unlocked", 0) == 1)
        {
            SceneManager.LoadScene("Level2");
        }
        else
        {
            Debug.Log("Selesaikan Level 1 terlebih dahulu!");
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("mainmenu");
    }
}