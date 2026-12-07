using TMPro;
using UnityEngine;

public class coinCollection : MonoBehaviour
{
    private int coinVal = 0;
    public int coins = 1;

    public TextMeshProUGUI coinCollect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        coinCollect.text = "Coins:" + coinVal;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            coinVal += collision.GetComponent<coinCollection>().coins;
            coinCollect.text = "Coins: " + coins;
        }
    }
}

