using UnityEngine;

public class TurbulenceAndLandingDetector : MonoBehaviour
{
    [Header("Attachments")]
    [SerializeField] private GameObject turbulenceWindow;
    [SerializeField] private GameObject landingWindow;

    private PrototypeConfigs prototypeConfigs;

    public static TurbulenceAndLandingDetector Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        prototypeConfigs = GameObject.Find("Prototype Configs").GetComponent<PrototypeConfigs>(); 
    }

    private void Update()
    {
        SyncTurbulence();
        SyncLanding();
    }

    private void SyncTurbulence()
    {
        turbulenceWindow.SetActive(prototypeConfigs.turbulence);
    }

    private void SyncLanding()
    {
        landingWindow.SetActive(prototypeConfigs.landing);
    }
}