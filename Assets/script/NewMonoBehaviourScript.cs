using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void JumpScene(int i)
    {
        SceneManager.LoadScene(i);
    }

    public void NotPlay()
    {
        Application.Quit();
    }
}
