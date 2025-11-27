// SpawnManager.cs  (아무 오브젝트에도 안 붙여도 됨: 정적 초기화)
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SpawnManager
{
    public static string NextSpawnId;   // Portal에서 설정

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Hook()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        var points = Object.FindObjectsOfType<SpawnPoint>();
        SpawnPoint p = null;

        if (!string.IsNullOrEmpty(NextSpawnId))
            p = points.FirstOrDefault(x => x.id == NextSpawnId);

        if (p == null) p = points.FirstOrDefault(); // 폴백

        if (p != null)
        {
            player.transform.position = p.transform.position;
            ApplyFacing(player, p.facing);
        }

        // 한 번 사용했으면 비워둠(선택)
        NextSpawnId = null;
    }

    static void ApplyFacing(GameObject player, SpawnPoint.Facing facing)
    {
        // 1) 간단한 좌우 Flip (스프라이트라면)
        var sr = player.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = (facing == SpawnPoint.Facing.Left);
        }

        // 2) 애니메이터 파라미터로 방향 세팅(쓰는 중이면)
        var anim = player.GetComponent<Animator>();
        if (anim != null)
        {
            switch (facing)
            {
                case SpawnPoint.Facing.Left: anim.SetFloat("MoveX", -1); anim.SetFloat("MoveY", 0); break;
                case SpawnPoint.Facing.Right: anim.SetFloat("MoveX", 1); anim.SetFloat("MoveY", 0); break;
                case SpawnPoint.Facing.Up: anim.SetFloat("MoveX", 0); anim.SetFloat("MoveY", 1); break;
                case SpawnPoint.Facing.Down: anim.SetFloat("MoveX", 0); anim.SetFloat("MoveY", -1); break;
            }
            anim.SetBool("IsMoving", false); // 도착 시 정지 포즈
        }
    }
}
