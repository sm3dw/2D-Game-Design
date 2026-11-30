using UnityEngine;

public class BagSlot : MonoBehaviour
{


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
        {
            other.transform.position = transform.position; //snapping mechanism, snaps into the bag

        }
    }
}
