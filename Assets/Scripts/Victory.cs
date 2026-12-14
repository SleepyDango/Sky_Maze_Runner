using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.SceneManagement;

public class Victory : MonoBehaviour
{
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameObject WinningPoint;

    public void OnTriggerEnter(Collider collision)
    {
        VictoryPanel.SetActive(true);
        //SceneManager.LoadScene("Level2");
    }
}
