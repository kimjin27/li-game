using UnityEngine;

public class HeartManager : MonoBehaviour
{
    public GameObject[] hearts;     // heart_1, heart_2, heart_3
    public GameObject[] failHearts; // fail_1, fail_2, fail_3

    // life == 3 ¡æ heart(0,1,2) ON / fail OFF
    // life == 2 ¡æ heart(2) OFF ¡æ fail(2) ON
    // life == 1 ¡æ heart(1,2) OFF ¡æ fail(1,2) ON
    // life == 0 ¡æ ¸ðµÎ fail ON
    public void UpdateHearts(int life)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < life)
            {
                hearts[i].SetActive(true);
                failHearts[i].SetActive(false);
            }
            else
            {
                hearts[i].SetActive(false);
                failHearts[i].SetActive(true);
            }
        }
    }
}
