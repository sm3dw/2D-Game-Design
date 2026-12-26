using UnityEngine;

public class VampireFound : MonoBehaviour
{
    public GameObject mirrorItem;
    public GameObject winScreen;
    public bool mirrorWasActivied = false;


    public Collider2D garlicBreadZoomed;

    public DialogTrigger winMessage;
    public DialogManager dialogManager;

    public bool garlicBreadComplete = false;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winMessage.enabled = false; //win message dialog turned off
    }

    // Update is called once per frame
    void Update()
    {
        if(mirrorItem.activeSelf==true && mirrorWasActivied == false)
        {
            mirrorWasActivied = true; //if the mirror was once activited, vampire can still be found, even if mirrorItem isnt currently active
        }

        // if (garlicBreadComplete && Input.GetMouseButtonDown(0) && mirrorWasActivied){

        //     Debug.Log("Update detected click");


        //     dialogManager.winScreen = winScreen;
        //     winMessage.StartDialogue();

        //     mirrorWasActivied = false;
        // }
    }

    public void checkGarlicBreadClick(){

        if (garlicBreadComplete && mirrorWasActivied){


            dialogManager.winScreen = winScreen;
            winMessage.StartDialogue();

            //mirrorWasActivied = false;
        }

    }

    void OnMouseDown(){

    }

    void OnTriggerStay2D(Collider2D other)
    {
        Debug.Log(other.name + "is staying");

        if (other == garlicBreadZoomed){ // when garlic bread is in the bunny collider

           garlicBreadComplete = true;

        }
    }

    void OnTriggerExit2D(Collider2D other){

        Debug.Log(other.name + "is exiting");

        if (other == garlicBreadZoomed){ // when garlic bread is in the bunny collider

           garlicBreadComplete = false;

        }

    }



}

