using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UniversalPauseManager : MonoBehaviour
{
    public static UniversalPauseManager Instance { get; private set; }
    public static bool IsPaused { get; private set; }

    [Header("Menu de pausa")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseWindow;

    [Header("Botões")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button diaryButton;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Subpainéis")]
    [SerializeField] private GameObject diaryPanel;
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Cena do menu principal")]
    [SerializeField] private string mainMenuScene = "MenuPrincipal";

    private readonly List<Button> backButtons = new List<Button>();
    private GameObject currentSubpanel;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this &&
            Instance.gameObject.scene == gameObject.scene)
        {
            Debug.LogError(
                "Existe mais de um UniversalPauseManager ativo.",
                this
            );

            enabled = false;
            return;
        }

        // Uma cena nova assume a pausa; o controlador da cena anterior não
        // pode desabilitar este nem deixar Time.timeScale em zero.
        if (Instance != null && Instance != this) Instance.ResumeGame();
        Instance = this;
        IsPaused = false;
    }

    private void Start()
    {
        if (pausePanel == null || pauseWindow == null)
        {
            Debug.LogError(
                "UniversalPauseManager: preencha Pause Panel " +
                "e Pause Window.",
                this
            );

            enabled = false;
            return;
        }

        IsPaused = false;
        pausePanel.SetActive(false);
        HideSubpanels();
        pauseWindow.SetActive(true);

        // Aplica o mesmo feedback visual do Menu Principal a todos os
        // botões do menu de pausa e de seus subpainéis, sem alterar sliders.
        Button[] pauseButtons = pausePanel.GetComponentsInChildren<Button>(true);
        foreach (Button button in pauseButtons)
        {
            if (button != null && button.GetComponent<ButtonFeel>() == null)
                button.gameObject.AddComponent<ButtonFeel>();
        }

        if (resumeButton != null)
            AudioManager.BindMenuButton(resumeButton, ResumeGame);

        if (diaryButton != null)
            AudioManager.BindMenuButton(diaryButton, OpenDiary);

        if (soundButton != null)
            AudioManager.BindMenuButton(soundButton, OpenSound);

        if (controlsButton != null)
            AudioManager.BindMenuButton(controlsButton, OpenControls);

        if (mainMenuButton != null)
            AudioManager.BindMenuButton(mainMenuButton, GoToMainMenu);

        BindBackButtons();
        RefreshButtons();
    }

    private void BindBackButtons()
    {
        Canvas canvas = pausePanel.GetComponentInParent<Canvas>(true);
        if (canvas == null) return;
        foreach (Button button in canvas.GetComponentsInChildren<Button>(true))
        {
            if (button.name != "BackDiaryButton" && button.name != "BackSoundButton" &&
                button.name != "BackControlsButton") continue;
            AudioManager.BindMenuButton(button, BackToPause);
            backButtons.Add(button);
        }
    }

    private void Update()
    {
        if (HouseEntrance.IsChangingScene)
            return;

        RefreshButtons();

        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        bool estavaPausado = IsPaused;
        if (IsPaused && currentSubpanel != null)
        {
            BackToPause();
            AudioManager.PlayMenuButton();
        }
        else
        {
            TogglePause();
            if (IsPaused != estavaPausado) AudioManager.PlayMenuButton();
        }
    }

    private void RefreshButtons()
    {
        if (diaryButton != null)
        {
            diaryButton.interactable =
                diaryPanel != null &&
                GameProgress.Instance != null &&
                GameProgress.Instance.CanAccessDiary;
        }

        if (soundButton != null)
            soundButton.interactable = soundPanel != null;

        if (controlsButton != null)
            controlsButton.interactable = controlsPanel != null;
    }

    public void TogglePause()
    {
        if (HouseEntrance.IsChangingScene)
            return;

        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (HouseEntrance.IsChangingScene ||
            IsPaused ||
            pausePanel == null ||
            pauseWindow == null)
            return;

        previousTimeScale = Time.timeScale;
        IsPaused = true;

        HideSubpanels();
        pauseWindow.SetActive(true);
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        Canvas canvas = pausePanel.GetComponentInParent<Canvas>(true);
        if (canvas != null) canvas.sortingOrder = 1000;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        InvestigationGuard.BlockCurrentClick();

        if (CursorManager.Instance != null)
            CursorManager.Instance.SetNormal();
    }

    public void ResumeGame()
    {
        bool wasPaused = IsPaused;
        IsPaused = false;

        HideSubpanels();

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseWindow != null)
            pauseWindow.SetActive(true);

        if (wasPaused)
            Time.timeScale = previousTimeScale;

        InvestigationGuard.BlockCurrentClick();
    }

    private void OpenDiary()
    {
        if (GameProgress.Instance == null ||
            !GameProgress.Instance.CanAccessDiary)
            return;

        OpenSubpanel(diaryPanel);
    }

    private void OpenSound()
    {
        OpenSubpanel(soundPanel);
    }

    private void OpenControls()
    {
        OpenSubpanel(controlsPanel);
    }

    private void OpenSubpanel(GameObject panel)
    {
        if (!IsPaused || panel == null)
            return;

        HideSubpanels();
        pauseWindow.SetActive(false);

        currentSubpanel = panel;
        panel.SetActive(true);
    }

    public void BackToPause()
    {
        HideSubpanels();

        if (pauseWindow != null)
            pauseWindow.SetActive(true);
    }

    private void HideSubpanels()
    {
        if (diaryPanel != null)
            diaryPanel.SetActive(false);

        if (soundPanel != null)
            soundPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        currentSubpanel = null;
    }

    public void GoToMainMenu()
    {
        if (HouseEntrance.IsChangingScene)
            return;

        if (!Application.CanStreamedLevelBeLoaded(mainMenuScene))
        {
            Debug.LogError(
                "A cena '" + mainMenuScene +
                "' não foi encontrada na lista de cenas da build.",
                this
            );
            return;
        }

        ResumeGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    private void OnDisable()
    {
        if (Instance != this)
            return;

        ResumeGame();
        Instance = null;
    }

    private void OnDestroy()
    {
        foreach (Button button in backButtons)
            if (button != null) AudioManager.UnbindMenuButton(button, BackToPause);
        backButtons.Clear();
        if (resumeButton != null)
            AudioManager.UnbindMenuButton(resumeButton, ResumeGame);

        if (diaryButton != null)
            AudioManager.UnbindMenuButton(diaryButton, OpenDiary);

        if (soundButton != null)
            AudioManager.UnbindMenuButton(soundButton, OpenSound);

        if (controlsButton != null)
            AudioManager.UnbindMenuButton(controlsButton, OpenControls);

        if (mainMenuButton != null)
            AudioManager.UnbindMenuButton(mainMenuButton, GoToMainMenu);
    }
}