using UnityEngine;

[CreateAssetMenu(fileName = "Scroll_01_Gluttony", menuName = "Game/Lore Scroll Data")]
public class LoreScrollData : ScriptableObject
{
    public string scrollId = "sin_01_gluttony";
    public int sinOrder = 1;
    public string title = "I. Katman — Açgözlülüğün Esareti";
    public string subtitle = "İlk Mühür";

    [TextArea(6, 18)]
    public string loreText;

    public Sprite portraitOrSeal;
}