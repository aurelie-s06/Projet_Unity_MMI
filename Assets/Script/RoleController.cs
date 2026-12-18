using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RoleController : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] private Image m_Background;
    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_TypeText;
    [SerializeField] private TextMeshProUGUI m_EffectText;

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_Category;
        m_EffectText.text = role.m_Effect;
    }

    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}