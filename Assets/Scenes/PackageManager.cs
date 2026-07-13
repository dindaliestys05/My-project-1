using UnityEngine;
using TMPro;

public class PackageManager : MonoBehaviour
{
    public static PackageManager Instance;

    public TextMeshProUGUI paketText;
    public GameObject finishCheckpoint;

    private int paketDiambil = 0;
    private int totalPaket = 3;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        paketText.text = "Paket: 0/3";

        if (finishCheckpoint != null)
            finishCheckpoint.SetActive(false);
    }

    public void TambahPaket()
    {
        paketDiambil++;

        paketText.text = "Paket: " + paketDiambil + "/" + totalPaket;

        if (paketDiambil >= totalPaket)
        {
            finishCheckpoint.SetActive(true);
        }
    }
}