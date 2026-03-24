using UnityEngine;

public class Kill : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerManager>(out PlayerManager pManager))
        {
            if (pManager != null)
            {
                pManager.ResetPlayer();
            }
            else
            {
                Debug.Log("No pManager so sad");
            }
        }

    }
}
