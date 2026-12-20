using UnityEngine;

public class Openable : MonoBehaviour
{
    [SerializeField] private Vector3 m_OpenOffset = new Vector3(0f, 0.7f, 0f);
    [SerializeField] private float m_Speed = 2f;

    private Vector3 m_ClosedPosition;
    private bool m_IsOpen = false;

    private void Start()
    {
        m_ClosedPosition = transform.localPosition;
    }

    private void Update()
    {
        Vector3 target = m_IsOpen ? m_ClosedPosition + m_OpenOffset : m_ClosedPosition;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, target, m_Speed * Time.deltaTime);
    }

    public void Toggle()
    {
        m_IsOpen = !m_IsOpen;
    }
}