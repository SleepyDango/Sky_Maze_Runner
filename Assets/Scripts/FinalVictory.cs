using UnityEngine;

public class FinalVictory : MonoBehaviour
{
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameObject WinningPoint;

    public void OnTriggerEnter(Collider collision)
    {
        VictoryPanel.SetActive(true);
    }
}
