using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameOver : MonoBehaviour
{
    public List<GameObject> _eventListeners;
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject Player;

    public static UnityAction _gameOver;

    public void OnPlayerDead()
    { 
        Destroy(Player);
        TriggerGameOver();
    }
    public void TriggerGameOver()
    {
        GameOverPanel.SetActive(true);
    }
}

