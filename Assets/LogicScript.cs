using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int PlayerScore;
    public Text scoretext;
    public GameObject gameOverScreen;

    [ContextMenu("increase score")]
    public void addscore(int scoreToAdd)
    {
        PlayerScore = PlayerScore + scoreToAdd;
        scoretext.text = PlayerScore.ToString();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {

        gameOverScreen.SetActive(true);
    }

}
