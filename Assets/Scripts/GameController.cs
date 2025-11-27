using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{

    public float gameTime = 30f;
    bool timerRunning = false;

    public List<SequenceGenerator> allMaps;  // map1, map2, map3 등

    private List<SequenceGenerator> shuffledMaps;
    private int currentMapIndex = 0;

    public int life = 3;
    public HeartManager heartManager;

    public enum Difficulty { Easy, Normal, Hard }
    public Difficulty difficulty = Difficulty.Normal;

    int mapsToPlay = 3;   // 기본: Easy

    public GameObject gameClearUI;
    public GameObject gameOverUI;


    void Start()
    {

        switch (difficulty)
        {
            case Difficulty.Easy:
                mapsToPlay = 3; break;
            case Difficulty.Normal:
                mapsToPlay = 4; break;
            case Difficulty.Hard:
                mapsToPlay = 5; break;
        }

        ShuffleMaps();
        StartNextMap();
        heartManager.UpdateHearts(life); // 초기 하트 표시
        StartTimer();
    }

    void StartTimer()
    {
        timerRunning = true;
    }
    void Update()
    {
        if (timerRunning)
        {
            gameTime -= Time.deltaTime;

            if (gameTime <= 0f)
            {
                timerRunning = false;
                GameOver();
            }
        }
    }

    void ShuffleMaps()
    {
        // 깊은 복사
        shuffledMaps = new List<SequenceGenerator>(allMaps);

        // 피셔–예이츠(Fisher–Yates) 셔플
        for (int i = 0; i < shuffledMaps.Count; i++)
        {
            int r = Random.Range(i, shuffledMaps.Count);
            var temp = shuffledMaps[i];
            shuffledMaps[i] = shuffledMaps[r];
            shuffledMaps[r] = temp;
        }
    }

    public void StartNextMap()
    {
        if (currentMapIndex >= shuffledMaps.Count)
        {
            Debug.Log("모든 맵 완료!");
            return;
        }

        // 모든 맵 비활성화
        foreach (var map in allMaps)
            map.gameObject.SetActive(false);

        // 현재 맵 활성화
        var mapToRun = shuffledMaps[currentMapIndex];
        mapToRun.gameObject.SetActive(true);

        // InputManager에 새 맵 연결 + currentIndex 초기화
        var input = FindObjectOfType<InputManager>();
        input.sequence = mapToRun;
        input.ResetIndex();

        // 파도타기 적용할 맵만 이쪽 실행
        if (mapToRun.name.Contains("map5") ||
            mapToRun.name.Contains("map6") ||
            mapToRun.name.Contains("map2") ||
            mapToRun.name.Contains("map4"))
        {
            mapToRun.GenerateWithDelay(0.2f);  // 0.1초 간격으로 파도타기
        }
        else
        {
            mapToRun.Generate(); // 기존 즉시 생성
        }

    }

    public void OnMapClear()
    {
        currentMapIndex++;

        if (currentMapIndex >= mapsToPlay)
        {
            GameClear();
            return;
        }


        StartNextMap();
    }
    public void GameClear()
    {
        Debug.Log("게임 클리어!");

        timerRunning = false;

        foreach (var map in allMaps)
            map.gameObject.SetActive(false);

        // 클리어 UI 띄우기
        gameClearUI.SetActive(true);  
    }

    public void GameOver()
    {

        // 모든 맵 비활성화
        foreach (var map in allMaps)
            map.gameObject.SetActive(false);

        // 게임오버 UI 띄우기
        gameOverUI.SetActive(true); 
        FindObjectOfType<InputManager>().enabled = false;
    }

}
