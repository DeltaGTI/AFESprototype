using UnityEngine;

public class BreathingExercise : MonoBehaviour
{
    [SerializeField] private GameObject breathingExercisePanel;

    public void ToggleBreathingPanel(bool toggle)
    {
        breathingExercisePanel.SetActive(toggle);
    }
}
