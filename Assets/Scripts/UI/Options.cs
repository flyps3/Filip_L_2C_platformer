using UnityEngine.SceneManagement;
using UnityEngine;

public class Options : MonoBehaviour
{
    public GameObject OptionsScreen;

    private void Awake()
    {
        OptionsScreen.SetActive(true);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void Sound()
    {
        SceneManager.LoadScene(0);
    }

    public void controls()
    {
        SceneManager.LoadScene(0);
    }
}
