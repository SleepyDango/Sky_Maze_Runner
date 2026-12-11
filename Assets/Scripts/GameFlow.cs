using UnityEngine;
using UnityEngine.Events;
using Unity.VisualScripting;
using System.Collections.Generic;


public class GameFlow : MonoBehaviour
{
    public List<GameObject> _eventListeners;

    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _victoryPanel;

    public static UnityAction GameOver;

    private void Start()
    {
        _gameOverPanel.SetActive(false);
        _victoryPanel.SetActive(false);
    }

    public void OnPlayerDead() => CustomEvent.Trigger(gameObject, "PlayerDead");

    public void TriggerGameOver()
    {
        _gameOverPanel.SetActive(true);
        GameOver?.Invoke();
    }

    public void OnVictory()
    {
        _victoryPanel.SetActive(true);
    }
}
