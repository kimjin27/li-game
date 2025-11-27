// Portal2D.cs  (트리거 오브젝트에 붙이기)
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class Portal2D : MonoBehaviour
{
    [Header("전환할 씬 이름 (필수)")]
    public string sceneToLoad;

    [Header("도착 씬의 스폰포인트 ID (선택)")]
    public string spawnId; // 비워두면 스폰ID 전달 안 함

    void Reset()
    {
        // 실수 방지: 자동으로 트리거로 설정
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!string.IsNullOrEmpty(spawnId))
            SpawnManager.NextSpawnId = spawnId;   // 있으면 전달

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning($"[{name}] sceneToLoad가 비어있습니다.");
            return;
        }

        Debug.Log($"[{name}] Player 감지 → {sceneToLoad} 로드 (spawnId={spawnId})");
        SceneManager.LoadScene(sceneToLoad);
    }
}
