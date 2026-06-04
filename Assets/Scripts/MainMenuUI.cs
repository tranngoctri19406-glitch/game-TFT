using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameplaySceneName = "SampleScene";

    public void OnPlayButtonPressed()
    {
        Debug.Log("[MainMenuUI] Bấm nút Chơi.");
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnQuitButtonPressed()
    {
        Debug.Log("[MainMenuUI] Bấm nút Thoát.");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}