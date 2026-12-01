using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    [SerializeField] string nextSceneName;
    void OnTriggerEnter(Collider other) {
        if (other.tag == "Player")
        {
           SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single); 
        }
    }
}
