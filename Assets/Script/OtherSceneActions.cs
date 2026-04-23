using UnityEngine;
using UnityEngine.SceneManagement;

public class OtherSceneActions : MonoBehaviour
{
    public void ReturnToHome()
    {
        SceneManager.LoadScene("Home");
    }
}
