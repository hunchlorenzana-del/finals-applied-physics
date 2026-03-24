using UnityEngine;

public class FinishPlatform : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerManager>(out PlayerManager pManager))
        {
            UIManager.Instance.TurnOnFinishPanel();
            
        }
    }
}
