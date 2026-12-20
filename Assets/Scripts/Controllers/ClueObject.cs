using UnityEngine;

public class ClueObject : MonoBehaviour
{
    [SerializeField] private Clue m_Clue;

    public Clue Clue => m_Clue;
}