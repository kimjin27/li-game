using UnityEngine;

public class ClueInteractable : MonoBehaviour
{
    public ClueData clueData;          // 단서 정보 (ScriptableObject)
    public CluePopup_Legacy cluePopup; // 단서창 UI

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("플레이어가 단서 범위 안으로 들어옴!");

            triggered = true;

            // 단서창 열기
            cluePopup.ShowClue(clueData);

            // 단서 수집
            ClueManager.Instance.CollectClue(clueData.clueId);

            // 느낌표 제거
            gameObject.SetActive(false);
        }
    }
}
