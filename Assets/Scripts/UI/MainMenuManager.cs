using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private MusicManager musicManager;
    public void Start()
    {
        if (musicManager == null)
        {
            musicManager = FindObjectOfType<MusicManager>();

            if (musicManager == null)
            {
                Debug.LogError("MusicManager was not found.");
                return;
            }
        }

        Time.timeScale = 1f;
        musicManager.PlayMusic("MainMenu");
    }
    public void Awake()
    {  
        // Ensure the game runs at normal speed when the main menu is loaded
        Time.timeScale = 1f;
        
    }

    public void OnClickStartGame()
    {
       Debug.Log("Start Game");
        SceneManager.instance.LoadScene("SampleScene");
    }

    public void OnClickQuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}