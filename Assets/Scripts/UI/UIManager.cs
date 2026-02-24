using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject levelMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject settingsMenu;

    [Header("Pause Menu")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button menuButton;
    [SerializeField] private Button exitButton;

    [Header("Game HUD")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text currentAmmoText;
    [SerializeField] private TMP_Text maxAmmoText;
    [SerializeField] private TMP_Text grenadesText;

    [Header("Level Menu")]
    [SerializeField] private Button DevLevelButton;
    [SerializeField] private Button GameLevelButton;
    [SerializeField] private Button LevelExitButton;

    [Header("UI Sound")]
    [SerializeField] private AudioSource uiSound;

    private void Start()
    {
        // Register when this UIManager becomes active
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterUI(this);

        if (weaponController != null)
        {
            weaponController.OnStatChanged += OnStatChanged;
            weaponController.PushAllStatsToUI();
        }

        PlayerHealth.OnHealthChanged += UpdateHealthUI;

        if (startButton && continueButton && settingsButton && menuButton && exitButton)
        {

            if (startButton.onClick.GetPersistentEventCount() <= 0 ||
               continueButton.onClick.GetPersistentEventCount() <= 0 ||
               settingsButton.onClick.GetPersistentEventCount() <= 0 ||
               menuButton.onClick.GetPersistentEventCount() <= 0 ||
               exitButton.onClick.GetPersistentEventCount() <= 0)
            {
                RestartMenu();
            }
        }
    }

    private void RestartMenu()
    {
        startButton.onClick.RemoveAllListeners();
        startButton.onClick.AddListener(ToggleLevelMenu);

        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(TogglePause);

        settingsButton.onClick.RemoveAllListeners();
        settingsButton.onClick.AddListener(ToggleSettings);

        menuButton.onClick.RemoveAllListeners();
        menuButton.onClick.AddListener(GoToMenu);

        exitButton.onClick.RemoveAllListeners();
        exitButton.onClick.AddListener(GameManager.Instance.QuitGame);
    }

    private void OnDisable()
    {
        // Unregister when scene unloads / object disables
        if (GameManager.Instance != null)
            GameManager.Instance.UnregisterUI(this);
        if (weaponController != null) 
            weaponController.OnStatChanged -= OnStatChanged;
        PlayerHealth.OnHealthChanged -= UpdateHealthUI;
    }

    void OnStatChanged(StatChanged s)
    {
        currentAmmoText.text = s.Current.ToString();
        maxAmmoText.text = s.Max.ToString();
        grenadesText.text = s.Grenades.ToString();
    }

    void UpdateHealthUI(int current, int max)
    {
        healthText.text = current.ToString();
    }

    public void RestartHud()
    {
        hud = GameObject.FindGameObjectWithTag("UI HUD");
        pauseMenu = GameObject.FindGameObjectWithTag("UI Pause");
    }

    public void Click() => uiSound.Play();

    public void GoToMenu()
    {
        GameManager.Instance.SetMenu();
        GameManager.Instance.LoadScene("Menu");
    }
    public void GoToDev()
    {
        GameManager.Instance.StartGame();
        GameManager.Instance.LoadScene("DevLevel");
    }
    public void GoToGame()
    {
        GameManager.Instance.StartGame();
        GameManager.Instance.LoadScene("GameLevel");
    }

    public void ToggleLevelMenu()
    {
        if (levelMenu != null || pauseMenu != null)
        {
            levelMenu.SetActive(!levelMenu.activeSelf);
            pauseMenu.SetActive(!pauseMenu.activeSelf);
        }
    }

    public void TogglePause()
    {
        if(hud != null) hud.SetActive(!hud.activeSelf);
        if(pauseMenu != null) pauseMenu.SetActive(!pauseMenu.activeSelf);
    }

    public void ToggleSettings()
    {
        if (pauseMenu != null) pauseMenu.SetActive(!pauseMenu.activeSelf);
        if (settingsMenu != null) settingsMenu.SetActive(!settingsMenu.activeSelf);
    }
}
