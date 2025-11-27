using UnityEngine;
using UnityEngine.InputSystem;

public class MoveController : MonoBehaviour
{
    public float movementSpeed = 3.0f;

    Rigidbody2D rb;
    Animator animator;

    Vector2 movement;
    string animationsState = "AnimationState";

    // 바라보는 방향만 따로 저장
    enum Dir { Up, Down, Left, Right }
    Dir facing = Dir.Down;  // 기본값: 아래

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

void FixedUpdate()
    {

    ReadArrowKeys();
    rb.linearVelocity = movement * movementSpeed;
    UpdateAnimator();
}


    void ReadArrowKeys()
    {
        var kb = Keyboard.current;
        if (kb == null) { movement = Vector2.zero; return; }

        float x = 0f, y = 0f;
        if (kb.leftArrowKey.isPressed)  x -= 1f;
        if (kb.rightArrowKey.isPressed) x += 1f;
        if (kb.downArrowKey.isPressed)  y -= 1f;
        if (kb.upArrowKey.isPressed)    y += 1f;

        movement = new Vector2(x, y);
        if (movement.sqrMagnitude > 1f) movement.Normalize();

        // 이동 방향이 있으면 facing도 갱신
        if (x > 0f)      facing = Dir.Right;
        else if (x < 0f) facing = Dir.Left;
        else if (y > 0f) facing = Dir.Up;
        else if (y < 0f) facing = Dir.Down;
    }
    void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log("충돌 감지됨: " + collision.gameObject.name);
}


    void UpdateAnimator()
    {
        bool isMoving = movement.sqrMagnitude > 0.0001f;

        if (isMoving)
        {
            switch (facing)
            {
                case Dir.Up:    animator.SetInteger(animationsState, 1); break; // WalkUp
                case Dir.Down:  animator.SetInteger(animationsState, 2); break; // WalkDown
                case Dir.Left:  animator.SetInteger(animationsState, 3); break; // WalkLeft
                case Dir.Right: animator.SetInteger(animationsState, 4); break; // WalkRight
            }
        }
        else
        {
            switch (facing)
            {
                case Dir.Up:    animator.SetInteger(animationsState, 5); break; // IdleUp
                case Dir.Down:  animator.SetInteger(animationsState, 6); break; // IdleDown
                case Dir.Left:  animator.SetInteger(animationsState, 7); break; // IdleLeft
                case Dir.Right: animator.SetInteger(animationsState, 8); break; // IdleRight
            }
        }
    }
}
