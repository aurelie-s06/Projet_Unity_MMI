using System.Collections;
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
    [SerializeField] private GameObject m_Back;
    [SerializeField] private float m_FlipDuration = 0.15f;

    private bool m_IsFlipping = false;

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
        m_Back.SetActive(role.m_IsHidden);
    }

    public void Flip()
    {
        if (!m_IsFlipping)
        {
            StartCoroutine(FlipRoutine());
        }
    }

    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    private IEnumerator FlipRoutine()
    {
        m_IsFlipping = true;
        yield return ScaleX(1f, 0f);
        m_Back.SetActive(!m_Back.activeSelf);
        yield return ScaleX(0f, 1f);
        m_IsFlipping = false;
    }

    private IEnumerator ScaleX(float from, float to)
    {
        float time = 0f;
        while (time < m_FlipDuration)
        {
            time += Time.deltaTime;
            transform.localScale = new Vector3(Mathf.Lerp(from, to, time / m_FlipDuration), 1f, 1f);
            yield return null;
        }
    }
}