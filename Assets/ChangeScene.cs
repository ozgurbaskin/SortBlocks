using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static int level;
    public static int tutorialPrevScene;

    public void Retry()
    {
        SceneManager.LoadScene(1);
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void Reset() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Back() 
    {
        SceneManager.LoadScene(0);
    }
    public void Credit() 
    {
        SceneManager.LoadScene(3);
    }
    public void Levels() 
    {
        SceneManager.LoadScene(4);
    }
    public void Level1() 
    {
        level = 1;
        SceneManager.LoadScene(1);
    }
    public void Level2() 
    {
        level = 2;
        SceneManager.LoadScene(1);
    }
    public void Level3() 
    {
        level = 3;
        SceneManager.LoadScene(1);
    }
    public void Level4() 
    {
        level = 4;
        SceneManager.LoadScene(1);
    }
    public void NextLevel()
    {
        level += 1;
        SceneManager.LoadScene(1);
    }
    public void Tutorial()
    {
        tutorialPrevScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(6);
    }
    public void TutorialBack()
    {
        SceneManager.LoadScene(tutorialPrevScene);
    }
}
