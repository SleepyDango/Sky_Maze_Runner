using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject Player;

    public static UnityAction _gameOver;

    public void Update()
    {
        TriggerGameOver();
    }
    public void TriggerGameOver()
    {
        if(Player == null)
        {
            GameOverPanel.SetActive(true);
        }
    }
}
