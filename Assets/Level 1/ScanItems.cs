using UnityEngine;

public class ScanItems : MonoBehaviour
{
    
    public GameObject redScan;

    void OnTriggerEnter2D(Collider2D other)
    {
        {
            Debug.Log(other.name + "has entered");
            redScan.SetActive(true);
            //beep
            //flashes red

        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        {
            Debug.Log(other.name + "has exited");
            redScan.SetActive(false);


        }
    }
}
