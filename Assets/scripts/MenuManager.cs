using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager:MonoBehaviour
{
    [SerializeField]GameObject mainMenu;
    [SerializeField]GameObject optionsMenu;
    public void PlayGame() => SceneManager.LoadSceneAsync("GameScene");
    public void ShowOptions()
    {
        mainMenu.SetActive(false);
        optionsMenu.SetActive(true);
    }
    public void BackToMain()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}