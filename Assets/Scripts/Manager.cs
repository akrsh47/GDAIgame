using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Manager : MonoBehaviour
{
    [SerializeField] private GameObject winScreen;
    [SerializeField] private Button replayButton;
    [SerializeField] private GameObject loseMenu;
    [SerializeField] private TextMeshProUGUI scoreText;



    
    void Start()
    {
        winScreen.SetActive(false);
        CollectCoin.score = 0;
        replayButton.onClick.AddListener(RestartGame);

    }

    // Update is called once per frame
    void Update()
    {
        if (CollectCoin.score == 5)
        {
            winScreen.SetActive(true);
        }

        if (playerMovement.isLost)
        {
            StartCoroutine(PlayerLost());
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene("Main");
    }

    IEnumerator PlayerLost()
    {
        scoreText.text = "Score : " + CollectCoin.score;
        loseMenu.SetActive(true);
        yield return new WaitForSeconds(2);
        playerMovement.isLost = false;
        SceneManager.LoadScene("Main");
    }
}
