using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.SceneManagement;

public class Victory : MonoBehaviour
{
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameObject WinningPoint;

    private void Start()
    {
        VictoryPanel.SetActive(false);
    }
    public void OnCollisonEnter(Collision collision)
    {
        VictoryPanel.SetActive(true);
        SceneManager.LoadScene("Level2");
    }
}
