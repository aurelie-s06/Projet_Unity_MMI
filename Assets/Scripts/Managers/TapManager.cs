using UnityEngine;
using UnityEngine.InputSystem;

public class TapManager : MonoBehaviour
{
    [SerializeField] private Camera m_Camera;
    [SerializeField] private float m_TapTolerance = 0.03f;

    private Vector2 m_PressPosition;

    private void Update()
    {
        if (Pointer.current == null)
        {
            return;
        }

        Vector2 position = Pointer.current.position.ReadValue();

        if (Pointer.current.press.wasPressedThisFrame)
        {
            m_PressPosition = position;
        }

        if (Pointer.current.press.wasReleasedThisFrame)
        {
            float distance = Vector2.Distance(m_PressPosition, position);

            if (distance < Screen.height * m_TapTolerance)
            {
                Tap(position);
            }
        }
    }

    private void Tap(Vector2 position)
    {
        Ray ray = m_Camera.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit hit) && hit.collider.TryGetComponent(out Openable openable))
        {
            openable.Toggle();
        }
    }
}