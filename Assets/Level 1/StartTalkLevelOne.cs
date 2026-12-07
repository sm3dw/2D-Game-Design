using UnityEngine;

public class StartTalkLevelOne : MonoBehaviour

{
    //public GameObject Max;

    //public DialogTrigger MaxDialog;

    //public GameObject cashier; //cashier's collider
    public DialogTrigger cashierDialogBefore;
    public DialogTrigger cashierDialogAfter;

    public ToCheckOut sceneFinish; //sceneFinish boolean 
    public DialogManager isActive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //MaxDialog.StartDialogue();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown(){ // clicking on cashier's collider
        //MaxDialog.NextMessage();

        if (isActive.isActive == false){ //if no other dialog is active.

            if (sceneFinish.sceneFinish == true){ //if the player has collected all items
                cashierDialogAfter.StartDialogue(); //run dialog for when player collected the items
            }
            else {
                cashierDialogBefore.StartDialogue(); //run dialog for when player hasnt collected all items

            }


        }
        
    }
}
