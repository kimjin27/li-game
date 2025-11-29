using System.Collections.Generic;
using UnityEngine;

public class ClueManager : MonoBehaviour
{
    public static ClueManager Instance;

    private HashSet<string> collected = new HashSet<string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 이동해도 유지
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsCollected(string id)
    {
        return collected.Contains(id);
    }

    public void CollectClue(string id)
    {
        if (!collected.Contains(id))
        {
            collected.Add(id);
        }
    }
}
