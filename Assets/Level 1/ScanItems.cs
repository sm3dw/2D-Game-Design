using UnityEngine;

public class ScanItems : MonoBehaviour
{
    
    public GameObject redScan;

    public bool ballScan;
    public bool batScan;
    public bool pumpScan;

    void OnTriggerEnter2D(Collider2D other)
    {
        {
            Debug.Log(other.name + "has entered");
            redScan.SetActive(true);

            if (other.name == "balloonsItems"){
                ballScan = true;
            }

            if (other.name == "batStreamersItem"){
                batScan = true;
            }

            if (other.name == "pumpkinItem"){
                pumpScan = true;
            }
            //beep
            //marks the item as scanned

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
