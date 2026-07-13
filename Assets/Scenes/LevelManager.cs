using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public GameObject lockIcon;
    public GameObject completedIcon;
    public Button level2Button;

    void Start()
    {
        bool unlocked = PlayerPrefs.GetInt("Level2Unlocked", 0) == 1;
        bool completed = PlayerPrefs.GetInt("Level2Completed", 0) == 1;

        lockIcon.SetActive(!unlocked);

        level2Button.interactable = unlocked;

        if (completedIcon != null)
            completedIcon.SetActive(completed);
    }
}