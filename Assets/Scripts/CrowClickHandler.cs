using UnityEngine;
using UnityEngine.InputSystem;

public class CrowClickHandler : MonoBehaviour
{
    int hp = 5;
    public int scoreValue = 30;

    public AudioClip deathSound;   // ← 효과음
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {

        if (FindObjectOfType<BugManager>().isGameOver)
            return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            CheckHit(Mouse.current.position.ReadValue());

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            CheckHit(Touchscreen.current.primaryTouch.position.ReadValue());
    }

    void CheckHit(Vector2 screenPos)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        Vector2 pos = new Vector2(worldPos.x, worldPos.y);

        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

        if (hit.collider != null && hit.collider.gameObject == this.gameObject)
        {
            hp--;

            if (hp <= 0)
            {
                FindObjectOfType<BugManager>().AddScore(scoreValue);

                //  효과음 재생
                if (audioSource != null && deathSound != null)
                    audioSource.PlayOneShot(deathSound);

                AudioSource.PlayClipAtPoint(deathSound, transform.position, 1f);
                Destroy(gameObject);

            }
        }
    }
}
