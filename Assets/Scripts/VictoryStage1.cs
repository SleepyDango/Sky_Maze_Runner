using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryStage1 : MonoBehaviour
{
    [SerializeField] private GameObject VictoryPanel;
    [SerializeField] private GameObject WinningPoint;
    [SerializeField] private string NextStage;

    public void OnTriggerEnter(Collider collision)
    {
        VictoryPanel.SetActive(true);
        SceneManager.LoadScene(NextStage);
    }
}
