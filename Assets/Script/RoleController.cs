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
    [SerializeField] private Image m_IconImage;
    [SerializeField] private TextMeshProUGUI m_TargetText;

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_Category;
        m_EffectText.text = role.m_Effect;
        m_IconImage.sprite = role.m_Icon;
        m_IconImage.color = role.m_Color;
        m_IconImage.enabled = role.m_Icon != null;
        m_TargetText.text = role.m_Target;
    }

    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}