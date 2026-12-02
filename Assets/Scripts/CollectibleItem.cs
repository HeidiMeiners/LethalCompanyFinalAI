using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CollectibleItem : MonoBehaviour
{
    public static int itemsCollected = 0;
    public int totalItemsRequired = 5;
    public TMP_Text counterText;

    void Start()
    {
        itemsCollected = 0;
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            itemsCollected++;
            UpdateUI();

            if (itemsCollected >= totalItemsRequired)
            {
                SceneManager.LoadScene(0);
            }

            Destroy(gameObject);
        }
    }

    private void UpdateUI()
    {
        if (counterText != null)
        {
            counterText.text = "Coins: " + itemsCollected + " / " + totalItemsRequired;
        }
    }
}