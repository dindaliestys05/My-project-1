using UnityEngine;
using UnityEngine.UI;

public class SFXVolumeControl : MonoBehaviour
{
    public Slider sfxSlider;

    private void Start()
    {
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);

        sfxSlider.onValueChanged.AddListener(ChangeVolume);
    }

    public void ChangeVolume(float volume)
    {
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.SetVolume(volume);
        }
    }
}