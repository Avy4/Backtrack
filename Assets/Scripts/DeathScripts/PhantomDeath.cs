using UnityEngine;

public class PhantomDeath : Death
{
    // All the Phantom needs to do on death is dissapear and become non interactable
    // We don't want to destroy it cause we still need it on the next reset
    public override void Die()
    {   
        base.Die();

        // The gameobject that actually triggers the "DeadlyObject" is the child of Phantom called very aptly "Collider"
        // But this isn't the gameobject that has the actual model which we also need to shut off
        // I am not proud of this
        gameObject.transform.parent.GetChild(0).gameObject.SetActive(false);
        gameObject.transform.parent.GetChild(1).gameObject.SetActive(false);
    }
}
