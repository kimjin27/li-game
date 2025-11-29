using UnityEngine;

[CreateAssetMenu(menuName = "Game/Clue")]
public class ClueData : ScriptableObject
{
    public string clueId;       // "field_glove", "forest_keyring" 이런 식
    public string clueName;     // 예: "흙 묻은 장갑"
    [TextArea]
    public string description;  // 예: "밭 옆에서 발견된 흙 묻은 장갑이다. 누군가 밤에 밭을 팔았던 것 같다..."
    public Sprite icon;         // 단서 노트에서 쓸 아이콘 (없으면 비워도 됨)
}
