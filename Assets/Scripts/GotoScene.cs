using UnityEngine;
using UnityEngine.SceneManagement;

public class GotoScene : MonoBehaviour
{
    [Header("전환할 씬 이름")]
    public string sceneToLoad;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Debug.Log($"[GotoScene] {gameObject.name} hit by {other.name}. Try load: {sceneToLoad}");

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning("[GotoScene] sceneToLoad가 비어있음");
            return;
        }
        SceneManager.LoadScene(sceneToLoad);
    }
}
