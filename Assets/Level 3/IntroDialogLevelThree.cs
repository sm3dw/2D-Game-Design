using UnityEngine;

public class IntroDialogLevelThree : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public DialogTrigger introDialog;
    public DialogManager dialogManager;


    void Start()
    {
        dialogManager.conversation = false; //max is talking to someone, set true so dialog manger uses 2 text bubbles
        introDialog.StartDialogue();


        
        
    }

    // Update is called once per frame
    void Update()
    {
        

        if (dialogManager.isActive == false && dialogManager.conversation == false){

        Debug.Log("is active is false, conversation turned on");
            dialogManager.conversation = true; // afterwards, every dialog is a converstation
        }
    }
}
