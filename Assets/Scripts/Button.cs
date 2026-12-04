using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] GameObject matchedObject;
    [SerializeField] AudioSource audioSource;

    // When you play one shot, the audio clip is layered which is why we have a ref here so we can use playoneshot
    [SerializeField] AudioClip buttonClickAudioClip;
    [SerializeField] bool objectBeginsActive = false;

    // Button Press Animation Speed
    private float speed = .5f;

    // Positions for start, end
    private Vector3 startingPosition;
    private Vector3 endingPositionOffset = new Vector3(0, -.1f, 0);

    private bool isPressed = false;

    // Running Set, needed in the case multiple GameObjects are pressing down the button 
    private HashSet<Collider> pressingObjects;
    void Start()
    {
        // Makes sure you set something in matchedObject
        if (matchedObject != null)
        {
            matchedObject.SetActive(objectBeginsActive);
        }

        pressingObjects = new HashSet<Collider>();
        startingPosition = transform.position;
    }

    void Update() 
    {
        // Only checks if anything is actually pressing (and pressingObjects isn't null but it shouldn't ever be null)
        if (pressingObjects != null && pressingObjects.Count != 0)
        {
            // Make ToArray because we want a static reference to the stuff in the set
            // If you add to the set while its getting iterated upon it throws an error
            foreach (Collider c in pressingObjects.ToArray())
            {
                // Checks if either the collider is disabled or the whole gameobject is disabled
                if (!c.enabled || !c.gameObject.activeInHierarchy)
                {
                    Exit(c);
                }   
            }            
        }

    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Phantom" || other.tag == "Block")
        {
            isPressed = true;
            pressingObjects.Add(other);
            SetVals(!objectBeginsActive);
            StartCoroutine("ButtonAnimate");

            // The gameobject that entered is the only one
            // Wouldn't make sense to hear the click if the button is already pressed down
            if (pressingObjects.Count == 1)
            {
                PlayClip();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        Exit(other);
    }


    void Exit(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Phantom" || other.tag == "Block")
        {
            pressingObjects.Remove(other);

            if (pressingObjects.Count == 0)
            {
                isPressed = false;
                SetVals(objectBeginsActive);
                StartCoroutine("ButtonAnimate");
                PlayClip();
            }
        } 
    }

    void SetVals(bool val)
    {
        if (matchedObject != null)
        {   
            matchedObject.SetActive(val);
        }
    }

    void PlayClip()
    {
        // Plays button click noise
        if (buttonClickAudioClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(buttonClickAudioClip);
        } 
    }

    IEnumerator ButtonAnimate()
    {
        if (isPressed)
        {   
            // In a while so it happens over multiple frames, we want it to continue till the position is reached
            while (transform.position != startingPosition + endingPositionOffset)
            {
                // Moves the button part down
                transform.position = Vector3.MoveTowards(transform.position,
                      startingPosition + endingPositionOffset,
                      speed * Time.deltaTime);

                yield return null;
            }
        }
        else
        {   
            // Same idea as the first conditional but this raises the button back up
            while (transform.position != startingPosition)
            {
                transform.position = Vector3.MoveTowards(transform.position,
                      startingPosition,
                      speed * Time.deltaTime);

                yield return null;
            }
        }
    }
}
