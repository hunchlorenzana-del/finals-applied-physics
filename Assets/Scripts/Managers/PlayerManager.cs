using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    private Transform currentplayerTransform;

    private Transform updatedspawnPos;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        currentplayerTransform = updatedspawnPos;
    }


    public void UpdateSpawnPos(Transform spawnPos)
    {
        updatedspawnPos = spawnPos;
    }

    public void ResetPlayer()
    {
        transform.position = new Vector3(updatedspawnPos.position.x, updatedspawnPos.position.y, updatedspawnPos.position.z);
    }
}
