using TMPro;
using UnityEngine;

public class PhantomCounter : MonoBehaviour
{
    [SerializeField] private RecordPhantom phanMan;
    [SerializeField] private TMP_Text counterText;
    private int numPhantoms;
    private int maxPhantoms;
    void Start()
    {
        phanMan = FindFirstObjectByType<RecordPhantom>();
    }

    void Update()
    {
        numPhantoms = phanMan.phantomManagerObject().numPhantoms();
        maxPhantoms = phanMan.phantomManagerObject().numMaxPhantoms();

        int remainingPhantoms = maxPhantoms - numPhantoms;

        if (remainingPhantoms == 0)
        {
            counterText.color = Color.red;
            counterText.text = "System.Phantom-Offline";
        } 
        else
        {
            counterText.color = Color.green;
            counterText.text = $"{remainingPhantoms}/{maxPhantoms}";
        }

        // Debug.Log($"numPhantoms: {numPhantoms}, maxPhantoms: {maxPhantoms}, remainingPhantoms: {remainingPhantoms}");
    }
}
