// SpawnPoint.cs  (도착 씬의 빈 오브젝트에 붙이기)
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public string id;               // "FromLeft", "FromRight" 등
    public Facing facing = Facing.Right;  // 도착 시 플레이어가 바라볼 방향(선택)

    public enum Facing { Left, Right, Up, Down }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(transform.position, 0.15f);
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.25f, id);
    }
#endif
}
