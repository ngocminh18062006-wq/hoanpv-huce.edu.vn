using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] private int bossSpawnRequire = 50;
    private int killCount;
    public bool bossSpawned { get; private set; }
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject winGameMenu;
    private void Awake()
    {
        Instance = this;
    }
    public void EnemyKilled()
    {
        killCount++;
        if (killCount >= bossSpawnRequire && !bossSpawned)
        {
            bossSpawned = true;
        }
    }
     private void Start()
    {
        MainMenu();
    }

    public void MainMenu()
    {
        mainMenu.SetActive(true);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winGameMenu.SetActive(false);
        Time.timeScale = 0f;
    }
    public void GameOverMenu()
    {
        gameOverMenu.SetActive(true);
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winGameMenu.SetActive(false);
        AudioManager.Instance.StopAllAudio();
        Time.timeScale = 0f;
    }
    public void PauseMenu()
    {
        pauseMenu.SetActive(true);
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        winGameMenu.SetActive(false);
        Time.timeScale = 0f;
    }
    public void StartGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winGameMenu.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.Instance.PlayBackGroundAudio();
    }
    public void ResumeGame()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winGameMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void WinGameMenu()
    {
        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        winGameMenu.SetActive(true);
        AudioManager.Instance.StopAllAudio();
        Time.timeScale = 0f;
    }
}
