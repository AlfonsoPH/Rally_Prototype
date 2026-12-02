using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToLobby : MonoBehaviour
{
    public string lobbySceneName = "Lobby";

    public void GoToLobby()
    {
        SceneManager.LoadScene(lobbySceneName);
    }
}