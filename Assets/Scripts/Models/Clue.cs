using UnityEngine;

[CreateAssetMenu(fileName = "Clue", menuName = "ScriptableObjects/Clue", order = 2)]
public class Clue : ScriptableObject
{
    public string m_HeroName = "Vespera";
    public Color m_HeroColor = Color.white;
    [TextArea] public string m_Text = "";
}