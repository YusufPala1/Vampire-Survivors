using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class GameManagement : MonoBehaviour
{
    [HideInInspector]public int TotalKillCount;
    [HideInInspector] public float gameTime;
    public TextMeshProUGUI timer;
    public GameObject PauseMenu;
    private LevelUp _levelUp;
    private void Awake()
    {
        _levelUp = GetComponent<LevelUp>();
    }
    private void Start()
    {
        TotalKillCount = 0;
        if (PauseMenu != null) PauseMenu.SetActive(false);
    }
    private void Update()
    {
        gameTime += Time.deltaTime;
        UpdateTimerDisplay(gameTime);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!PauseMenu.activeInHierarchy)
                OpenPauseMenu();
            else
                ClosePauseMenu();
        }
    }
    private void OpenPauseMenu()
    {
        if (_levelUp.levelUpPanel.activeInHierarchy) return;
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;

        _levelUp.playerStat.UpdatePlayerStats();
    }
    private void ClosePauseMenu()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    private void UpdateTimerDisplay(float timeToDisplay)
    {
        int minutes = Mathf.FloorToInt(timeToDisplay / 60f);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60f);

        timer.text = $"{minutes:00}:{seconds:00}";
    }
}
