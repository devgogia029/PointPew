using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{

    public static MenuManager instance; //so other scripts can call menu manager
    static bool skipStartMenu = false; //statics survive a scene reload, so restart remembers to skip the start screen
    public GameObject startPanel; //startpanel goes here
    public GameObject pausePanel; // for pause panel
    public GameObject gameOverPanel; // game panel object
    public TextMeshProUGUI bestText; //best text object
    public TextMeshProUGUI statsText; // stats go here
    bool playing = false; //true once Play button is pressed, until death
    bool paused = false; //true when game paused

    void Awake()
    {
        instance = this; //register this as the one MenuManager
    }

    void Start()
    {
        startPanel.SetActive(false); //make sure all panels start hidden
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        if (skipStartMenu)
            StartGame(); //came from restart so jump straight in the game
        else
            ShowStartMenu(); //first launch or Main Menu, so show the start screen
    }

    void Update()
    {
        if (!playing)
            return; //no pausing on the start or game over screens
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) //if p or esc pressed, pause
        {
            if (paused)
                Resume(); //already paused, so unpause
            else
                Pause(); //not paused, so pause
        }
    }

    void ShowStartMenu()
    {
        Time.timeScale = 0f; //freeze everything
        startPanel.SetActive(true); //show start screen
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f); //saved best time, 0 if none
        int bestKills = PlayerPrefs.GetInt("BestKills", 0); //saved best kills
        bestText.text = "BEST " + FormatTime(bestTime) + "  |  " + bestKills + " KILLS"; //shows - BEST 00:00 | 100 Kills
    }

    public void StartGame()
    {
        startPanel.SetActive(false); //hide start screen
        Time.timeScale = 1f; //unfreeze game
        playing = true; //allow pausing
    }

    public void Pause()
    {
        paused = true;
        pausePanel.SetActive(true); //show pause menu
        Time.timeScale = 0f; //freeze game
    }

    public void Resume()
    {
        paused = false;
        pausePanel.SetActive(false); //hide pause menu
        Time.timeScale = 1f; //unfreeze
    }

    public void Restart()
    {
        Time.timeScale = 1f; //reset the speed before loading
        skipStartMenu = true; //skip start screen and go into the game straight
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //reload scene
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        skipStartMenu = false; //show start screen after reload
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quit pressed"); //console confirms
        Application.Quit(); //closes game in real build
    }

    public void ShowGameOver()
    {
        playing = false; //no pausing on game over screen
        paused = false;
        pausePanel.SetActive(false); //just in case
        float time = Time.timeSinceLevelLoad; //how long player survived
        int kills = HUD.kills; //kill count from HUD
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f); //old best, read before saving
        int bestKills = PlayerPrefs.GetInt("BestKills", 0);
        bool newBest = time > bestTime; //beat best time?
        if (newBest)
            PlayerPrefs.SetFloat("BestTime", time); //save new best
        if (kills > bestKills)
            PlayerPrefs.SetInt("BestKills", kills); //same with kills
        PlayerPrefs.Save(); //write to disk now, in case game closes
        string text = "TIME " + FormatTime(time) + "\nKILLS " + kills + "\n"; //first two lines
        if (newBest)
            text += "NEW BEST TIME!"; //celebrate
        else
            text += "BEST " + FormatTime(bestTime); //otherwise show old best
        statsText.text = text; //put on screen
        gameOverPanel.SetActive(true); //show game over screen
    }

    string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60f); //whole minutes
        int seconds = Mathf.FloorToInt(t % 60f); //leftover seconds
        return minutes.ToString("00") + ":" + seconds.ToString("00"); //always 2 digits
    }
}

