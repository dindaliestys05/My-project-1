using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialPanel;

    public void MulaiGame()
    {
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}