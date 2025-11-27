using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BugManager : MonoBehaviour
{
    [Header("스팟들")]
    public List<Transform> bugSpots;

    [Header("식물 HP들")]
    public List<PlantHP> plants; // ★ PlantHP들을 모두 등록해두기

    [Header("벌레 Prefab들")]
    public List<GameObject> normalBugs;
    public GameObject crowPrefab;

    public enum Difficulty { Easy, Normal, Hard }
    public Difficulty difficulty = Difficulty.Normal;

    int bugsToSpawn = 4;

    [Header("게임 시간")]
    public float gameDuration = 30f;
    float timer = 0f;

    [Header("점수")]
    public int score = 0;

    public bool isGameOver = false;
    public AudioSource bgmSource;

    void Start()
    {
        switch (difficulty)
        {
            case Difficulty.Easy: bugsToSpawn = 3; break;
            case Difficulty.Normal: bugsToSpawn = 4; break;
            case Difficulty.Hard: bugsToSpawn = 5; break;
        }

        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        if (timer < gameDuration)
            timer += Time.deltaTime;

        // 식물이 모두 죽으면 게임 종료
        if (plants.Count == 0)
        {
            GameOver();
        }
    }

    IEnumerator SpawnLoop()
    {
        while (timer < gameDuration)
        {
            SpawnBugs();
            yield return new WaitForSeconds(1f);
        }

        if (!isGameOver)
        {
            GameClear();
        }
    }

    void SpawnBugs()
    {
        for (int i = 0; i < bugsToSpawn; i++)
        {
            Transform randomSpot = bugSpots[Random.Range(0, bugSpots.Count)];

            if (randomSpot.childCount > 0)
                continue;

            GameObject prefab;

            if (timer >= 10f && Random.value < 0.25f)
                prefab = crowPrefab;
            else
                prefab = normalBugs[Random.Range(0, normalBugs.Count)];

            GameObject bug = Instantiate(prefab, randomSpot.position, Quaternion.identity, randomSpot);
            bug.SetActive(true);

            Collider2D col = bug.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
        }
    }

    // ★ 랜덤 식물 데미지 시스템
    public void DamageRandomPlant(int amount)
    {
        if (plants.Count == 0) return;

        int idx = Random.Range(0, plants.Count);
        plants[idx].Damage(amount);
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    void GameOver()
    {
        if (isGameOver) return; // 이미 실행된 경우 중복 방지
        isGameOver = true;

        bgmSource.Stop();
        Debug.Log("게임 종료!");

        // 화면에 남은 벌레 제거
        foreach (Transform spot in bugSpots)
        {
            if (spot.childCount > 0)
                Destroy(spot.GetChild(0).gameObject);
        }
    }

    public void RemovePlant(PlantHP plant)
    {
        if (plants.Contains(plant))
        {
            plants.Remove(plant);
            Debug.Log("식물 제거됨. 남은 식물 수: " + plants.Count);

            if (plants.Count == 0)
            {
                GameOver();
            }
        }
    }

    void GameClear()
    {
        Debug.Log("게임 클리어!");

        bgmSource.Stop();

        // 화면에 남은 벌레 제거
        foreach (Transform spot in bugSpots)
        {
            if (spot.childCount > 0)
                Destroy(spot.GetChild(0).gameObject);
        }

        // TODO: 클리어 UI 띄우기, 점수 제출, 씬 전환 등
    }
}
