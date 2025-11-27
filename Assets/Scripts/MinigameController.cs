using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class MinigameController : MonoBehaviour
{
    public enum Difficulty { Easy, Normal, Hard }

    [Header("이동 설정")]
    public Difficulty difficulty = Difficulty.Normal;
    public float baseSpeed = 3f;
    public float stepDistance = 1f;
    public float inputCooldown = 0.15f;

    Rigidbody2D rb;
    Animator animator;

    bool isMoving = false;
    bool canPress = true;
    Vector2 currentDir = Vector2.left;
    string animationsState = "AnimationState";

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // ✅ Step이 끝나기 전엔 절대 입력 안 받음
        if (kb.spaceKey.wasPressedThisFrame && canPress && !isMoving)
        {
            canPress = false; // 입력 잠금
            StartCoroutine(Step(currentDir));
        }
    }

    IEnumerator Step(Vector2 dir)
    {
        isMoving = true;

        animator.SetInteger(animationsState, dir.x > 0 ? 4 : 3);
        float stepSpeed = GetSpeedByDifficulty();
        float moved = 0f;

        while (moved < stepDistance)
        {
            float delta = stepSpeed * Time.deltaTime;
            rb.MovePosition(rb.position + dir * delta);
            moved += delta;
            yield return null;
        }

        animator.SetInteger(animationsState, dir.x > 0 ? 8 : 7);
        rb.linearVelocity = Vector2.zero;

        // ✅ Step 끝난 후에만 다시 입력 허용
        yield return new WaitForSeconds(inputCooldown);
        isMoving = false;
        canPress = true;
    }

    float GetSpeedByDifficulty()
    {
        switch (difficulty)
        {
            case Difficulty.Easy: return baseSpeed * 0.8f;
            case Difficulty.Hard: return baseSpeed * 1.5f;
            default: return baseSpeed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("TurnRight"))
        {
            currentDir = Vector2.right;
            animator.SetInteger(animationsState, 4);
        }
        else if (collision.CompareTag("TurnLeft"))
        {
            currentDir = Vector2.left;
            animator.SetInteger(animationsState, 3);
        }
    }
}
