using UnityEngine;

public class BagSlot : MonoBehaviour
{

    public ScanItems scanItems;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerStay2D(Collider2D other)
    {
        ScanItems item = other.GetComponent<ScanItems>();
    
        if (scanItems.ballScan == true && other.name =="balloonsItems"){ //if item is scanned 
            other.transform.position = transform.position; //snapping mechanism, snaps into the bag
            //other.GetComponent<Collider2D>().enabled = false; // turns off collider

        }

        if (scanItems.batScan == true && other.name =="batStreamersItem"){ //if item is scanned 
            other.transform.position = transform.position; //snapping mechanism, snaps into the bag

        }

        if (scanItems.pumpScan == true && other.name =="pumpkinItem"){ //if item is scanned 
            other.transform.position = transform.position; //snapping mechanism, snaps into the bag

        }


            


    }
}
