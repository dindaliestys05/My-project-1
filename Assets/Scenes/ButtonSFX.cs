using UnityEngine;

public class ButtonSFX : MonoBehaviour
{
    public AudioClip clickSound;

    public void PlayClick()
    {
        SFXManager.Instance.PlaySFX(clickSound);
    }
}