using UnityEngine;

public class DeadOnLavaPool : MonoBehaviour
{
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject LavaPool;
    [SerializeField] private GameObject Player;

    private void OnTriggerEnter(Collider LavaPool)
    {
        if (LavaPool != null)
        {
            if (LavaPool.CompareTag("Enemy"))
            {
                Die();
            }
        }
    }

    private void Die()
    {
        GameOverPanel.SetActive(true);
        Debug.Log("Player Died!");
    }
}
