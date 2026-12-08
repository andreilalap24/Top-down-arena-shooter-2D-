using UnityEngine;

public class Portal : MonoBehaviour
{
    public LevelManager manager;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        AudioManager.PortalEnter();
        manager.NextStage();
    }
}