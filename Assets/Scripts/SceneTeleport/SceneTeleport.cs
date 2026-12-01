using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneTeleport : MonoBehaviour
{
    private bool fadeOutFinish = false;

    public void GoBattle()
    {
        fadeOutFinish = false;
        this.gameObject.SetActive(true);
        StartCoroutine(LoadSceneAsync("Battle"));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        operation.allowSceneActivation = false;
        float loadTime = 0f;
        while (!fadeOutFinish && loadTime < 2f)
        {
            loadTime += Time.unscaledDeltaTime;
            yield return null;
        }
        yield return new WaitForSecondsRealtime(0.1f);
        operation.allowSceneActivation = true;
    }

    public void ReturnLobby()
    {
        fadeOutFinish = false;
        this.gameObject.SetActive(true);
        StartCoroutine(LoadSceneAsync("Lobby"));
    }

    public void FadeOutFinish()
    {
        fadeOutFinish = true;
    }
}
