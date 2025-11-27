using UnityEngine;

public class PlantHP : MonoBehaviour
{
    public int maxHP = 5;
    public int currentHP;

    [Header("죽었을 때 교체될 템플릿 오브젝트")]
    public GameObject replacementPrefab;

    BugManager manager;

    void Awake()
    {
        currentHP = maxHP;
        manager = FindObjectOfType<BugManager>();

        AutoAssignReplacementByName();
    }

    public void Damage(int amount)
    {
        currentHP -= amount;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{name} 식물 죽음!");

        // ★ BugManager에 "나 죽었어" 알림
        manager.RemovePlant(this);

        if (replacementPrefab != null)
        {
            GameObject newPlant = Instantiate(replacementPrefab, transform.position, transform.rotation);
            newPlant.SetActive(true);
        }

        Destroy(gameObject);
    }

    void AutoAssignReplacementByName()
    {
        if (replacementPrefab != null) return;

        string currentName = gameObject.name;

        if (currentName.StartsWith("Fall Crops_11"))
        {
            replacementPrefab = GameObject.Find("Fall Crops_7");
        }
        else if (currentName.StartsWith("Fall Crops_5"))
        {
            replacementPrefab = GameObject.Find("Fall Crops_1");
        }
        else if (currentName.StartsWith("Spring Crops_33"))
        {
            replacementPrefab = GameObject.Find("Summer Crops_8");
        }
        else if (currentName.StartsWith("Summer Crops_6"))
        {
            replacementPrefab = GameObject.Find("Summer Crops_12");
        }
        else if (currentName.StartsWith("Summer Crops_115"))
        {
            replacementPrefab = GameObject.Find("Spring Crops_36");
        }
    }

}
