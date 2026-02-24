using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private UIManager ui;

    public enum GameState { Playing, Paused, Menu, Died }

    [SerializeField] private GameState state = GameState.Menu;
    public GameState State => state;

    private bool debugMode = false;
    public bool DebugMode => debugMode;

    [SerializeField] bool lockCursorOnStart = true;
    private bool pauseBlocked = false;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetMenu();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseBlocked) return;
            if (ui == null) return;
            SetPaused(state == GameState.Playing);
        }
    }

    public void SetPaused(bool paused)
    {
        if (ui != null && state != GameState.Menu)
            ui.TogglePause();

        state = paused ? GameState.Paused : GameState.Playing;
        //Time.timeScale = paused ? 0.001f : 1f;
        //AudioListener.pause = paused;
        SetCursorLocked(!paused);
    }

    public void SetMenu()
    {
        state = GameState.Menu;
        pauseBlocked = true;
        AudioListener.pause = false;
    }

    public void StartGame()
    {
        state = GameState.Playing;
        pauseBlocked = false;
    }

    // Scene Part
    public void LoadScene(string name)
    {
        AudioListener.pause = false;
        SceneManager.LoadScene(name);
    }
    public void RestartScene()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public string GetSceneName() => SceneManager.GetActiveScene().name;

    public void QuitGame() => Application.Quit();
    

    void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = locked;
        Debug.Log(Cursor.lockState);
    }

    public void RegisterUI(UIManager manager)
    {
        ui = manager;
        pauseBlocked = false;
    }

    public void UnregisterUI(UIManager manager)
    {
        if (ui == manager) ui = null;
        pauseBlocked = true;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log(scene.name);
        ui = FindFirstObjectByType<UIManager>();
        
    }
}
