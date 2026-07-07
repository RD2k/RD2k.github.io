using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public string nextSceneName = "Level 2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<BoundsChecker>() != null)
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}