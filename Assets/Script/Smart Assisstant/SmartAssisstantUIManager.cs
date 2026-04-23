using System.Collections;
using UnityEngine;

public class SmartAssisstantUIManager : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private float panelAnimatorDuration;

    [Header("Main Attachments")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private Animator mainPanelAnimator;

    public static SmartAssisstantUIManager Instance { get; private set; }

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

    public void TogglePanel(bool toggle)
    {
        if (!toggle)
        {
            StartCoroutine(HidePanel());
        }
        else
        {
            mainPanel.SetActive(true);
        }
    }

    private IEnumerator HidePanel()
    {
        try
        {
            mainPanelAnimator.SetTrigger("Hide");
        }
        catch
        {

        }

        yield return new WaitForSeconds(panelAnimatorDuration);

        mainPanel.SetActive(false);
    }
}
