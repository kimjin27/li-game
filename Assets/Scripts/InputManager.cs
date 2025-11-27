using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public SequenceGenerator sequence;

    int currentIndex = 0;

    AudioSource audio;
    public AudioClip failClip;

    void Start()
    {
        audio = FindObjectOfType<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            HandleInput("up");

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
            HandleInput("down");

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
            HandleInput("left");

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
            HandleInput("right");

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            HandleInput("space");
    }

    void HandleInput(string input)
    {
        // 맵이 준비되지 않았으면 무시
        if (sequence == null)
            return;

        // currentIndex가 범위 넘으면 종료
        if (currentIndex >= sequence.GetLength())
            return;

        GameObject arrow = sequence.GetArrow(currentIndex);
        if (arrow == null)
            return;

        // 정답
        if (arrow.name.Contains(input))
        {

            // 🔊 음 재생
            audio.PlayOneShot(sequence.noteSequence[currentIndex]);
            arrow.SetActive(false);
            currentIndex++;

            // 마지막 화살표 클리어 → 맵 종료
            if (currentIndex >= sequence.GetLength())
                PlayerFinished();
        }
        //  오답
        else
        {
            sequence.ReplaceWithFail(currentIndex);
            var game = FindObjectOfType<GameController>();
            game.life--;

            audio.PlayOneShot(failClip);
            game.heartManager.UpdateHearts(game.life);

            // ❗ 목숨이 0이면 즉시 게임 종료
            if (game.life <= 0)
            {
                game.GameOver();   // << 맵 클리어 아님! 게임 종료 로직
                return;
            }

            // 목숨이 남아 있으면 다음 슬롯으로
            currentIndex++;

            // 마지막 슬롯이면 → 다음 맵 실행
            if (currentIndex >= sequence.GetLength())
            {
                PlayerFinished();   // OnMapClear() 호출
            }
        }
    }

    void PlayerFinished()
    {
        FindObjectOfType<GameController>().OnMapClear();
    }

    public void ResetIndex()
    {
        currentIndex = 0;
    }
}
