using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private GameManager gameManager;
    private bool hasScored = false;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasScored)
        {
            gameManager.AddScore();
            hasScored = true;
        }
    }
}