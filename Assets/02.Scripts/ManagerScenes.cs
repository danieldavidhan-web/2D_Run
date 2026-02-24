using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class ManagerScenes : MonoBehaviour
{
    public Text High_Score;
    public void Play()
    {
        SceneManager.LoadScene("Play");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void Exit()
    {
        Application.Quit();
    }
    // Start is called before the first frame update
    void Start()
    {
        High_Score.text = "High Score: " + PlayerPrefs.GetInt("HighScore") + "Á¡";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
