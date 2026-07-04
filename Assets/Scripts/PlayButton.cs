using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private Button playButton;

    void Awake()
    {
        // Add listener
        playButton.onClick.AddListener(LoadGame);
    }

    void OnDestroy()
    {
        // Always remove listeners to prevent leaks
        playButton.onClick.RemoveListener(LoadGame);
    }

    private void LoadGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
