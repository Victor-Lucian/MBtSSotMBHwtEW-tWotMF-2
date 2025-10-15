using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    
    public void startGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void openBook()
    {
        SceneManager.LoadScene("Carte");
    }

    public void exit()
    {
        Application.Quit();
    }
}
