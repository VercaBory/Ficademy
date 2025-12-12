using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    public GameObject lessonFinishedPanelPrefab;

    void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ShowCongratulationsScreen()
    {
        //lessonFinishedPanel.SetActive(true);

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            GameObject panel = Instantiate(lessonFinishedPanelPrefab, canvas.transform);
            panel.transform.SetAsLastSibling(); // to ensure it's on top
        }
        else
        {
            Debug.LogWarning("No Canvas found in the scene!");
        }
    }
}