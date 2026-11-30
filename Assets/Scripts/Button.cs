using System.Collections;
using System.Text.RegularExpressions;
using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] GameObject matchedObject;
    [SerializeField] bool objectBeginsActive = false;
    private float speed = .5f;
    private Vector3 startingPosition;
    private Vector3 endingPositionOffset = new Vector3(0, -.1f, 0);
    private bool isPressed = false;
    void Start()
    {
        if (matchedObject != null)
        {
            matchedObject.SetActive(objectBeginsActive);
        }

        startingPosition = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Phantom" || other.tag == "Block")
        {
            isPressed = true;
            SetVals(!objectBeginsActive);
            StartCoroutine("ButtonAnimate");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Phantom" || other.tag == "Block")
        {
            isPressed = false;
            SetVals(objectBeginsActive);
            StartCoroutine("ButtonAnimate");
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
