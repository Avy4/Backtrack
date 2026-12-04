using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    // Just enter the SceneName in plaintext (check the build list or just the scene folder)
    [SerializeField] string nextSceneName;
    void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            PersistentAudio.instance.PlayPortalClip();
            SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single); 
        }
    }
}
