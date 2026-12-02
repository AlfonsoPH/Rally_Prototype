using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    public void LoadLesson(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ReturnToLobby()
    {
        SceneManager.LoadScene("Lobby");
    }
}