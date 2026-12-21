using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryStage2 : MonoBehaviour
{
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameObject WinningPoint;

    public void OnTriggerEnter(Collider collision)
    {
        VictoryPanel.SetActive(true);
        SceneManager.LoadScene("Stage3BattleGround");
    }
}
