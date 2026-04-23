using UnityEngine;

public class PrototypeConfigs : MonoBehaviour
{
    public bool turbulence;
    public bool landing;

    [Header("UI Attachments")]
    [SerializeField] private GameObject protWindow;
     
    public static PrototypeConfigs Instance {  get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void TogglePrototypeWindow(bool toggle)
    {
        protWindow.SetActive(toggle);
    }

    public void ToggleTurbulence(bool toggle)
    {
        turbulence = toggle;
    }

    public void ToggleLanding(bool toggle)
    {
        landing = toggle;
    }
}
    