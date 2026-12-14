using UnityEngine;

public class DeadOnLavaPool : MonoBehaviour
{
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject LavaPool;
    [SerializeField] private GameObject Player;

    private void OnTriggerEnter(Collider Player)
    {
        print("Hit" + Player.name);
        if (Player != null)
        {
            if (Player.CompareTag("Player"))
            {
                Die(Player.gameObject);
            }
        }
    }

    private void Die(GameObject Player)
    {
        GameOverPanel.SetActive(true);
        Destroy(Player);
    }
}
