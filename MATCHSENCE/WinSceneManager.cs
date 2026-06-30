using UnityEngine;
using UnityEngine.SceneManagement;

public class WinSceneManager : MonoBehaviour
{
    public void ReplayGame()
    {
        SceneManager.LoadScene("TempleMatchGameplayScene");
    }

    public void GoHome()
    {
        SceneManager.LoadScene("HomeScene");
    }

    public void NextGame()
    {
        SceneManager.LoadScene("GodMatchGameplayScene");
    }
}