using UnityEngine;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role : ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    public bool m_IsHidden = false;
    [TextArea] public string m_Effect = "Aucun effet";
    public string m_Category = "MALUS";
    public Sprite m_Icon;
    public string m_Target = "";
}