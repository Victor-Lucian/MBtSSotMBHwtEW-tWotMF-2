using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PreviousScene : MonoBehaviour
{
    [SerializeField] GameObject previous;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            LoadScene();
    }

    public void LoadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}
