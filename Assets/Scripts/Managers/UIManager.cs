using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private GameObject finishPanel;

    public bool gameFinished;
    private void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     finishPanel.SetActive(false);   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOnFinishPanel()
    {
        finishPanel.SetActive(true);
    }

    public void RestartScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
    }
}
