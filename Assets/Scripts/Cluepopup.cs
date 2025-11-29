using UnityEngine;
using UnityEngine.UI;

public class CluePopup_Legacy : MonoBehaviour
{
    public static CluePopup_Legacy Instance;   // ★ 어디서든 접근 가능하게

    public Text titleText;
    public Text clueNameText;
    public Text descText;

    public GameObject panel;

    private bool isOpen = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        panel.SetActive(false);
    }

    public void ShowClue(ClueData data)
    {
        titleText.text = "단서";
        clueNameText.text = data.clueName;
        descText.text = data.description;

        panel.SetActive(true);
        isOpen = true;

        Time.timeScale = 0f;
    }

    public void Close()
    {
        panel.SetActive(false);
        isOpen = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!isOpen) return;

        // ★ UI 포커스, 버튼 포커스 여부 무시하고 강제 입력 감지
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            Debug.Log("★★ 엔터키 감지됨 → 단서창 닫힘");
            Close();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC 감지됨");
            Close();
        }
    }
}
