using UnityEngine;

public class PaketPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PackageManager.Instance.TambahPaket();

            Destroy(gameObject);
        }
    }
}