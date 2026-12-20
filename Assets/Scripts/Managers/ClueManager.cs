using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClueManager : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;
    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TextMeshProUGUI m_HeroText;
    [SerializeField] private TextMeshProUGUI m_ClueText;
    [SerializeField] private float m_TapTolerance = 0.03f;

    private Vector2 m_PressPosition;

    private void Start()
    {
        m_Panel.SetActive(false);
    }

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null)
        {
            return;
        }

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
        {
            m_PressPosition = position;
        }

        if (pointer.press.wasReleasedThisFrame && Vector2.Distance(position, m_PressPosition) < Screen.height * m_TapTolerance)
        {
            SelectAt(position);
        }
    }

    private void SelectAt(Vector2 position)
    {
        Ray ray = m_Camera.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.TryGetComponent(out ClueObject clueObject))
        {
            m_HeroText.text = "Dis à " + clueObject.Clue.m_HeroName;
            m_HeroText.color = clueObject.Clue.m_HeroColor;
            m_ClueText.text = clueObject.Clue.m_Text;
            m_Panel.SetActive(true);
        }
        else
        {
            m_Panel.SetActive(false);
        }
    }
}