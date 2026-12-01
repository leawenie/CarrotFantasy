using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneTeleport
{
    public void StartBattle()
    {
        SceneManager.LoadScene("Battle");
    }

    public void ReturnLobby()
    {
        SceneManager.LoadScene("Lobby");
    }
}
