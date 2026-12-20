using UnityEngine;

public class FireFlicker : MonoBehaviour
{
    [SerializeField] private float m_Amount = 0.25f;
    [SerializeField] private float m_Speed = 3f;

    private Light m_Light;
    private float m_BaseIntensity;

    private void Start()
    {
        m_Light = GetComponent<Light>();
        m_BaseIntensity = m_Light.intensity;
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * m_Speed, 0f) * 2f - 1f;
        m_Light.intensity = m_BaseIntensity * (1f + noise * m_Amount);
    }
}