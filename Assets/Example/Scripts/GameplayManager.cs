using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    private NetworkManager _networkManager;

    private void Awake()
    {
        _networkManager = GetComponent<NetworkManager>();
    }

    public void BackToMenu()
    {
        _ = _networkManager.GameRoom.Leave(false);
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }

    public void Exit()
    {
        _ = _networkManager.GameRoom.Leave(false);
        Application.Quit();
    }
}
