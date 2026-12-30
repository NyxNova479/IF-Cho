using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Title, pause and end screens. The game is stopped while one of them is open.
/// </summary>
public class GameMenu : MonoBehaviour
{
    [SerializeField, Tooltip("Name of the game, shown on the title screen.")]
    private string _GameTitle = "Fondu, liquéfié et évaporé";
    [SerializeField, Tooltip("Shows the title screen at launch. Only for the first level.")]
    private bool _ShowTitle;

    [Header("References")]
    [SerializeField] private GameObject _Hud;
    [SerializeField] private GameObject _TitlePanel;
    [SerializeField] private GameObject _PausePanel;
    [SerializeField] private GameObject _EndPanel;
    [SerializeField] private TMP_Text _TitleText;
    [SerializeField] private TMP_Text _ResultText;
    [SerializeField] private GameObject _NextButton;
    [SerializeField] private AudioSource _AudioSource;
    [SerializeField] private AudioClip _ClickClip;
    [SerializeField] private AudioClip _EndClip;

    // Kept between scenes, so that "Restart" doesn't show the title again.
    private static bool _TitleSeen;

    private PlayerRespawn _Player;
    private LevelExit _Exit;
    private GameObject _OpenPanel;
    private int _Deaths;

    private void Awake()
    {
        _Player = FindFirstObjectByType<PlayerRespawn>();
        _Exit = FindFirstObjectByType<LevelExit>();
        _TitleText.text = _GameTitle;
        _AudioSource.ignoreListenerPause = true;
    }

    private void OnEnable()
    {
        _Player.OnDied += CountDeath;
        if (_Exit != null) _Exit.OnFinished += ShowEnd;
    }

    private void OnDisable()
    {
        _Player.OnDied -= CountDeath;
        if (_Exit != null) _Exit.OnFinished -= ShowEnd;
    }

    private void Start()
    {
        Open(_ShowTitle && !_TitleSeen ? _TitlePanel : null);
        _TitleSeen = true;
    }

    private void Update()
    {
        bool pausePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame
            || Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        if (!pausePressed) return;

        if (_OpenPanel == null) Open(_PausePanel);
        else if (_OpenPanel == _PausePanel) Resume();
    }

    /// <summary>
    /// Opens a screen and stops the game. Null closes the current one and resumes the game.
    /// </summary>
    private void Open(GameObject panel)
    {
        _OpenPanel = panel;
        _TitlePanel.SetActive(panel == _TitlePanel);
        _PausePanel.SetActive(panel == _PausePanel);
        _EndPanel.SetActive(panel == _EndPanel);
        _Hud.SetActive(panel == null);

        Time.timeScale = panel == null ? 1f : 0f;
        AudioListener.pause = panel != null;

        // Selects the first button, for the keyboard and the gamepad.
        if (panel != null) EventSystem.current.SetSelectedGameObject(panel.GetComponentInChildren<Button>().gameObject);
    }

    private void CountDeath()
    {
        _Deaths++;
    }

    private void ShowEnd()
    {
        int time = Mathf.RoundToInt(Time.timeSinceLevelLoad);
        _ResultText.text = $"Temps : {time / 60} min {time % 60:00} s\nMorts : {_Deaths}";
        _NextButton.SetActive(!string.IsNullOrEmpty(_Exit.NextScene));

        Open(_EndPanel);
        _AudioSource.PlayOneShot(_EndClip);
    }

    // Called by the buttons.

    public void Resume()
    {
        PlayClick();
        Open(null);
    }

    public void Restart()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        LoadScene(_Exit.NextScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadScene(string sceneName)
    {
        PlayClick();
        SceneManager.LoadScene(sceneName);
    }

    private void PlayClick()
    {
        _AudioSource.PlayOneShot(_ClickClip);
    }
}
