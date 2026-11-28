using TMPro;
using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static int score = 0;

    [SerializeField]private TextMeshProUGUI scoreText;

    
    void Start()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("coin"))
        {
            score++;
            scoreText.text = "Score: " + score;
            Destroy(collision.gameObject);
           
        }
    }

    private void Update()
    {
        if (score == 5) { 
        Destroy(gameObject);
        }
    }

    // Update is called once per frame


}
