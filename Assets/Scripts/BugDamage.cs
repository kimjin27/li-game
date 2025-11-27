using UnityEngine;

public class BugDamage : MonoBehaviour
{
    public float damageStartTime = 2f;   // 몇 초 뒤 HP 감소 시작
    public float damageInterval = 1f;    // 몇 초마다 데미지?
    private float timer = 0f;
    private bool started = false;

    public int damageAmount = 1; // 일반벌레 -1, Crow -2로 설정

    BugManager manager;

    void Start()
    {
        manager = FindObjectOfType<BugManager>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!started && timer >= damageStartTime)
        {
            started = true;
            timer = 0f;
        }

        if (started && timer >= damageInterval)
        {
            // 랜덤 식물 HP 감소 요청
            manager.DamageRandomPlant(damageAmount);
            timer = 0f;
        }
    }

}
