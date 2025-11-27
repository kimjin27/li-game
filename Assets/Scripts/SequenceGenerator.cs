using System.Collections;
using UnityEngine;

public class SequenceGenerator : MonoBehaviour
{
    [Header("Arrow Prefabs")]
    public GameObject upPrefab;
    public GameObject downPrefab;
    public GameObject leftPrefab;
    public GameObject rightPrefab;
    public GameObject spacePrefab;
    public GameObject failPrefab;
    public AudioClip[] noteSequence;

    Transform[] slots;
    GameObject[] spawnedArrows;


    void Awake()
    {
        // map의 모든 자식을 슬롯으로 자동 등록
        int count = transform.childCount;
        slots = new Transform[count];

        for (int i = 0; i < count; i++)
        {
            slots[i] = transform.GetChild(i);
        }
    }

    public void Generate()
    {
        spawnedArrows = new GameObject[slots.Length];

        for (int i = 0; i < slots.Length; i++)
        {
            GameObject prefab = GetRandomArrow();

            //UI용 Instantiate 방식
            GameObject arrow = Instantiate(prefab, slots[i], false);

            arrow.SetActive(true);
            spawnedArrows[i] = arrow;
        }
    }

    GameObject GetRandomArrow()
    {
        int r = Random.Range(0, 5);

        switch (r)
        {
            case 0: return upPrefab;
            case 1: return downPrefab;
            case 2: return leftPrefab;
            case 3: return rightPrefab;
            case 4: return spacePrefab;
        }
        return upPrefab;
    }

    public void ReplaceWithFail(int index)
    {
        if (spawnedArrows[index] != null)
            Destroy(spawnedArrows[index]);

        GameObject fail = Instantiate(failPrefab, slots[index]);
        fail.SetActive(true);
        spawnedArrows[index] = fail;
    }

    public GameObject GetArrow(int index)
    {
        return spawnedArrows[index];
    }

    public int GetLength()
    {
        return spawnedArrows.Length;
    }

    public void GenerateWithDelay(float delay)
    {
        StartCoroutine(GenerateWave(delay));
    }

    IEnumerator GenerateWave(float delay)
    {
        spawnedArrows = new GameObject[slots.Length];

        for (int i = 0; i < slots.Length; i++)
        {
            GameObject prefab = GetRandomArrow();
            GameObject arrow = Instantiate(prefab, slots[i], false);
            arrow.SetActive(true);

            spawnedArrows[i] = arrow;

            yield return new WaitForSeconds(delay);   // ← 각 화살표 사이 딜레이!
        }
    }

}
