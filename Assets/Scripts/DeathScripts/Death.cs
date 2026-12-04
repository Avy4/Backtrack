using UnityEngine;

// Death Superclass, used so the DeadlyObject doesn't need to know anything about the object entering it
public class Death : MonoBehaviour
{
    public virtual void Die()
    {
        // If we add  death noises for both player and phantom we can put them here
        // Debug.Log("Ahhh, I have died.");
    }
}
