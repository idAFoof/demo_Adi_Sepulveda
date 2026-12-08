using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class coinCollection : MonoBehaviour
{
    public TextMeshProUGUI coinCollect;
    public int coinVal = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        coinCollect.text = "Coins:" + coinVal;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            coinCollect.text = "Coins: " + coinVal;
            coinVal += 1;
        }
    }

}

