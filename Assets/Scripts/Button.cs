using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] GameObject matchedObject;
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
        if (matchedObject != null)
        {
            matchedObject.SetActive(objectBeginsActive);
        }

        pressingObjects = new HashSet<Collider>();
        startingPosition = transform.position;
    }

    void Update() 
    {
        if (pressingObjects != null && pressingObjects.Count != 0)
        {
            foreach (Collider c in pressingObjects.ToArray())
            {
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

    IEnumerator ButtonAnimate()
    {
        if (isPressed)
        {
            while (transform.position != startingPosition + endingPositionOffset)
            {
                transform.position = Vector3.MoveTowards(transform.position,
                      startingPosition + endingPositionOffset,
                      speed * Time.deltaTime);

                yield return null;
            }
        }
        else
        {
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
