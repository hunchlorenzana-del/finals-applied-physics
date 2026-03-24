using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] private float trampolineForce;

    private Vector3 throwDirection;

    private void Start()
    {
        throwDirection = transform.up * trampolineForce;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if ((collision.gameObject.CompareTag("Player")))
        {
            if (collision.gameObject.TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                if (rb != null)
                {
                    rb.AddForce(throwDirection, ForceMode.Impulse);
                }
                else
                {
                    Debug.Log("no rb");
                }
            }
        }
    }
}
