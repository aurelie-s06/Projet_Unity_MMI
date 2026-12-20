using UnityEngine;
using UnityEngine.InputSystem;

public class SpyglassCamera : MonoBehaviour
{
    [SerializeField] private float m_MaxYaw = 50f;
    [SerializeField] private float m_MaxPitch = 20f;
    [SerializeField] private float m_TiltRange = 0.5f;
    [SerializeField] private Vector2 m_TiltDirection = Vector2.one;
    [SerializeField] private float m_DragSpeed = 0.1f;
    [SerializeField] private float m_SideShift = 0.6f;
    [SerializeField] private float m_Smoothness = 6f;

    private Vector3 m_StartPosition;
    private Quaternion m_StartRotation;
    private Vector3 m_Neutral;
    private bool m_IsCalibrated = false;
    private Vector2 m_Drag;
    private Vector2 m_Look;

    private void OnEnable()
    {
        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }
    }

    private void Start()
    {
        m_StartPosition = transform.localPosition;
        m_StartRotation = transform.localRotation;
    }

    private void Update()
    {
        UpdateDrag();
        Vector2 target = ClampLook(m_Drag + ReadTilt());
        m_Look = Vector2.Lerp(m_Look, target, 1f - Mathf.Exp(-m_Smoothness * Time.deltaTime));

        float shift = m_Look.x / m_MaxYaw * m_SideShift;
        transform.localPosition = m_StartPosition + m_StartRotation * Vector3.right * shift;
        transform.localRotation = m_StartRotation * Quaternion.Euler(-m_Look.y, m_Look.x, 0f);
    }

    private void UpdateDrag()
    {
        Pointer pointer = Pointer.current;
        if (pointer != null && pointer.press.isPressed)
        {
            m_Drag = ClampLook(m_Drag - pointer.delta.ReadValue() * m_DragSpeed);
        }
    }

    private Vector2 ReadTilt()
    {
        if (Accelerometer.current == null)
        {
            return Vector2.zero;
        }

        Vector3 value = Accelerometer.current.acceleration.ReadValue();
        if (value == Vector3.zero)
        {
            return Vector2.zero;
        }

        if (!m_IsCalibrated)
        {
            m_Neutral = value;
            m_IsCalibrated = true;
        }

        Vector3 delta = (value - m_Neutral) / m_TiltRange;
        return new Vector2(delta.x * m_MaxYaw * m_TiltDirection.x, delta.z * m_MaxPitch * m_TiltDirection.y);
    }

    private Vector2 ClampLook(Vector2 look)
    {
        return new Vector2(Mathf.Clamp(look.x, -m_MaxYaw, m_MaxYaw), Mathf.Clamp(look.y, -m_MaxPitch, m_MaxPitch));
    }
}