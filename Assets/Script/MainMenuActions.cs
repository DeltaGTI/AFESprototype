using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuActions : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private float exitTime;

    [Header("Attachments")]
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject mainInterface;
    [SerializeField] private GameObject sleepInterface;

    public void ToggleSleep(bool toggle)
    {
        mainInterface.SetActive(!toggle);
        sleepInterface.SetActive(toggle);
    }

    public void SelectSetUpRelax(string direction)
    {        
        StartCoroutine(GoToScene("Mood Relax", direction));
    }

    public void SelectSetUpEntertain(string direction)
    {
        StartCoroutine(GoToScene("Mood Entertain", direction));
    }

    private IEnumerator GoToScene(string sceneName, string direction)
    {
        bool success = false;
        string fullTriggerName = "Exit";

        try
        {
            animator.SetTrigger(fullTriggerName);
            success = true;
        }
        catch
        {
            success = false;
        }       

        if (success)
        {
            yield return new WaitForSeconds(exitTime);
        }
        else
        {
            yield return null;
        }

        SceneManager.LoadScene(sceneName);
    }    
}
