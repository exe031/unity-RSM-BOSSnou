using UnityEngine;
using UnityEngine.SceneManagement;
public class SchimbatorScene : MonoBehaviour
{
    public void InapoiLaMeniu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void RestartJoc()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}