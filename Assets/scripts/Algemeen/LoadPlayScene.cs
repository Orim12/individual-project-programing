using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadPlayScene : MonoBehaviour
{
    public void OnButtonClicked()
    {
        SceneManager.LoadScene("playing");
    }
}
