using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneRestart : MonoBehaviour
{
    private InputActionMap actionMap;
    private InputAction restartAction;
    void Start()
    {   
        Cursor.visible = false;
        actionMap = InputSystem.actions.FindActionMap("Player");
        restartAction = actionMap.FindAction("Restart");

        // Action Callback
        restartAction.performed += RestartLevelCallback; 
    }

    // Unsubscribes
    void OnDisable()
    {
        restartAction.performed -= RestartLevelCallback; 
    }

    // Calls a different mthd because we don't want to send in the context when calling from PlayerDeath
    void RestartLevelCallback(InputAction.CallbackContext context)
    {
        RestartLevel();
    }

    // Static so PlayerDeath can call it.
    static public void RestartLevel()
    {
        if (!PersistentAudio.instance.IsPlaying())
        {
            PersistentAudio.instance.PlayRestartClip();
        }
        
        Scene currScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currScene.name);
    }
}
