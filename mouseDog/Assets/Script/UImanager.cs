using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UImanager : MonoBehaviour
{
    public bool isPaused = false;
    [Header("조작 설정")]
    public bool canMove = true;
    public bool canJump = true;
    public bool canScroll = true;


    void Awake()
    {
        Time.timeScale = 1;
        isPaused = false;
    }
    public void GamePause()
    {
        Time.timeScale = 0;
        isPaused = true;
    }
    public void GameResume()
    {
        Time.timeScale = 1;
        isPaused = false;
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Title()
    {
        SceneManager.LoadScene("Title");
        Time.timeScale = 1;
        isPaused = false;
    }
}
