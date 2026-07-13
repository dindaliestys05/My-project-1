using UnityEngine;

public class FinishLevel2 : MonoBehaviour
{
    public GameObject finishPopup;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPrefs.SetInt("Level2Completed", 1);
            PlayerPrefs.Save();

            finishPopup.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}