using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance { get; private set; }

    [SerializeField] private GameObject[] showElements;
    [SerializeField] private GameObject[] hideElements;

    public bool isPause { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        isPause = GameIsPause();
        SetPauseState(isPause);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePauseMenu();
        }
    }

    private bool GameIsPause()
    {
        foreach (GameObject el in showElements)
        {
            if (el != null && el.activeSelf)
            {
                return false;
            }
        }
        return true;
    }

    public void TogglePauseMenu()
    {
        isPause = !isPause;
        SetPauseState(isPause);
    }

    private void SetPauseState(bool pause)
    {
        foreach (GameObject el in showElements)
        {
            if (el != null)
            {
                el.SetActive(!pause);
            }
        }

        foreach (GameObject el in hideElements)
        {
            if (el != null)
            {
                el.SetActive(pause);
            }
        }

        Time.timeScale = pause ? 0f : 1f;
    }
}