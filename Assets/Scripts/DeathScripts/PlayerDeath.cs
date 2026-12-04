using UnityEngine;

public class PlayerDeath : Death
{
    [SerializeField] RecordPhantom recordPhantom;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] AudioClip playerDeath;

    // Everytime the player dies a phantom must be created up to that point
    // Player also needs to be reset, but create phantom takes care of that
    public override void Die()
    {   
        // Returns True/False based on if you can CreatePhantom or not 
        if (recordPhantom.CreatePhantom())
        {
            playerMovement.ResetPlayer();

            // Fresh Line Renderer
            // We want to only reset the line renderer (and start reading position again after resetting pos)
            recordPhantom.ResetLineRenderer();
            PushableBoxes.AlertResetBlock();
        }
        else
        {
            SceneRestart.RestartLevel();
        }
    }
}
