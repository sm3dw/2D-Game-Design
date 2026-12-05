using UnityEngine;

public class Slot : MonoBehaviour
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
        //Debug.Log(other.name + "is staying");
        other.transform.position = transform.position; //snapping mechanism, snaps into the bowl


    }
}
