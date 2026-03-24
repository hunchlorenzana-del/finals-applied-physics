using UnityEngine;

public class PlatformRespawners : MonoBehaviour
{
    [SerializeField] private Transform respawnPos;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerManager>(out PlayerManager pManager))
        {
            if (pManager != null)
            {
                pManager.UpdateSpawnPos(respawnPos);
                Debug.Log("Checkpoint");
            }
            else
            {
                Debug.Log("No pManager so sad");
            }
        }
    }
}
